# TraceDatabaseEO

**TraceDatabaseEO** is a Windows Forms C# application designed to **trace** `cq_action` and `cq_task` records in an **Eudemons Online private server** database.  
It helps server developers and administrators understand the flow of action IDs and task IDs more clearly.

## ✨ Features
- 🔌 Connect/Disconnect to MySQL with a single button.
- 📂 Easily select and switch between databases.
- 🔍 Trace `cq_action` with output format matching the original PHP tool.
- 📑 Automatically trace related `cq_task` records for all found action IDs.
- 📋 **Select All**, **Copy All**, and **Clear** output functions.
- 🔒 Safe SQL output format (`REPLACE INTO`, `INSERT INTO`) without formatting issues.

## 📦 Requirements
- .NET 6.0 or later
- `MySql.Data.dll` (version 8.0.23)
- MySQL server with Eudemons Online database

## 🚀 How to Use
1. **Launch the application** and enter MySQL connection details (IP, port, username, password).
2. Click **Connect** to connect to the server.
3. Select the target database from the dropdown list.
4. Enter the **NPC Action ID** you want to trace.
5. Click **Trace Action ->** to generate the SQL output.
6. Use **Copy All** to copy the results.

