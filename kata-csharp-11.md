## Kata: Task Inbox

You are building a tiny task inbox for a team. The database is already running in SQL Server (Docker). Your job is to read tasks and insert a new one using ADO.NET (SqlClient).

If you do not have an instance of SQL Server running in Docker, you can use the following bash command:

```bash
docker run \
  -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=@Admin123" \
  -p 1433:1433 \
  --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

When you connect, remember to inlcude the port in the server name: `localhost,1433`.

## Database

### Table: Tasks

**Columns:**

* Id (int, identity, primary key)
* Title (nvarchar)
* IsDone (bit)
* Priority (int, 1–4)

Priority scale:
1 = Low
2 = Medium
3 = High
4 = Critical

## Application

Create a console app that does this sequence:

1. Load and print all tasks where IsDone = false
2. Insert a new task (choose any title and priority)
3. Load and print all tasks where IsDone = false again (so you can see it appeared)

### Required methods

Implement these two methods:

* `List<TaskItem> GetTasks(bool isDone)`
* `void AddTask(TaskItem task)`

**TaskItem model**

Create a `TaskItem` type with:

* Id (int)
* Title (string)
* IsDone (bool)
* Priority (int)

**Hint for SQL statements:**

* A SELECT that returns Id, Title, IsDone, Priority from Tasks
* A WHERE filter for IsDone using a parameter
* An INSERT that inserts Title, IsDone, Priority using parameters
* Optional: sort results so higher priority appears first

You choose the exact SQL, but you must use parameters (no string concatenation).

**Notes**

* Your program should not crash if the table is empty.
* Print something readable (one line per task is enough).

### Bonus tasks

**Bonus 1: Filter by minimum priority**

Extend `GetTasks` to also accept `minPriority`.

Hint: use a second parameter and a condition that keeps tasks where Priority is greater than or equal to minPriority.

**Bonus 2: Use an enum for Priority in C# (keep int in SQL)**

Create:
`enum Priority { Low = 1, Medium = 2, High = 3, Critical = 4 }`

Conversion hints:

* When inserting, store the numeric value: `(int)task.Priority`
* When reading, cast the int back: `(Priority)reader.GetInt32(priorityIndex)`

**Bonus 3: Mark a task as done**

Implement:

* `void MarkDone(int id)`

Hint: use an UPDATE with an `@id` parameter, and check the returned “rows affected” number.

Reflection

1. What was the most common mistake you made while wiring up SqlCommand/parameters/ExecuteReader or ExecuteNonQuery, and how did you fix it?
2. Which line(s) in your code would break first if the table changed (for example: column order, rename, type change), and why?
3. If you wanted to keep Program.cs clean, what would you extract into a separate class, and what would that class be responsible for?