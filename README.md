# 🏫 School Management System (MVC + Web API)

## 📌 Overview
School Management System is a full-stack ASP.NET Core application that consists of:
- **Backend API** (`SchoolApi`) – Handles CRUD operations for Students and Departments.
- **Frontend MVC App** (`SchoolMvcApp`) – Consumes the API and provides an admin panel for managing school data.

This project is built using **ASP.NET Core MVC**, **ASP.NET Core Web API**, **Entity Framework Core**, and **Identity** for authentication.

---

## ✨ Features
- 🔐 **Admin Authentication** (Username: `Admin`, Password: `Admin`)
- 🏫 **Department Management** (Create, Edit, Delete, List)
- 🎓 **Student Management** (Create, Edit, Delete, List)
- 🌐 **REST API** for Students & Departments
- 📄 Responsive UI with Bootstrap

---

## 📑 Pages

### 🔑 Authentication
- `/Account/Login` → Admin login page  
- `/Account/AccessDenied` → Access denied page  

### 🏫 Department Management
- `/Department/Index` → List all departments  
- `/Department/Create` → Add a new department  
- `/Department/Edit/{id}` → Edit department  
- `/Department/Delete/{id}` → Delete department  

### 🎓 Student Management
- `/Students/Index` → List all students  
- `/Students/Create` → Add a new student  
- `/Students/Edit/{id}` → Edit student  
- `/Students/Delete/{id}` → Delete student  

---

## 🛠 Getting Started

### 1️⃣ Clone the repository
```bash
git clone https://github.com/AbdullahRana18/SchoolManagementSystem.git
cd SchoolManagementSystem


## 📂 Project Structure

SchoolProjects/
│
├── SchoolApi/ # ASP.NET Core Web API (Backend)
│ ├── Controllers/
│ ├── Models/
│ ├── Data/
│ └── Program.cs
│
└── SchoolMvcApp/ # ASP.NET Core MVC (Frontend)
├── Controllers/
├── Models/
├── Views/
└── Program.cs



2️⃣ Open the solution in Visual Studio
Open SchoolApi.sln to run the API

Open SchoolMvcApp.sln to run the MVC Frontend

3️⃣ Set up Database
Update appsettings.json in both projects with your SQL Server connection string.

Run migrations:
dotnet ef database update

4️⃣ Run the Applications
Start SchoolApi (API will run on http://localhost:PORT/api)

Start SchoolMvcApp (MVC will run on http://localhost:PORT/)

🔑 Admin Login
Username: Admin
Password: Admin

📦 Technologies Used
ASP.NET Core MVC

ASP.NET Core Web API

Entity Framework Core

SQL Server

Bootstrap 5

Identity Authentication

📌 Notes
This project is for learning and demonstration purposes.

API and MVC frontend are separate projects inside the same repository.





