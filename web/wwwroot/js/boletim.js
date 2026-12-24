// O boletim de papel. O aluno consulta sem conta; a secretaria abre pela lista de alunos.
import { ler, criar } from './api.js';
import { $, esc, dataBr } from './util.js';

export const notaBr = n => n == null ? '' : n.toLocaleString('pt-BR', { minimumFractionDigits: 1 });
export const classeSituacao = s => s.startsWith('Aprovado') ? 'Aprovado' : s === 'Em exame' ? 'Exame' : s.startsWith('Reprovado') ? 'Reprovado' : '';
const nota = (n, passa = 7) => `<td class="num"><span class="nota ${n != null && n < passa ? 'baixa' : ''}">${notaBr(n)}</span></td>`;

const papel = linhas => {
    const [a] = linhas;
    return `<article class="boletim"><div class="cabeca"><div><h2>${esc(a.aluno)}</h2><p>Matrícula ${esc(a.numero)}</p></div><div><b>${esc(a.turma)}, ${esc(a.serie)}</b><span>${esc(a.curso)}</span></div></div>
        <div class="rolar"><table><thead><tr><th>Disciplina</th><th class="num">1ª nota</th><th class="num">2ª nota</th><th class="num">Média</th><th class="num">Exame</th><th class="num">Final</th><th class="num">Faltas</th><th>Situação</th></tr></thead><tbody>
        ${linhas.map(l => `<tr><td><b>${esc(l.disciplina)}</b><br><small>${esc(l.professor)}</small></td>${nota(l.nota1)}${nota(l.nota2)}${nota(l.resultado.media)}${nota(l.exame, 5)}${nota(l.resultado.final, l.exame == null ? 7 : 5)}
            <td class="num">${l.faltas}<br><small>${l.resultado.presenca}%</small></td><td><span class="selo ${classeSituacao(l.resultado.situacao)}">${esc(l.resultado.situacao)}</span></td></tr>`).join('')}</tbody></table></div>
        <p class="leve">Passa com média 7. De 4,0 a 6,9 faz exame, e aí a média com o exame precisa ser 5. A presença mínima é de 75%.</p></article>`;
};
const mostrar = linhas => linhas.length ? Object.values(Object.groupBy(linhas, l => l.turma)).map(papel).join('') : '<div class="vazio"><p>Ainda não há notas lançadas.</p></div>';

export async function telaBoletim(numero) {
    if (numero) {
        const linhas = await ler(`alunos/${encodeURIComponent(numero)}/boletim`);
        $('#tela').innerHTML = `<a class="voltar" href="#alunos">Voltar aos alunos</a><h1>Boletim</h1>${mostrar(linhas)}`;
        return;
    }
    $('#tela').innerHTML = `<h1>Veja o seu boletim</h1>
        <form class="entrada"><label>Número de matrícula<input name="numero" required inputmode="numeric" maxlength="20" autocomplete="off"></label>
        <label>Data de nascimento<input name="nascimento" type="date" required></label><p class="falha" role="alert"></p><button>Ver boletim</button></form>
        <div id="papel" class="pilha"></div>`;
    $('#tela form').onsubmit = async e => {
        e.preventDefault();
        $('.falha').textContent = '';
        try {
            $('#papel').innerHTML = mostrar(await criar('boletim', Object.fromEntries(new FormData(e.target))));
            $('#papel').scrollIntoView({ block: 'start' });
        } catch (erro) { $('#papel').innerHTML = ''; $('.falha').textContent = erro.message; }
    };
}
