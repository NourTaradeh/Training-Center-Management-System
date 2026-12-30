# Training Center Management System (TCMS)

A Windows desktop application for managing the daily work of a training center.
Developed as a project for the Visual Programming course.

## Features

**Admin**
- Manage secretary accounts, trainers and courses
- View registration and payment reports

**Secretary**
- Manage trainees and training groups
- Register trainees in courses and assign them to groups
- Record payments with automatic balance calculation

**Business rules**
- No duplicate registrations
- One group per course for each trainee
- No payments above the remaining balance
- No deleting trainers or courses that are in use

## Technologies
C# | .NET 9 | Windows Forms | Entity Framework Core (Code-First) | SQL Server | LINQ

## How to Run
1. Clone the repository and open the solution in Visual Studio.
2. Set your server name in `Data/TCMSContext.cs`.
3. In the Package Manager Console, run:
   ```
   Update-Database
   ```
4. Run the project and log in as Admin: `admin` / `admin123`

> The Admin credentials are fixed in the code as a course requirement, for demo use only.
