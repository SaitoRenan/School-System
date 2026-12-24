import { ler, criar, alterar, apagar } from './api.js';
import { $, esc, opcoes, avisar, abrirFormulario, confirmar } from './util.js';
import { notaBr, classeSituacao } from './boletim.js';

export async function telaTurmas() {
    const turmas = await ler('turmas');
    $('#tela').innerHTML = `<div class="cabeca"><h1>Turmas</h1><button id="novo">Nova turma</button></div>
        <div class="cartoes">${turmas.map(t => `<a class="cartao" href="#turma/${t.id}"><h2>${esc(t.nome)}</h2><b>${esc(t.serie)}</b><span class="leve">${esc(t.curso)}</span>
            <div class="vagas"><i style="width:${Math.min(100, t.alunos / t.vagas * 100)}%"></i></div><span>${t.alunos} de ${t.vagas} vagas ocupadas</span></a>`).join('') || '<div class="vazio"><p>Crie um curso e depois a primeira turma.</p></div>'}</div>`;
    $('#novo').onclick = () => editar();
}

async function editar(t) {
    const cursos = await ler('cursos');
    abrirFormulario(t ? 'Editar turma' : 'Nova turma', `
        <label>Curso<select name="cursoId" required>${opcoes([['', 'Escolha'], ...cursos.map(c => [c.id, c.nome])], t?.cursoId)}</select></label>
        <div class="dupla"><label>Nome<input name="nome" required maxlength="40" placeholder="ADS-2027/1" value="${esc(t?.nome)}"></label><label>Série<input name="serie" required maxlength="40" placeholder="1º Período" value="${esc(t?.serie)}"></label></div>
        <label>Vagas<input name="vagas" type="number" min="1" max="500" required value="${t?.vagas ?? 30}"></label>`, 'Salvar', async f => {
        const d = Object.fromEntries(f), dados = { ...d, cursoId: +d.cursoId, vagas: +d.vagas };
        if (t) { await alterar('turmas/' + t.id, dados); telaTurma(t.id); }
        else location.hash = 'turma/' + (await criar('turmas', dados)).id;
        avisar('Salvo.');
    });
}

// O diário: uma aba para cada disciplina, uma linha para cada aluno.
export async function telaTurma(id, disciplinaId) {
    const [turmas, diario, cursos] = await Promise.all([ler('turmas'), ler(`turmas/${id}/diario`), ler('cursos')]);
    const t = turmas.find(x => x.id == id);
    if (!t) throw new Error('Turma não existe mais.');
    const disciplinas = cursos.find(c => c.id === t.cursoId).disciplinas, atual = disciplinas.find(d => d.id == disciplinaId) ?? disciplinas[0];
    const linhas = diario.filter(l => l.disciplinaId === atual?.id);
    const campo = (nome, v, max = 10) => `<td class="num"><input name="${nome}" type="number" min="0" max="${max}" step="${max === 10 ? .1 : 1}" value="${v ?? ''}" aria-label="${nome}"></td>`;

    $('#tela').innerHTML = `<a class="voltar" href="#turmas">Voltar às turmas</a>
        <div class="cabeca"><div><h1>${esc(t.nome)}</h1><p>${esc(t.serie)}, ${esc(t.curso)}. ${t.alunos} de ${t.vagas} vagas.</p></div>
            <div class="acoes"><button id="matricular">Matricular aluno</button><button class="claro" id="editar">Editar</button><button class="perigo" id="apagar">Apagar</button></div></div>
        ${disciplinas.length ? `<nav class="abas" aria-label="Disciplinas">${disciplinas.map(d => `<a href="#turma/${id}/${d.id}" ${d === atual ? 'aria-current="page"' : ''}>${esc(d.nome)}</a>`).join('')}</nav>` : ''}
        ${linhas.length ? `<p class="leve">${esc(atual.professor)}, ${atual.cargaHoraria} horas. Deixe a nota vazia enquanto não houver prova.</p>
        <form class="pilha"><div class="rolar"><table class="diario"><thead><tr><th>Aluno</th><th class="num">1ª nota</th><th class="num">2ª nota</th><th class="num">Média</th><th class="num">Exame</th><th class="num">Faltas</th><th>Situação</th><th></th></tr></thead><tbody>
            ${linhas.map(l => `<tr data-m="${l.matriculaId}"><td><b>${esc(l.aluno)}</b></td>${campo('nota1', l.nota1)}${campo('nota2', l.nota2)}<td class="num"><b>${notaBr(l.resultado.media)}</b></td>${campo('exame', l.exame)}${campo('faltas', l.faltas, l.cargaHoraria)}
                <td><span class="selo ${classeSituacao(l.resultado.situacao)}">${esc(l.resultado.situacao)}</span></td><td><div class="acoes"><button type="button" class="perigo mini" data-tirar="${l.matriculaId}" aria-label="Tirar ${esc(l.aluno)} da turma">Tirar</button></div></td></tr>`).join('')}
            </tbody></table></div><p class="falha" role="alert"></p><div class="acoes"><button>Salvar diário</button></div></form>`
        : `<div class="vazio"><p>${disciplinas.length ? 'Matricule o primeiro aluno para abrir o diário.' : 'O curso ainda não tem disciplinas.'}</p>${disciplinas.length ? '' : '<a class="botao" href="#cursos">Ir para cursos</a>'}</div>`}`;

    const de = () => telaTurma(id, atual?.id);
    $('#editar').onclick = () => editar(t);
    $('#apagar').onclick = () => confirmar(`Apagar ${t.nome}?`, 'Só dá para apagar turma sem alunos.', 'Apagar', async () => { await apagar('turmas/' + id); avisar('Turma apagada.'); location.hash = 'turmas'; });
    $('#matricular').onclick = async () => {
        const dentro = new Set(diario.map(l => l.numero)), fora = (await ler('alunos')).filter(a => !dentro.has(a.numero));
        abrirFormulario('Matricular aluno', `<label>Aluno<select name="alunoId" required>${opcoes([['', 'Escolha'], ...fora.map(a => [a.id, a.nome])])}</select></label>`, 'Matricular', async f => {
            await criar(`turmas/${id}/matriculas`, { alunoId: +f.get('alunoId') });
            avisar('Aluno matriculado.');
            de();
        });
    };
    const form = $('#tela form');
    if (!form) return;
    form.onclick = e => {
        const m = e.target.dataset?.tirar;
        if (m) confirmar('Tirar da turma?', 'Só dá para tirar quem ainda não tem nota lançada.', 'Tirar', async () => { await apagar(`turmas/${id}/matriculas/${m}`); avisar('Matrícula cancelada.'); de(); });
    };
    form.onsubmit = async e => {
        e.preventDefault();
        const valor = (tr, n) => { const v = tr.querySelector(`[name=${n}]`).value; return v === '' ? null : +v; };
        const notas = [...form.querySelectorAll('tr[data-m]')].map(tr => ({ matriculaId: +tr.dataset.m, nota1: valor(tr, 'nota1'), nota2: valor(tr, 'nota2'), exame: valor(tr, 'exame'), faltas: valor(tr, 'faltas') ?? 0 }));
        try { await alterar(`turmas/${id}/diario/${atual.id}`, notas); avisar('Diário salvo.'); await de(); }
        catch (erro) { form.querySelector('.falha').textContent = erro.message; }
    };
}
telaTurma.menu = 'turmas';
