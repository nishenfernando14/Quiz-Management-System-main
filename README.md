# Quiz Management System

A comprehensive Windows Forms desktop application built using C# and .NET Framework for managing and taking quizzes. The system features a modern user interface powered by MetroModernUI and uses SQL Server for robust data management. It supports role-based access control with distinct functionalities for Administrators and Users (Students).

## Features

### Admin Features
* **Admin Dashboard:** Centralized hub for system management.
* **Manage Subjects:** Add, update, and organize different quiz subjects.
* **Manage Questions:** Add and manage questions for specific subjects (`AddQuestionForm`).
* **View Users:** Monitor and manage registered users (`ViewUsersForm`).
* **View Results:** Track quiz performances and scores of all users (`ViewResults`).

### User Features
* **User Dashboard:** Dedicated portal for students to access their quizzes.
* **Take Quizzes:** Interactive quiz-taking interface (`QuizForm`).
* **Score Tracking:** View results upon completing quizzes.

### General Features
* Secure Login system (`LoginForm`).
* Modern UI design using MetroFramework.
* Modular database handling (`DBHelper.cs`).

## Technology Stack
* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **Database:** Microsoft SQL Server (`System.Data.SqlClient`)
* **UI Library:** MetroModernUI (via NuGet)

## Project Structure
* `QuizManagementSystem/` - Contains all the application source code (Forms, Models, Configs).
* `Queries/` - Contains the `Project.sql` script files required to initialize the database schema.
* `pictures/` - Application assets.

## Setup Instructions

### Prerequisites
* Visual Studio (2019/2022 recommended)
* Microsoft SQL Server & SQL Server Management Studio (SSMS)

### Installation
1. **Clone or Download** the repository to your local machine.
2. **Database Setup:** 
   * Open SSMS.
   * Locate the `Queries/Project.sql` file in the project directory.
   * Execute the script to create the database and required tables.
3. **Configure Connection:**
   * Open the project in Visual Studio (`QuizManagementSystem.sln`).
   * Open `App.config` (or check inside `DBHelper.cs`).
   * Update the database connection string to match your local SQL Server instance.
4. **Restore Packages:**
   * Build the solution to automatically restore the NuGet packages (MetroModernUI, System.Data.SqlClient, System.Configuration.ConfigurationManager).
5. **Run the Application:**
   * Press `F5` or click **Start** in Visual Studio to launch the system.

## License
This project is for educational purposes. Please refer to individual library licenses like `MetroModernUI` in the `packages` directory for third-party usage terms.
