import { esc, dataBr, cpfBr } from './util.js';
import { telaCadastro } from './cadastro.js';

export const telaAlunos = () => telaCadastro({
    caminho: 'alunos', titulo: 'Alunos', novo: 'Novo aluno', nome: a => a.nome,
    aoApagar: 'Só dá para apagar quem não está em nenhuma turma.',
    colunas: [
        ['Nome', a => `<b>${esc(a.nome)}</b><br><small>${esc(a.telefone)}</small>`],
        ['Matrícula', a => `<a href="#boletim/${esc(a.numero)}">${esc(a.numero)}</a><br><small>abre o boletim</small>`],
        ['Turmas', a => esc(a.turmas ?? 'nenhuma'), 'some'],
        ['CPF', a => cpfBr(a.cpf), 'some'],
        ['Nascimento', a => dataBr(a.nascimento), 'some']
    ],
    campos: a => `<label>Nome<input name="nome" required maxlength="80" value="${esc(a?.nome)}"></label>
        <div class="dupla"><label>CPF<input name="cpf" required inputmode="numeric" maxlength="14" value="${a ? cpfBr(a.cpf) : ''}"></label><label>Nascimento<input name="nascimento" type="date" required value="${a?.nascimento ?? ''}"></label></div>
        <label>Telefone<input name="telefone" type="tel" required maxlength="20" value="${esc(a?.telefone)}"></label>
        ${a ? '' : '<p class="leve">O número de matrícula é criado sozinho.</p>'}`,
    dados: d => d
});
