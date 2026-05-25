# 🏥 Appointment Booking Web API

This is a RESTful Web API built using ASP.NET Core for managing doctor appointments.  
It allows users to create, view, update, and delete appointment records stored in a SQL Server database.

---

## 🚀 Features

- Create new appointment
- View all appointments
- View appointment by ID
- Update appointment details
- Delete appointment
- REST API architecture (CRUD operations)
- Clean layered architecture (Controller + Repository pattern)

---

## 🛠️ Technologies Used

- ASP.NET Core Web API
- C#
- SQL Server
- Dapper (Micro ORM)
- REST API
- Visual Studio

---

## 🏗️ Project Structure

- **Controllers** → Handles API requests
- **Repository** → Contains SQL queries and database logic
- **Models** → Defines data structure (Appointment class)
- **Program.cs** → Configures services, middleware, and dependency injection
- **appsettings.json** → Contains database connection string

---

## 📦 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/appointments | Get all appointments |
| GET | /api/appointments/{id} | Get appointment by ID |
| POST | /api/appointments | Create new appointment |
| PUT | /api/appointments/{id} | Update appointment |
| DELETE | /api/appointments/{id} | Delete appointment |

---

## ⚙️ How to Run the Project

1. Clone the repository:git clone https://github.com/amitha-sadhoon/appointmentBooking.git
   
2. Open project in Visual Studio

3. Update database connection string in `appsettings.json`

4. Run database script (create Appointments table)

5. Run the project

6. Open Swagger:https://localhost:5180/swagger

   
---

## 📌 Notes

- This project follows Repository Pattern
- Uses Dapper for lightweight database operations
- Built for learning REST API development in ASP.NET Core

---

## 👩‍💻 Author

Amitha Sadhoon
