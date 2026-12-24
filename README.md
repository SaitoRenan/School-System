# Sistema Escolar

[![Testes](https://github.com/SaitoRenan/School-System/actions/workflows/ci.yml/badge.svg)](https://github.com/SaitoRenan/School-System/actions/workflows/ci.yml)

A web system for a school: courses, classes, enrollment, grades, absences and report cards. Built with C#, ASP.NET Core and MySQL.

It started as a console application, which is still here in [`console/`](console).

![The report card a student sees](docs/boletim.png)

| The grade book of a class | Courses and subjects |
| --- | --- |
| ![The grade book of a class](docs/diario.png) | ![Courses and subjects](docs/cursos.png) |

![On a phone](docs/celular.png)

## What it does

- **Report card:** students see theirs without an account, using the enrollment number and date of birth. Guessing is blocked after a few attempts.
- **Grade book:** one tab per subject. Two grades, final exam and absences for the whole class, saved all together or not at all.
- **Rules:** average 7 passes, 4.0 to 6.9 goes to a final exam, and attendance below 75% fails.
- **Enrollment:** respects the number of seats, even when two people take the last one at the same time.
- **Courses, subjects, classes, students and staff:** create, edit and delete. CPF check digits are verified.
- **Access:** only signed-in users can see or change school data.

## Tech stack

| Part | Technology |
| --- | --- |
| Back end | C#, .NET 10, ASP.NET Core Web API |
| Database | MySQL, with handwritten SQL through Dapper |
| Front end | HTML, CSS and JavaScript modules, no framework |
| Tests | xUnit: the rules, plus the whole API running against a real database |
| Automation | GitHub Actions tests every push on MySQL and TiDB, and checks the Docker image |

## Project structure

```text
web/
├── Banco/         tables, sample data and database connection
├── Models/        classes that mirror the tables, and what the API receives
├── Repositories/  the SQL that reads and writes each table
├── Services/      rules: grades, final exam, attendance, enrollment, passwords
├── Controllers/   API addresses
└── wwwroot/       the screens
testes/            automated tests
console/           the original console version
docs/              screenshots and the study guide (Portuguese)
```

## Run locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and MySQL.

```bash
dotnet run --project web
```

Open http://localhost:5083. The first time, the page asks for your MySQL password and saves it in .NET user secrets, outside the project. Then it creates the database, the tables and the sample data. To edit, sign in with `admin` / `nota-dez` (this password only exists on your computer, not on a hosted site).

Run the tests:

```bash
# Windows PowerShell: $env:TESTE_BANCO="Server=localhost;User=root;Password=YOUR_PASSWORD"
export TESTE_BANCO="Server=localhost;User=root;Password=YOUR_PASSWORD"
dotnet test testes
```

## Deploy

The `Dockerfile` works on any host that runs containers, and [`render.yaml`](render.yaml) is ready for Render. Two settings are required:

| Variable | Value |
| --- | --- |
| `ConnectionStrings__Banco` | `Server=...;Port=...;User=...;Password=...;Database=escola;SslMode=VerifyFull` |
| `Admin__Senha` | the administrator password |

## Guide

[docs/guia.md](docs/guia.md) explains the project in Portuguese: where to start reading, the main rules and exercises.

## License

The font Archivo is under the SIL Open Font License ([details](web/wwwroot/fontes/LICENCA.txt)).
