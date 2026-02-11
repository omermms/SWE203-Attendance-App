# Student Attendance Application - SWE203

## 📝 About the Project
This application is a web-based attendance system developed for the **SWE203 - Web Programming** course. It enables students to record their attendance digitally. The project focuses on implementing the **Repository Pattern** to manage data in-memory, ensuring a clean separation between the data logic and the user interface without requiring a physical database.

## 🚀 Key Features
* **In-Memory Repository:** Data is managed through a Repository layer, handling student records during the application lifecycle.
* **Digital Attendance Signing:** Students can easily sign in using the dedicated "Sign Page."
* **Real-Time Tracking:** The system tracks and displays the count of students who have signed in for the current session.
* **Student Management:** A comprehensive list of all students and their attendance status is available for review.

## 🛠 Tech Stack
* **Backend:** ASP.NET Core
* **Architecture:** Repository Pattern
* **Frontend:** HTML5, CSS3, Razor View Engine

## 📸 Project Screenshots

### 1. Main Dashboard
![Main Dashboard](./image_1.png)
*The landing page displaying the course details and current attendance count.*

### 2. Sign Attendance Page
![Sign Page](./image_2.png)
*The interface where students enter their ID to sign the attendance sheet.*

### 3. All Students Directory
![Student List](./image_3.png)
*A complete list of students managed by the Repository.*

### 4. System Overview
![System Overview](./image_4.png)
*Detailed view of the application's navigation and student tracking features.*

## 📂 Installation & Usage
1. Open the project folder in **VS Code**.
2. Ensure you have the .NET SDK installed.
3. Run the command `dotnet run` in the terminal.
4. Open your browser and navigate to `http://localhost:5000`.

---

## ℹ️ Context
This is my **first project** developed for my Web Programming courses. It represents a foundational milestone in learning web architecture, routing, and the implementation of design patterns in ASP.NET Core.