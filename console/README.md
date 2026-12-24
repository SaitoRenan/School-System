# School Management System

A console-based school management system developed in C# using object-oriented programming and a layered architecture.

## Overview

This project demonstrates the organization of an academic management application, with models representing students, teachers, directors, courses, subjects, classes, and enrollments.

The application uses a generic repository to manage in-memory collections and a controller-view structure to organize registration and data display operations.

## Features

- Student, teacher, and director registration.
- Course and subject management.
- Class and enrollment registration.
- Generic repository for storing and retrieving objects.
- Console-based reports displaying registered records.
- Object-oriented modeling with inheritance and method overriding.

## Technologies

- C#
- .NET 10
- Object-Oriented Programming (OOP)
- Generic Collections
- LINQ

## Project Structure

```text
School-System/
├── Controllers/
├── Models/
├── Repositories/
├── Views/
└── Program.cs
```

## Architecture

The project separates responsibilities into different components:

- **Models:** Represent the academic entities and their relationships.
- **Controllers:** Coordinate registration and data retrieval operations.
- **Repositories:** Provide generic in-memory collection operations.
- **Views:** Display information and reports in the console.

## Data Storage

The application currently uses in-memory collections. Sample records are initialized in `Program.cs` and are not persisted after the application closes.

No database integration is currently implemented.

## Getting Started

### Requirements

- .NET 10 SDK
- An IDE such as JetBrains Rider or Visual Studio

### Run the project

```bash
dotnet restore
dotnet run
```

## Learning Objectives

This project was developed to practice:

- Object-oriented programming.
- Inheritance and polymorphism.
- Generic classes and collections.
- Separation of responsibilities.
- Basic application architecture in C#.

## Future Improvements

- Database integration.
- Data persistence.
- Input validation.
- Interactive registration menus.
- Automated tests.

---

Developed as an academic project using C# and .NET.
