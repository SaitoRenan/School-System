# Guia de estudo: Sistema Escolar

Este guia é para entender o projeto e conseguir explicar cada parte dele.

## 1. Como abrir

1. No Rider, abra o arquivo `Escola.slnx`.
2. Escolha `Escola.Web: web` ao lado do botão verde e clique nele.
3. Na primeira vez, digite a senha do MySQL na tela que aparece. O banco é criado sozinho.
4. O site fica em http://localhost:5083 enquanto o Rider estiver rodando. Para mudar os dados, entre com `admin` e `nota-dez`.

## 2. O caminho de um clique

```text
Tela (navegador)  →  Controller  →  Service  →  Repository  →  MySQL
   wwwroot/js         recebe o      confere     faz o SQL
                      pedido        a regra
```

A tela nunca fala com o banco. Quando não há regra, o Controller chama direto o Repository.

## 3. O que virou o quê

| No console | Na web |
| --- | --- |
| `Aluno`, `Professor` e `Diretor` herdando de `Pessoa` | Tabelas `alunos` e `equipe` |
| `Curso` com uma disciplina só | Tabela `disciplinas` ligada ao curso: um curso tem várias |
| `Matricula` com data, disciplina, aluno e turma | Tabelas `matriculas` (aluno na turma) e `notas` (aluno na disciplina) |
| `GenericRepository` com uma `List` na memória | `Repositories/`, com SQL |
| `CadastroController` e `CadastroView` | `Controllers/` e `wwwroot/` |
| Dados escritos no `Program.cs` | `Banco/02-dados.sql`, com as mesmas pessoas |

## 4. Por onde começar a ler

Comece pela equipe, que é a parte mais simples:

1. `web/Banco/01-tabelas.sql`: a tabela `equipe`.
2. `web/Models/Pedidos.cs`: o `EquipePedido`, com as conferências.
3. `web/Repositories/EquipeRepository.cs`: o SQL.
4. `web/Controllers/EquipeController.cs`: os endereços da API.
5. `web/wwwroot/js/equipe.js`: a tela.

Depois leia os cursos, que têm disciplinas dentro (1:N). Deixe `web/Services/EscolaService.cs` por último, porque é onde estão as regras.

## 5. As regras que importam

**A situação do aluno é uma função.** `EscolaService.Calcular` recebe notas e faltas e devolve a situação. Ela não usa banco, então dá para testar doze casos em um instante.

**Nota vazia é diferente de zero.** No banco, vazio é `NULL`. No C#, é `decimal?`. Quem tem nota vazia está "Cursando". Quem tirou zero pode estar reprovado.

**A média não fica guardada.** Ela é calculada na hora. Se a nota mudar, a média muda junto e nunca fica errada.

**O diário grava tudo ou nada.** Se uma linha estiver errada, a transação desfaz as outras. O teste `Diario_grava_tudo_ou_nada` prova.

**Arredondamento.** 7,0 e 6,9 dão 6,95, que vira 7,0. O C# sozinho arredondaria para o número par mais perto. Por isso o código usa `MidpointRounding.AwayFromZero`.

## 6. Exercícios

Faça na ordem. Cada um é um commit.

1. **Fácil:** mude a média para passar para 6 e rode os testes. Veja quais falham e arrume.
2. **Médio:** mostre na tela da turma quantos alunos estão aprovados, em exame e reprovados.
3. **Médio:** crie uma terceira nota. Você vai mexer na tabela, no pedido, na conta, na tela e nos testes.
4. **Difícil:** crie um login para o professor, que só enxerga as disciplinas dele.

## 7. Se perguntarem em uma entrevista

- **"Como o sistema decide se o aluno passou?"** Uma função recebe notas e faltas e devolve a situação. Primeiro confere a presença, depois a média e, por último, o exame.
- **"Por que transação ao salvar o diário?"** Porque salvar metade da turma seria pior do que não salvar nada.
- **"Como o aluno vê o boletim sem senha?"** Com matrícula e nascimento. O erro é sempre igual, para não revelar quais matrículas existem, e as tentativas são limitadas. Em uma escola de verdade, eu colocaria uma senha.
- **"O que é a relação N para N aqui?"** Um aluno pode estar em várias turmas e uma turma tem vários alunos. A tabela `matriculas` liga os dois.
