# Visual-Programming — Student Dormitory Management System

A C# Windows Forms desktop application developed as university coursework for **Visual Programming**. The system streamlines student dormitory administration, including student profile management, monthly payment tracking, and visual reporting with local database integration.

## Features

- **Student Management:** Add, update, and manage student profiles (name, email, phone number, and contact details).
- **Payment Tracking:** Monitor and display monthly payment statuses (`Paid` / `Unpaid`).
- **Visual Reports:** Visualize payment statuses through dynamic pie charts using LiveCharts.
- **Core Modules:** Includes `LoginForm`, `HomePage` (`AnaSayfa`), `ForgetPassword`, and `Gorevli` management workflows.
- **Localization:** User interface in Turkish.
- **Custom UI:** Fully custom-designed interface built with Windows Forms (no external UI design libraries).

## Tech Stack

- **Language:** C# (.NET Framework 4.7.2)
- **UI Framework:** Windows Forms (WinForms)
- **Database:** SQLite (`database.sqbpro`, `databasenew.sqbpro`)
- **ORM / Data Access:** Entity Framework
- **Charting:** LiveCharts

## Project Structure

```text
├── ForgetPassword/       # Password recovery module
├── HomePage/             # Main dashboard & application logic (yurtOtomasyon.csproj)
├── LoginForm/            # User authentication module
├── Setup1/               # Visual Studio installer project
├── Setup2/               # Updated installer project
├── YurtOtomasyon/        # Dormitory automation setup files
├── database.sqbpro       # SQLite database project file
├── databasenew.sqbpro    # Updated SQLite database project file
└── ilimYayma.sln         # Visual Studio solution file

---
**Author:** Sayed Amjad Fawad  
**Student ID:** 2410213509  
**Course:** CPE317 - (A) — Visual Programming (Karabük University)
