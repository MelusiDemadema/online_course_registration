# Online Course Registration System

A lightweight ASP.NET Core MVC application designed for students to register for courses and admins to manage them. This project specifically demonstrates core **Object-Oriented Programming (OOP)** principles in C#.

## 🚀 Core OOP Concepts Implementation

This project serves as a practical example of the four pillars of OOP:

### 1. Inheritance

- **Base Class**: `User` (Abstract)
- **Derived Classes**: `Student` and `Admin`
- **Logic**: Both `Student` and `Admin` inherit common properties (Email, Password, FullName) and methods from the `User` class, promoting code reuse.

### 2. Abstraction

- **Abstract Classes**: The `User` class is marked as `abstract`, meaning it cannot be instantiated on its own. It defines a template for all users.
- **Interfaces**: `IUserRepository` defines a strict contract for data operations without exposing the underlying implementation details.
- **Abstract Methods**: `GetDashboardUrl()` in the `User` class forces derived classes to provide their own specific dashboard paths.

### 3. Encapsulation

- **Property Protection**: Using C# properties with `get; set;` to control access to data.
- **Logic Isolation**: Classes like `Student` contain their own validation logic, such as `CanRegisterCourse()` and `GetRemainingSlots()`, keeping the data and the methods that operate on it together.
- **Access Modifiers**: Use of `private` and `protected` to hide internal state and implementation details.

### 4. Polymorphism

- **Method Overriding**: `Student` and `Admin` provide their own implementation of `GetDashboardUrl()`, `GetRole()`, and `GetDisplayInfo()` using the `override` keyword.
- **Dynamic Binding**: The system can treat a `Student` or `Admin` object as a `User` type, but call the specific overridden methods at runtime.

---

## 🛠 Tech Stack

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: Entity Framework Core (In-Memory Database)
- **Frontend**: HTML5, CSS3, JavaScript, Razor Pages
- **Authentication**: Session-based custom authentication

---

## 📁 Project Structure

- `Controllers/`: Handles User requests (Auth, Student, Admin).
- `Models/`: Contains OOP entity classes and ViewModels.
- `Data/`: Database context and seeding logic (`AppDbContext`).
- `Views/`: Razor views for the UI.
- `wwwroot/`: Static assets (CSS, JS, Images).

---

## 🚦 Getting Started

1. **Prerequisites**: Install [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. **Clone/Download**: Extract the project files.
3. **Run**:
   - Open terminal in the project root.
   - Execute: `dotnet run`
   - Open browser at: `http://lo
   - calhost:5000` (or the port shown in terminal).

### Default Test Credentials

| Role      | Email                  | Password   |
| :-------- | :--------------------- | :--------- |
| **Admin** | `admin@university.edu` | `admin123` |

_Note: You can register a new Student account directly from the Login page._
