# C# Naming Conventions & Coding Standards

This file is the authoritative source of truth for all code generation, refactoring, and file creation in this project. All conventions below must be strictly followed.

---

## Table of Contents

1. [Files](#1-files)
2. [Variables](#2-variables)
3. [Methods](#3-methods)
4. [Classes & Fields](#4-classes--fields)
5. [Comments & Documentation](#5-comments--documentation)

---

## 1. Files

### 1.0 Naming

File names follow **PascalCase** followed by the `.cs` extension.

```csharp
// Do
Student.cs
StudentService.cs

// Don't
student.cs
studentService.cs
Student_Service.cs
```

### 1.1 Partial Class Files

Partial class files represent nested aspects of a root class, separated by dots.

```csharp
// Do
StudentService.Validations.cs
StudentService.Exceptions.cs
StudentService.Validations.Add.cs

// Don't
StudentServiceValidations.cs
StudentService_Validations.cs
```

Structure example:
- `StudentService.cs`
  - `StudentService.Validations.cs`
  - `StudentService.Exceptions.cs`

---

## 2. Variables

### 2.0 Naming

Variable names must be **concise** and representative of the nature and quantity of the value they hold.

#### 2.0.0 Full Names — No Abbreviations

```cs
// Do
var student = new Student();
students.Where(student => student.Score > 100);

// Don't
var s = new Student();
var stdnt = new Student();
students.Where(s => s.Score > 100);
```

#### 2.0.1 Plurals

Use plural names for collections — do not suffix with the type name.

```cs
// Do
var students = new List<Student>();

// Don't
var studentList = new List<Student>();
```

#### 2.0.2 No Type Suffixes in Names

```cs
// Do
var student = new Student();

// Don't
var studentModel = new Student();
var studentObj = new Student();
```

#### 2.0.3 Null / Default Values

If a variable holds a default value (e.g. `null`, `0`) and is not expected to change, its name must reflect that.

```cs
// Do
Student noStudent = null;
int noChangeCount = 0;

// Don't
Student student = null;
int changeCount = 0;
```

---

### 2.1 Declarations

#### 2.1.0 Clear Types — Use `var`

If the right-hand side makes the type obvious, use `var`.

```cs
// Do
var student = new Student();

// Don't
Student student = new Student();
```

#### 2.1.1 Semi-Clear Types — Explicit Declaration

If the right-hand side is a method call whose return type is not obvious at a glance, declare the type explicitly.

```cs
// Do
Student student = GetStudent();

// Don't
var student = GetStudent();
```

#### 2.1.2 Unclear / Anonymous Types — Use `var`

```cs
// Do
var student = new
{
    Name = "Hassan",
    Score = 100
};
```

#### 2.1.3 Single-Property Initializers

Assign a single property after construction rather than using an object initializer block.

```cs
// Do
var inputStudentEvent = new StudentEvent();
inputStudentEvent.Student = inputProcessedStudent;

// Don't
var inputStudentEvent = new StudentEvent
{
    Student = inputProcessedStudent
};
```

For two or more properties, use the object initializer block:

```cs
// Do
var studentEvent = new StudentEvent
{
    Student = someStudent,
    Date = someDate
};

// Don't
var studentEvent = new StudentEvent();
studentEvent.Student = someStudent;
studentEvent.Date = someDate;
```

---

### 2.2 Organization

#### 2.2.0 Line Length Breakdown

If a variable declaration exceeds **120 characters**, break after the `=` sign.

```cs
// Do
List<Student> washingtonSchoolsStudentsWithGrades =
    await GetAllWashingtonSchoolsStudentsWithTheirGradesAsync();

// Don't
List<Student> washingtonSchoolsStudentsWithGrades = await GetAllWashingtonSchoolsStudentsWithTheirGradesAsync();
```

#### 2.2.1 Multiple Declarations

- Declarations that span **two or more lines** must have a blank line before and after them.
- Declarations that are each **one line** must be stacked with **no blank lines** between them.

```cs
// Do
Student student = GetStudent();

List<Student> washingtonSchoolsStudentsWithGrades =
    await GetAllWashingtonSchoolsStudentsWithTheirGradesAsync();

School school = await GetSchoolAsync();

// Do — single-line declarations stacked
Student student = GetStudent();
School school = await GetSchoolAsync();

// Don't — unnecessary blank line between single-liners
Student student = GetStudent();

School school = await GetSchoolAsync();
```

---

## 3. Methods

### 3.0 Naming

Method names must be a **precise, short summary** of what the method does, including its synchrony.

#### 3.0.0 Must Contain a Verb

```cs
// Do
public List<Student> GetStudents() { ... }

// Don't
public List<Student> Students() { ... }
```

#### 3.0.1 Async Suffix

Any method returning `Task` or `ValueTask` must be postfixed with `Async`.

```cs
// Do
public async ValueTask<List<Student>> GetStudentsAsync() { ... }

// Don't
public async ValueTask<List<Student>> GetStudents() { ... }
```

#### 3.0.2 Explicit Input Parameters

Parameters must be named to reflect what property or concept they represent — no generic names.

```cs
// Do
public async ValueTask<Student> GetStudentByNameAsync(string studentName) { ... }

// Don't
public async ValueTask<Student> GetStudentByNameAsync(string text) { ... }
public async ValueTask<Student> GetStudentByNameAsync(string name) { ... }
```

#### 3.0.3 Action Parameters in Method Name

When a method performs an action on a specific parameter, include that parameter in the method name.

```cs
// Do
public async ValueTask<Student> GetStudentByIdAsync(Guid studentId) { ... }

// Don't
public async ValueTask<Student> GetStudentAsync(Guid studentId) { ... }
```

#### 3.0.4 Passing Parameters

If the passed variable name matches the parameter name (in part or in full), aliases are not required. Otherwise, use named arguments.

```cs
// Assume: Student GetStudentByNameAsync(string studentName);

// Do
string studentName = "Todd";
Student student = await GetStudentByNameAsync(studentName);

// Also, Do
Student student = await GetStudentByNameAsync(studentName: "Todd");

// Also, Do (partial match is acceptable)
Student student = await GetStudentByNameAsync(toddName);

// Don't
Student student = await GetStudentByNameAsync("Todd");
Student student = await GetStudentByNameAsync(todd);
```

---

### 3.1 Organization

#### 3.1.0 One-Liners — Fat Arrow

Any method with exactly one line of code must use a fat arrow (`=>`).

```cs
// Do
public List<Student> GetStudents() => this.storageBroker.GetStudents();

// Don't
public List<Student> GetStudents()
{
    return this.storageBroker.GetStudents();
}
```

If a fat-arrow one-liner exceeds **120 characters**, break after `=>` with one extra tab indent.

```cs
// Do
public async ValueTask<List<Student>> GetAllWashingtonSchoolsStudentsAsync() =>
    await this.storageBroker.GetStudentsAsync();

// Don't
public async ValueTask<List<Student>> GetAllWashingtonSchoolsStudentsAsync() => await this.storageBroker.GetStudentsAsync();
```

#### 3.1.1 Multiple-Liners — Must Have Scope

Methods with multiple statements must use a `{ }` block — not fat arrows.

```cs
// Do
public Student AddStudent(Student student)
{
    ValidateStudent(student);

    return this.storageBroker.InsertStudent(student);
}

// Also, Do (chained multi-liner)
public Student AddStudent(Student student)
{
    return this.storageBroker.InsertStudent(student)
        .WithLogging();
}

// Don't
public Student AddStudent(Student student) =>
    this.storageBroker.InsertStudent(student)
        .WithLogging();
```

#### 3.1.2 Return Spacing

In multi-liner methods, place a **blank line before the final `return`** statement.

```cs
// Do
public List<Student> GetStudents()
{
    StudentsClient studentsApiClient = InitializeStudentApiClient();

    return studentsApiClient.GetStudents();
}

// Don't
public List<Student> GetStudents()
{
    StudentsClient studentsApiClient = InitializeStudentApiClient();
    return studentsApiClient.GetStudents();
}
```

#### 3.1.3 Multiple Calls — Spacing Rules

- If two consecutive calls are each under 120 characters, stack them (no blank line).
- If either call spans multiple lines, separate them with a blank line.
- Always place a blank line before the final `return`.

```cs
// Do — both fit on one line
public List<Student> GetStudents()
{
    StudentsClient studentsApiClient = InitializeStudentApiClient();
    List<Student> students = studentsApiClient.GetStudents();

    return students;
}

// Do — first call is multi-line → blank line between them
public async ValueTask<List<Student>> GetStudentsAsync()
{
    StudentsClient washingtonSchoolsStudentsApiClient =
        await InitializeWashingtonSchoolsStudentsApiClientAsync();

    List<Student> students = studentsApiClient.GetStudents();

    return students;
}
```

#### 3.1.4 Declaration Length

A method declaration line must not exceed **120 characters**. Break before the parameters if needed.

```cs
// Do
public async ValueTask<List<Student>> GetAllRegisteredWashingtonSchoolsStudentsAsync(
    StudentsQuery studentsQuery)
{
    ...
}

// Don't
public async ValueTask<List<Student>> GetAllRegisteredWashingtonSchoolsStudentsAsync(StudentsQuery studentsQuery)
{
    ...
}
```

#### 3.1.5 Multiple Parameters

If a method call with multiple parameters exceeds 120 characters, place **one parameter per line**.

```cs
// Do
List<Student> redmondHighStudents = await QueryAllWashingtonStudentsByScoreAndSchoolAsync(
    MinimumScore: 130,
    SchoolName: "Redmond High");

// Don't
List<Student> redmondHighStudents = await QueryAllWashingtonStudentsByScoreAndSchoolAsync(
    MinimumScore: 130, SchoolName: "Redmond High");
```

#### 3.1.6 Method Chaining (Uglification/Beautification)

Chain calls with progressive indentation — each subsequent call gets one additional tab. This deliberately "uglifies" long chains as a forcing function to break them into smaller pieces.

```csharp
// Do
students.Where(student => student.Name is "Elbek")
    .Select(student => student.Name)
        .ToList();

// Don't
students
    .Where(student => student.Name is "Elbek")
    .Select(student => student.Name)
    .ToList();
```

---

## 4. Classes & Fields

### 4.0 Class Naming

#### 4.0.0 Models

Do not suffix model class names with `Model`.

```cs
// Do
class Student { ... }

// Don't
class StudentModel { ... }
```

#### 4.0.1 Services

Use **singular** form. The suffix `Service` is required; no alternative suffixes.

```cs
// Do
class StudentService { ... }

// Don't
class StudentsService { ... }
class StudentBusinessLogic { ... }
class StudentBL { ... }
```

#### 4.0.2 Brokers

Use **singular** form with `Broker` suffix.

```cs
// Do
class StudentBroker { ... }

// Don't
class StudentsBroker { ... }
```

#### 4.0.3 Controllers

Use **plural** form to reflect RESTful endpoint paths (e.g. `/api/students`).

```cs
// Do
class StudentsController { ... }

// Don't
class StudentController { ... }
```

---

### 4.1 Fields

#### 4.1.0 Naming

Class fields use **camelCase** — no leading underscore, no PascalCase.

```cs
// Do
class StudentsController
{
    private readonly string studentName;
}

// Don't
class StudentController
{
    private readonly string StudentName;  // PascalCase — wrong
    private readonly string _studentName; // underscore prefix — wrong
}
```

Field naming follows the same rules as variable naming (see §2.0).

#### 4.1.1 Referencing with `this`

Always use the `this` keyword when referencing a private field to distinguish it from method/constructor-scoped variables.

```cs
// Do
class StudentsController
{
    private readonly string studentName;

    public StudentsController(string studentName)
    {
        this.studentName = studentName;
    }
}

// Don't
class StudentsController
{
    private readonly string _studentName;

    public StudentsController(string studentName)
    {
        _studentName = studentName;
    }
}
```

---

### 4.2 Instantiations

#### 4.2.0 Input Parameter Aliases

Use variable names when they match the parameter name; use named arguments when passing literal values.

```cs
// Do
int score = 150;
string name = "Josh";
var student = new Student(name, score);

// Also, Do
var student = new Student(name: "Josh", score: 150);

// Don't
var student = new Student("Josh", 150);

// Also, Don't
Student student = new (...);  // use var when type is explicit
```

#### 4.2.1 Honor Property Declaration Order

When instantiating with an object initializer or constructor, the order of property/argument assignment must match the order of declaration in the class.

```cs
// Class declares: Id, then Name
public class Student
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

// Do — matches declaration order
var student = new Student
{
    Id = Guid.NewGuid(),
    Name = "Elbek"
};

// Don't — reversed order
var student = new Student
{
    Name = "Elbek",
    Id = Guid.NewGuid()
};
```

---

## 5. Comments & Documentation

### 5.0 General Rule

Comments may only be used to explain **what the code cannot**. Do not restate what the code already expresses.

### 5.1 Copyright Headers

Use the following exact format for copyright comments. Dashes must be exactly as shown.

```csharp
// Do
// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

// Don't — XML-style copyright block
//----------------------------------------------------------------
// <copyright file="StudentService.cs" company="OpenSource">
//      Copyright (C) Coalition of the Good-Hearted Engineers
// </copyright>
//----------------------------------------------------------------

// Also, Don't — block comment style
/*
 * ==============================================================
 * Copyright (c) Coalition of the Good-Hearted Engineers
 * FREE TO USE TO CONNECT THE WORLD
 * ==============================================================
 */
```

### 5.2 Method Documentation

Methods that call code that is inaccessible at dev-time, or that perform a complex operation, must include documentation covering:

- **Purposing** — what the method is intended to do
- **Incomes** — inputs and their meanings
- **Outcomes** — expected outputs or state changes
- **Side Effects** — any observable effects beyond the return value
