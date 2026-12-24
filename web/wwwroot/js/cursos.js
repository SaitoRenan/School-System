import { ler, criar, alterar, apagar } from './api.js';
import { $, esc, inteiro, opcoes, avisar, abrirFormulario, confirmar } from './util.js';

const pronto = texto => { avisar(texto); return telaCursos(); };

export async function telaCursos() {
    const [cursos, equipe] = await Promise.all([ler('cursos'), ler('equipe')]);
    $('#tela').innerHTML = `<div class="cabeca"><h1>Cursos</h1><button data-fazer="curso">Novo curso</button></div>
        ${cursos.map(c => `<section class="curso"><div class="cabeca"><div><h2>${esc(c.nome)}</h2><p class="leve">${esc(c.area)}, ${inteiro(c.cargaHoraria)} horas</p></div>
            <div class="acoes"><button class="mini" data-fazer="disciplina" data-c="${c.id}">Nova disciplina</button><button class="claro mini" data-fazer="curso" data-c="${c.id}">Editar</button><button class="perigo mini" data-fazer="apagarCurso" data-c="${c.id}">Apagar</button></div></div>
            ${c.disciplinas.length ? `<div class="rolar"><table><thead><tr><th>Disciplina</th><th>Quem dá</th><th class="num some">Horas</th><th></th></tr></thead><tbody>${c.disciplinas.map(d => `<tr><td><b>${esc(d.nome)}</b><br><small>${esc(d.conteudo)}</small></td><td>${esc(d.professor)}</td><td class="num some">${d.cargaHoraria}</td>
                <td><div class="acoes"><button class="claro mini" data-fazer="disciplina" data-c="${c.id}" data-d="${d.id}">Editar</button><button class="perigo mini" data-fazer="apagarDisciplina" data-c="${c.id}" data-d="${d.id}">Apagar</button></div></td></tr>`).join('')}</tbody></table></div>` : '<p>Nenhuma disciplina ainda.</p>'}</section>`).join('')
        || '<div class="vazio"><p>Nenhum curso ainda.</p></div>'}`;

    const fazeres = {
        curso: c => abrirFormulario(c ? 'Editar curso' : 'Novo curso', `<label>Nome<input name="nome" required maxlength="100" value="${esc(c?.nome)}"></label>
            <div class="dupla"><label>Área<input name="area" required maxlength="60" value="${esc(c?.area)}"></label><label>Horas<input name="cargaHoraria" type="number" min="1" max="20000" required value="${c?.cargaHoraria ?? ''}"></label></div>`, 'Salvar', async f => {
            const d = Object.fromEntries(f), dados = { ...d, cargaHoraria: +d.cargaHoraria };
            if (c) await alterar('cursos/' + c.id, dados); else await criar('cursos', dados);
            pronto('Salvo.');
        }),
        disciplina: (c, x) => abrirFormulario(x ? 'Editar disciplina' : 'Nova disciplina', `<label>Nome<input name="nome" required maxlength="80" value="${esc(x?.nome)}"></label>
            <div class="dupla"><label>Quem dá<select name="professorId" required>${opcoes([['', 'Escolha'], ...equipe.map(p => [p.id, p.nome])], x?.professorId)}</select></label><label>Horas<input name="cargaHoraria" type="number" min="1" max="1000" required value="${x?.cargaHoraria ?? ''}"></label></div>
            <label>Conteúdo<input name="conteudo" required maxlength="200" value="${esc(x?.conteudo)}"></label>`, 'Salvar', async f => {
            const d = Object.fromEntries(f), dados = { ...d, cursoId: c.id, professorId: +d.professorId, cargaHoraria: +d.cargaHoraria };
            if (x) await alterar('cursos/disciplinas/' + x.id, dados); else await criar('cursos/disciplinas', dados);
            pronto('Salvo.');
        }),
        apagarCurso: c => confirmar(`Apagar ${c.nome}?`, 'Só dá para apagar curso sem disciplinas e sem turmas.', 'Apagar', async () => { await apagar('cursos/' + c.id); pronto('Curso apagado.'); }),
        apagarDisciplina: (c, x) => confirmar(`Apagar ${x.nome}?`, 'Só dá para apagar disciplina sem notas.', 'Apagar', async () => { await apagar('cursos/disciplinas/' + x.id); pronto('Disciplina apagada.'); })
    };
    for (const b of document.querySelectorAll('#tela [data-fazer]')) b.onclick = () => {
        const c = cursos.find(x => x.id == b.dataset.c);
        fazeres[b.dataset.fazer](c, c?.disciplinas.find(x => x.id == b.dataset.d));
    };
}
