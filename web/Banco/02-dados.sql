-- Dados de exemplo. Só entram se o banco estiver vazio. As pessoas e os CPFs são inventados.
-- Ana, Júlia, Carlos, Marcos, o curso, a turma e as duas primeiras disciplinas são os da versão de console.

INSERT INTO equipe (id, nome, cpf, cargo, formacao, telefone, salario) VALUES
    (1, 'Carlos Lima', '00000005150', 'Professor', 'Doutorado em Ciência da Computação', '(69) 90000-0025', 9500.00),
    (2, 'Marcos Reis', '00000005231', 'Diretor', 'Gestão Pedagógica', '(69) 90000-0026', 12000.00),
    (3, 'Lúcia Arantes', '00000005312', 'Professor', 'Mestrado em Matemática', '(69) 90000-0027', 7800.00);

INSERT INTO cursos (id, nome, area, carga_horaria) VALUES
    (1, 'Análise e Desenvolvimento de Sistemas', 'Tecnologia', 2400);

INSERT INTO disciplinas (id, curso_id, professor_id, nome, carga_horaria, conteudo) VALUES
    (1, 1, 1, 'Programação Orientada a Objetos', 80, 'Classes, Herança, Polimorfismo'),
    (2, 1, 1, 'Banco de Dados', 60, 'Modelagem Relacional, SQL'),
    (3, 1, 3, 'Estatística', 40, 'Média, Variação, Probabilidade'),
    (4, 1, 3, 'Lógica de Programação', 80, 'Variáveis, Decisão, Repetição');

INSERT INTO turmas (id, curso_id, nome, serie, vagas) VALUES
    (1, 1, 'ADS-2026/1', '3º Período', 30),
    (2, 1, 'ADS-2026/2', '1º Período', 40);

INSERT INTO alunos (id, numero, nome, cpf, nascimento, telefone) VALUES
    (1, '2024001234', 'Ana Souza', '00000006122', '2004-03-12', '(69) 90000-0031'),
    (2, '2024005678', 'Júlia Fernandes', '00000006203', '2005-09-02', '(69) 90000-0032'),
    (3, '2024002201', 'Bruno Tavares', '00000006394', '2004-12-19', '(69) 90000-0033'),
    (4, '2024002202', 'Camila Prado', '00000006475', '2003-05-27', '(69) 90000-0034'),
    (5, '2024002203', 'Diego Matos', '00000006556', '2005-01-08', '(69) 90000-0035'),
    (6, '2024002204', 'Elisa Campos', '00000006637', '2004-08-15', '(69) 90000-0036'),
    (7, '2024002205', 'Fábio Cunha', '00000006718', '2002-10-30', '(69) 90000-0037'),
    (8, '2026003101', 'Gabriela Neves', '00000006807', '2006-02-11', '(69) 90000-0038'),
    (9, '2026003102', 'Heitor Lopes', '00000006980', '2006-07-04', '(69) 90000-0039'),
    (10, '2026003103', 'Isabela Rios', '00000007013', '2005-11-23', '(69) 90000-0040');

INSERT INTO matriculas (id, aluno_id, turma_id, data) VALUES
    (1, 1, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (2, 2, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (3, 3, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (4, 4, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (5, 5, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (6, 6, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (7, 7, 1, DATE_SUB(CURDATE(), INTERVAL 120 DAY)),
    (8, 8, 2, DATE_SUB(CURDATE(), INTERVAL 40 DAY)),
    (9, 9, 2, DATE_SUB(CURDATE(), INTERVAL 40 DAY)),
    (10, 10, 2, DATE_SUB(CURDATE(), INTERVAL 40 DAY));

INSERT INTO notas (matricula_id, disciplina_id, nota1, nota2, exame, faltas) VALUES
    (1, 1, 9.5, 8.5, NULL, 4),
    (1, 2, 8.0, 9.0, NULL, 2),
    (1, 3, 7.5, NULL, NULL, 0),
    (2, 1, 6.0, 5.5, 7.0, 8),
    (2, 2, 7.0, 7.5, NULL, 6),
    (2, 3, 6.0, NULL, NULL, 4),
    (3, 1, 7.0, 6.9, NULL, 10),
    (3, 2, 5.0, 4.5, NULL, 8),
    (3, 3, 8.0, NULL, NULL, 2),
    (4, 1, 10, 9.0, NULL, 0),
    (4, 2, 9.5, 10, NULL, 0),
    (4, 3, 9.0, NULL, NULL, 0),
    (5, 1, 3.0, 4.0, NULL, 16),
    (5, 2, 6.0, 6.5, 4.0, 12),
    (5, 3, 4.5, NULL, NULL, 8),
    (6, 1, 8.0, 8.5, NULL, 24),
    (6, 2, 7.5, 8.0, NULL, 6),
    (6, 3, 7.0, NULL, NULL, 2),
    (7, 1, 7.5, 8.0, NULL, 6),
    (7, 2, 7.0, 8.0, NULL, 4),
    (7, 3, NULL, NULL, NULL, 0),
    (8, 4, 8.0, NULL, NULL, 2),
    (9, 4, 6.5, NULL, NULL, 4),
    (10, 4, 9.0, NULL, NULL, 0);
