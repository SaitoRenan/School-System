-- Tabelas do sistema. Rodam sozinhas quando o programa liga; se já existem, nada muda.
-- COLLATE utf8mb4_unicode_ci: na busca, "joao" acha "João".

CREATE TABLE IF NOT EXISTS equipe (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    nome     VARCHAR(80)    NOT NULL,
    cpf      CHAR(11)       NOT NULL UNIQUE,
    cargo    ENUM ('Professor', 'Diretor') NOT NULL,
    formacao VARCHAR(100)   NOT NULL,
    telefone VARCHAR(20)    NOT NULL,
    salario  DECIMAL(10, 2) NOT NULL
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS cursos (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(100) NOT NULL UNIQUE,
    area          VARCHAR(60)  NOT NULL,
    carga_horaria INT          NOT NULL
) COLLATE utf8mb4_unicode_ci;

-- Um curso tem muitas disciplinas (1:N). Na versão de console, cada curso só podia ter uma.
CREATE TABLE IF NOT EXISTS disciplinas (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    curso_id      INT          NOT NULL,
    professor_id  INT          NOT NULL,
    nome          VARCHAR(80)  NOT NULL,
    carga_horaria INT          NOT NULL,
    conteudo      VARCHAR(200) NOT NULL,
    UNIQUE (curso_id, nome),
    CONSTRAINT fk_disciplina_curso FOREIGN KEY (curso_id) REFERENCES cursos (id),
    CONSTRAINT fk_disciplina_professor FOREIGN KEY (professor_id) REFERENCES equipe (id)
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS turmas (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    curso_id INT         NOT NULL,
    nome     VARCHAR(40) NOT NULL UNIQUE,
    serie    VARCHAR(40) NOT NULL,
    vagas    INT         NOT NULL,
    CONSTRAINT fk_turma_curso FOREIGN KEY (curso_id) REFERENCES cursos (id)
) COLLATE utf8mb4_unicode_ci;

-- numero é o que o aluno usa para ver o boletim. O sistema cria sozinho: ano + id.
CREATE TABLE IF NOT EXISTS alunos (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    numero     VARCHAR(20) NULL UNIQUE,
    nome       VARCHAR(80) NOT NULL,
    cpf        CHAR(11)    NOT NULL UNIQUE,
    nascimento DATE        NOT NULL,
    telefone   VARCHAR(20) NOT NULL
) COLLATE utf8mb4_unicode_ci;

-- Um aluno pode estar em várias turmas e uma turma tem vários alunos (N:N).
CREATE TABLE IF NOT EXISTS matriculas (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    aluno_id INT  NOT NULL,
    turma_id INT  NOT NULL,
    data     DATE NOT NULL,
    UNIQUE (aluno_id, turma_id),
    CONSTRAINT fk_matricula_aluno FOREIGN KEY (aluno_id) REFERENCES alunos (id),
    CONSTRAINT fk_matricula_turma FOREIGN KEY (turma_id) REFERENCES turmas (id)
) COLLATE utf8mb4_unicode_ci;

-- Uma linha para cada aluno em cada disciplina. Nota vazia (NULL) é diferente de nota zero.
-- A média e a situação não ficam guardadas: são calculadas, então nunca discordam das notas.
CREATE TABLE IF NOT EXISTS notas (
    matricula_id  INT           NOT NULL,
    disciplina_id INT           NOT NULL,
    nota1         DECIMAL(3, 1) NULL,
    nota2         DECIMAL(3, 1) NULL,
    exame         DECIMAL(3, 1) NULL,
    faltas        INT           NOT NULL DEFAULT 0,
    PRIMARY KEY (matricula_id, disciplina_id),
    CONSTRAINT fk_nota_matricula FOREIGN KEY (matricula_id) REFERENCES matriculas (id),
    CONSTRAINT fk_nota_disciplina FOREIGN KEY (disciplina_id) REFERENCES disciplinas (id)
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS usuarios (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    usuario    VARCHAR(40)  NOT NULL UNIQUE,
    senha_hash VARCHAR(200) NOT NULL
) COLLATE utf8mb4_unicode_ci;
