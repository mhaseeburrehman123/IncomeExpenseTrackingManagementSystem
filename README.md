# IncomeExpenseTrackingManagementSystem
# 💰 Income and Expense Tracking Management System

A desktop application built with **C# Windows Forms** and **SQL Server** to help users track their income and expenses efficiently.

---

## 🚀 Features

- ✅ User Registration and Login with validation
- ✅ Add, Update, Delete and View **Income** records
- ✅ Add, Update, Delete and View **Expense** records
- ✅ Manage **Categories** for Income and Expenses
- ✅ Dashboard to view overall summary
- ✅ Password visibility toggle
- ✅ Secure password validation (uppercase, lowercase, number, special character)

---

## 🛠️ Built With

| Technology | Purpose |
|------------|---------|
| C# WinForms | Frontend Desktop UI |
| SQL Server Express | Database |
| ADO.NET | Database Connection |
| Visual Studio | IDE |

---

## ⚙️ Prerequisites

Before running this project make sure you have installed:

- Visual Studio 2019/2022
- SQL Server Express
- SQL Server Management Studio (SSMS)
- .NET Framework 4.7.2 or higher

---

## 🗄️ Database Setup

1. Open **SQL Server Management Studio (SSMS)**
2. Open the file `ProjDB_Setup.sql` from the project folder
3. Press **F5** to execute
4. This will create:
   - `ProjDB` database
   - `Users` table
   - `Categories` table
   - `Income` table
   - `Expense` table

---

## 🔧 Configuration

1. Copy `App.config.example` and rename it to `App.config`
2. Open `App.config` and update the connection string:

```xml
<connectionStrings>
    <add name="ProjDB"
         connectionString="Data Source=YOUR_SERVER_NAME\SQLEXPRESS;Initial Catalog=ProjDB;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

3. Replace `YOUR_SERVER_NAME` with your SQL Server name
4. To find your server name run this in SSMS:

```sql
SELECT @@SERVERNAME
```

---

## ▶️ How to Run

1. Clone the repository:

```bash
git clone https://github.com/YourUsername/IncomeExpenseTrackingManagementSystem.git
```

2. Open `IncomeExpenseTrackingManagementSystem.sln` in Visual Studio
3. Set up the database
4. Configure `App.config`
5. Press **F5** to run

---

## 📁 Project Structure
IncomeExpenseTrackingManagementSystem/
│
├── LOGIN.cs                  → Login form
├── SIGNUP.cs                 → Registration form
├── MainForm.cs               → Main navigation form
├── Dashboard.cs              → Summary dashboard
├── Income.cs                 → Income management
├── expense.cs                → Expense management
├── CategoryForm.cs           → Category management
├── App.config.example        → Connection string template
├── ProjDB_Setup.sql          → Database setup script
└── README.md                 → This file



---

## 👤 How to Use

1. **Register** a new account on the Sign Up screen
2. **Login** with your registered credentials
3. **Navigate** using the Main Menu:
   - Add Categories first
   - Then add Income and Expense records
   - View summary on Dashboard

---

## 🔒 Security Notes

- Passwords are validated with strong regex rules
- Connection string is stored in `App.config` (not uploaded to GitHub)
- `App.config` is listed in `.gitignore` for security

---

## 👨‍💻 Author

**M Haseeb Ur Rehman**
- GitHub: [mhaseeburrehman123](https://github.com/YourUsername)

---

## 📝 License

This project is open source and available under the MIT License.
