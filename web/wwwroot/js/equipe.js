import { esc, cpfBr, reais, opcoes } from './util.js';
import { telaCadastro } from './cadastro.js';

export const telaEquipe = () => telaCadastro({
    caminho: 'equipe', titulo: 'Equipe', novo: 'Nova pessoa', nome: p => p.nome,
    aoApagar: 'Só dá para apagar quem não dá nenhuma disciplina.',
    colunas: [
        ['Nome', p => `<b>${esc(p.nome)}</b><br><small>${esc(p.formacao)}</small>`],
        ['Cargo', p => esc(p.cargo)],
        ['CPF', p => cpfBr(p.cpf), 'some'],
        ['Telefone', p => esc(p.telefone), 'some'],
        ['Salário', p => reais(p.salario), 'num some']
    ],
    campos: p => `<label>Nome<input name="nome" required maxlength="80" value="${esc(p?.nome)}"></label>
        <div class="dupla"><label>CPF<input name="cpf" required inputmode="numeric" maxlength="14" value="${p ? cpfBr(p.cpf) : ''}"></label><label>Cargo<select name="cargo">${opcoes([['Professor', 'Professor'], ['Diretor', 'Diretor']], p?.cargo)}</select></label></div>
        <label>Formação<input name="formacao" required maxlength="100" value="${esc(p?.formacao)}"></label>
        <div class="dupla"><label>Telefone<input name="telefone" type="tel" required maxlength="20" value="${esc(p?.telefone)}"></label><label>Salário (R$)<input name="salario" type="number" min="0" step="0.01" required value="${p?.salario ?? ''}"></label></div>`,
    dados: d => ({ ...d, salario: +d.salario })
});
