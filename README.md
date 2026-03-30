# 📁 DMS-Dashboard

A Document Management System (DMS) web application built with ASP.NET Core.
Developed as a portfolio project for a software development position in Essen.

## 🚀 Features

- View all documents in a structured table
- Add new documents via form
- Delete documents
- Toggle document status (Entwurf ↔ Freigegeben)
- Live statistics (total, approved, draft)

## 🛠️ Technologies

- ASP.NET Core 8.0 (Razor Pages)
- C# (.NET 8)
- HTML5 / CSS3
- Git & GitHub

## 📋 Requirements

- .NET SDK 8.0
- Ubuntu / WSL / Windows

## ▶️ How to Run
```bash
git clone https://github.com/wijdenham25100/DMS-App.git
cd DMS-App
dotnet run
```

Open browser at: `http://localhost:5000`

## 📂 Project Structure
```
DMS-App/
├── Pages/
│   ├── Index.cshtml        # Frontend (HTML + Razor)
│   └── Index.cshtml.cs     # Backend (C# Logic)
├── Models/
│   └── Dokument.cs         # Document data model
├── wwwroot/                # Static files (CSS, JS)
└── Program.cs              # App entry point
```

## 🎯 Relevance to Position

This project demonstrates:
- ASP.NET Core web development
- DMS/CDE solution concepts
- Document lifecycle management (Draft → Approved)
- Clean code structure with MVC pattern

## 👩‍💻 Author

Wijden Hamadi — Computer Science Student
University: TU Dortmund
