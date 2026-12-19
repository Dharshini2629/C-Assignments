# C# Assignments

A collection of console application exercises completed as part of a C# learning program. The assignments progress from language fundamentals and object-oriented design to data access, reporting, and test-driven development.

## Assignments

| Day | Project | Topics |
| --- | --- | --- |
| 11 | [Insurance Premium Bands](./Day%2011%20-%20Insurance%20Premium%20Bands/) | BMI classification, records, required and init-only members, pattern matching, and insurance premium bands |
| 12 | [Hospital Billing Model](./Day%2012%20-%20Hospital%20Billing%20Model/) | Visit types, inheritance, abstractions, and billing calculations |
| 13 | [Attendance Records and Reports](./Day%2013%20-%20Attendance%20Records%20and%20Reports/) | Records, value types, validation, and attendance reporting |
| 14 | [Course Waitlist and Roster Export](./Day%2014%20-Course%20Waitlist%20and%20Roster%20Export/) | Waitlist prioritization, sorting, and roster export |
| 15 | [Fee and Discount Engine](./Day%2015%20-%20Fee%20and%20Discount%20Engine/) | Delegates, lambda expressions, and composing discount rules |
| 16 | [LearnerProgressEFCore10](./Day%2016%20-%20LearnerProgressEFCore10/) | Learners, courses, and enrollments with EF Core, SQL Server, and an ADO.NET comparison |
| 17 | [HealthcareReporting](./Day%2017%20HealthcareReporting/) | Patient reports, CSV summaries, extension members, and project conversion exercises |
| 18 | [Defect Reproduction and TDD](./Day%2018%20-%20Defect%20Reproduction%20and%20TDD/) | Discount logic and NUnit tests for defect reproduction and test-driven development |

Some early assignment folders contain multiple exercises in a single `Program.cs`; consult the task comments in each file to see the exercise sections.

## Day 16 database configuration

Day 16 reads the `DefaultConnection` connection string from `appsettings.json`. The checked-in setting uses SQL Server LocalDB. Update it for your SQL Server instance before running the application, then apply the included EF Core migration if the database has not been created:


