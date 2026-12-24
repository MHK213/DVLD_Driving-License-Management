# DVLD -- Driving License Management System

A Windows Forms application developed in C# to manage driving license
operations, from application registration and examination scheduling to
license issuance, renewal, replacement, and detention management.

The project focuses on applying **Three-Tier Architecture**,
object-oriented programming, and separation of concerns to build a
structured and maintainable desktop application.

## Overview

The Driving License Management System (DVLD) organizes the different
operations involved in managing people, users, drivers, applications,
examinations, and driving licenses.

The application follows a layered architecture in which each layer has a
specific responsibility. This separation keeps the presentation
independent from database operations and centralizes business rules
within the Business Logic Layer.

## Technologies Used

- **Programming Language:** C#
- **Framework:** .NET Framework
- **Desktop Application:** Windows Forms (WinForms)
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET
- **Database Language:** T-SQL
- **Architecture:** Three-Tier Architecture
- **Development Environment:** Visual Studio

## Software Architecture

The application follows a **Three-Tier Architecture**, dividing the
system into three independent layers:

```text
                Presentation Layer
                 (DVLD - WinForms)
                        |
                        v
                 Business Layer
                  (DVLD_Business)
                        |
                        v
                Data Access Layer
                 (DVLD_DataAccess)
                        |
                        v
                  SQL Server
                     (DVLD)
```

Each layer communicates with the layer directly below it, ensuring a
clear separation of responsibilities.

### 1. Presentation Layer -- DVLD

The Presentation Layer is responsible for interacting with users and
displaying application data.

It contains Windows Forms and User Controls that provide the
application's interface.

Its responsibilities include:

- Displaying and collecting user input.
- Handling user interactions and navigation.
- Performing input validation at the interface level.
- Displaying information retrieved through the Business Layer.
- Invoking business operations without directly communicating with the
  database.

The interface includes forms and controls for managing people, users,
applications, examinations, drivers, and licenses.

### 2. Business Logic Layer -- DVLD_Business

The Business Logic Layer contains the application's business entities
and operations.

Each business class represents a specific domain entity and acts as an
intermediary between the Presentation Layer and the Data Access Layer.

For example:

- `clsPerson` handles person-related operations.
- `clsUser` manages user-related operations.
- `clsDriver` represents drivers and their related operations.
- `clsApplication` manages general application operations.
- `clsLocalDrivingLicenseApplication` handles local driving license
  applications.
- `clsTestAppointment` manages examination appointments.
- `clsTest` handles examination results.
- `clsLicense` manages driving license operations.

Its main responsibilities include:

- Applying business rules.
- Managing entity information and operations.
- Coordinating operations between related entities.
- Controlling data creation, retrieval, and updates through the Data
  Access Layer.
- Managing the application's business workflows.

### 3. Data Access Layer -- DVLD_DataAccess

The Data Access Layer is responsible for all communication with the SQL
Server database.

It contains dedicated data access classes that encapsulate SQL queries
and database operations.

For example:

- `clsPersonData`
- `clsCountryData`
- `clsLicenseData`

Its responsibilities include:

- Executing database queries.
- Inserting, updating, and deleting records.
- Retrieving records and returning results.
- Performing existence checks and lookups.
- Managing database communication through ADO.NET.

ADO.NET components such as `SqlConnection` and `SqlCommand` are used to
communicate with SQL Server.

Parameterized SQL queries are used when passing values to database
commands.

The Data Access Layer does not contain business rules or user interface
logic.

### ADO.NET Resource Management

The Data Access Layer was updated to improve database resource management
across all DataLayer classes.

ADO.NET objects such as `SqlConnection`, `SqlCommand`, and
`SqlDataReader` are now managed with C# `using` statements. This ensures
that these resources are disposed of automatically when their scope ends,
including when an exception occurs.

This update also removes manual `Close()` calls and unnecessary
`finally` blocks where disposal is handled by `using`.

The changes focus on resource lifecycle management without changing the
existing data-access behavior. SQL queries, method signatures,
parameters, return values, business logic, and exception handling were
preserved.

## Database Design

The application uses a relational SQL Server database named `DVLD`.

The original database structure contains the following main tables:

---

Table Responsibility

---

People Stores personal information.

Countries Stores country information.

Users Stores application user
information.

Drivers Stores driver records.

Applications Stores general application
information.

ApplicationTypes Defines application types and fees.

LocalDrivingLicenseApplications Stores local driving license
application details.

LicenseClasses Defines driving license classes.

Licenses Stores issued driving licenses.

DetainedLicenses Stores detained license records.

TestTypes Defines examination types and fees.

TestAppointments Stores examination appointments.

Tests Stores examination results.

---

### Important Database Modification

The repository originally contained an older version of the database.

During development, the database was modified to support the
application's retake examination workflow.

Specifically, the following column was added to the `TestAppointments`
table:

- `RetakeTestApplicationID` -- an optional reference to the
  application associated with a retake examination.

This modification was necessary to support the relationship between
retake applications and their examination appointments.

Consequently, the database version used by the completed project is not
identical to the older database version originally available in the
repository.

## Main Business Workflows

The architecture is organized around the relationships between the
application's main business entities.

### Local Driving License Application Workflow

The local driving license process follows this general sequence:

```text
Person
  |
  v
Application
  |
  v
LocalDrivingLicenseApplication
  |
  v
Test Appointments
  |
  v
Test Results
  |
  v
Driver
  |
  v
Driving License
```

The workflow connects the different stages of the licensing process
while keeping their responsibilities separated.

It includes:

- Registering and managing people.
- Creating local driving license applications.
- Selecting driving license classes.
- Scheduling vision, written, and street tests.
- Recording examination results.
- Managing retake applications.
- Completing applications and issuing driving licenses.

### License Management

The license management functionality covers several operations:

- Issuing a driving license for the first time.
- Renewing an existing license.
- Replacing a lost or damaged license.
- Detaining a driving license.
- Releasing a detained driving license.
- Viewing driver license information and history.

License operations are coordinated through the Business Layer, which
communicates with the corresponding Data Access classes.

### Application Management

The system also manages application-related operations, including:

- Managing application types.
- Managing application fees.
- Managing test types and fees.
- Listing and searching applications.
- Updating and cancelling applications.
- Managing examination appointments.

## Main Modules

The application is organized into the following functional areas:

**People Management** - Add, edit, view, and search people. - Manage
personal information and images. - Retrieve country information.

**User Management** - Add and manage system users. - Activate and
deactivate users. - Manage account information and passwords.

**Driver Management** - Manage driver records. - Retrieve drivers'
licenses.

**Application Management** - Manage local driving license
applications. - Manage application types. - Handle application
cancellation and completion.

**Test Management** - Manage test types. - Schedule test appointments. -
Record test results. - Handle retake examinations.

**License Management** - Issue first-time licenses. - Renew and replace
licenses. - Detain and release licenses. - View license information and
history.

**Account Management** - View current user information. - Change
passwords. - Sign out.

## Important Implementation Details

### Separation of Concerns

Database operations are isolated in the Data Access Layer, business
operations are handled in the Business Layer, and user interactions
remain in the Presentation Layer.

This prevents the user interface from becoming responsible for database
queries and business operations.

### Entity Relationships

The system separates different concepts instead of combining them into a
single entity.

For example:

- A Person represents an individual.
- A User represents an account with access to the application.
- A Driver represents an individual registered as a driver.
- An Application represents a general application.
- A LocalDrivingLicenseApplication represents a specific type of
  application.
- A TestAppointment represents an examination appointment.
- A Test represents an examination result.
- A License represents an issued driving license.

This organization reflects the relationships and responsibilities within
the driving license management process.

### Data Integrity

SQL Server foreign key constraints help maintain relationships between
records and prevent invalid deletion of referenced data.

For example, a person cannot be deleted while other records reference
that person.

## Project Limitations and Incomplete Work

Although the main project functionality has been completed, one planned
addition remains unfinished:

- **International Driving License (`internationalLicense`):** The
  addition of international license functionality was not completed.

The existing license management functionality should therefore not be
interpreted as including a completed international licensing workflow.

## Conclusion

DVLD is a practical implementation of a layered desktop application
using C#, WinForms, ADO.NET, and SQL Server.

Beyond its driving license management functionality, the project
demonstrates how to organize a software application into independent
layers, separate business responsibilities from database operations, and
coordinate related entities through structured business workflows.

The main focus throughout development was maintaining a clear
architecture and keeping the responsibilities of the Presentation,
Business Logic, and Data Access layers distinct.
