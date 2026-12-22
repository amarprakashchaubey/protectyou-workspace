# ProtectYou – Claims Workbench

A full-stack Claims Management Workbench built for insurance claim adjusters to view, search, filter, and manage insurance claims.

## 1. Technology Stack

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core 10
- SQL Server
- Swagger / OpenAPI

### Frontend
- Angular 19
- TypeScript
- HTML5
- CSS3
- Angular HttpClient

### Development Tools
- Visual Studio
- Visual Studio Code
- SQL Server Management Studio
- Git and GitHub

## 2. Features Implemented

- Claims dashboard displaying available claims.
- Search claims by claim number, customer name, or policy number.
- Filter claims by status and claim type.
- View detailed claim information.
- Update claim status.
- Maintain claim status history.
- Add communication notes to claims.
- Upload claim-related documents.
- Persist claim information using SQL Server.

## 3. Project Structure

```text
ProtectYou/
│
├── protectYou_API/
│   └── protectYou_API/
│       ├── Controllers/
│       │   └── ClaimsController.cs
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── DbInitializer.cs
│       ├── DTOs/
│       ├── Models/
│       │   ├── Claim.cs
│       │   ├── ClaimDocument.cs
│       │   ├── ClaimMessage.cs
│       │   └── ClaimStatusHistory.cs
│       ├── Migrations/
│       ├── Program.cs
│       └── appsettings.json
│
└── protectyou-ui/
    └── src/
        └── app/
            ├── models/
            ├── services/
            └── pages/
                ├── claims-dashboard/
                └── claim-details/
```

## 4. How to Run Locally

### Prerequisites

Install the following:
- .NET 10 SDK
- Node.js and npm
- Angular CLI
- SQL Server
- SQL Server Management Studio
- Visual Studio / VS Code

### Step 1: Clone the repository

```bash
git clone https://github.com/amarprakashchaubey/protectyou-workspace.git

cd ProtectYou
```

### Step 2: Configure the database

Create a SQL Server database named:

```text
ProtectYouDb
```

Update the connection string in the backend `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProtectYouDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
}
```

Update the server name if your SQL Server instance uses a named instance, for example `localhost\\SQLEXPRESS`.

### Step 3: Run backend migrations

Navigate to the backend project directory:

```bash
cd protectYou_API/protectYou_API
```

Run:

```bash
dotnet restore
dotnet ef database update
```

If the EF Core CLI tool is not installed, install it first:

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
```

### Step 4: Start the backend API

```bash
dotnet run
```

The API will be available at the configured local launch URL.

Swagger UI can be accessed at:

```text
https://localhost:7021/swagger
```

### Step 5: Start the Angular application

Open another terminal and navigate to the frontend directory:

```bash
cd protectyou-ui
```

Install dependencies:

```bash
npm install
```

Start Angular:

```bash
ng serve
```

Open the application:

```text
http://localhost:4200
```

### Step 6: Verify the application

- Open the claims dashboard.
- Search for a claim using its claim number.
- Open claim details.
- Update the claim status.
- Add a communication note.
- Upload a document.
- Verify the updated records in SQL Server.

Sample claims are inserted through the backend database initializer when the application starts and the claims table is empty.

## 5. Key Design Decisions

### 1. Modular Monolith Architecture

Used a modular monolithic architecture instead of microservices because the assessment scope is limited and does not require independent service deployment.

Backend responsibilities are separated into controllers, models, DTOs, and data access.

### 2. SQL Server as Database

Selected SQL Server for relational data storage and structured relationships between claims, status history, communication notes, and documents.

Entity Framework Core is used for database operations and migrations.

### 3. Angular Standalone Components

Used Angular standalone components to keep the frontend modular and avoid unnecessary NgModule configuration.

### 4. RESTful API Design

Implemented separate API endpoints for claim retrieval, status updates, communication notes, document uploads, and status history.

### 5. Status History Tracking

Every successful status update records the previous status, new status, and change timestamp.

This provides an audit trail of claim status changes.

### 6. Document Storage

Document metadata is stored in SQL Server, while uploaded files are stored locally in the backend uploads directory.

This keeps binary file content separate from relational claim data.

### 7. CORS Configuration

Configured CORS to allow requests from the Angular development server running at `http://localhost:4200`.

## 6. Known Gaps and Limitations

- Authentication and role-based authorization are not implemented.
- Document files are stored locally rather than in cloud or centralized storage.
- Document download and preview functionality is not implemented.
- Document file-type validation and advanced security checks need improvement.
- Communication notes do not currently support editing or deletion.
- Search and filtering are basic and could be optimized for larger datasets.
- Automated unit and integration tests have not yet been implemented.
- Error handling and user notifications can be improved.
- Pagination is not yet implemented.

## 7. What I Would Tackle Next

If given additional development time, I would prioritize:

1. **Security:** Implement JWT authentication and role-based access for adjusters and administrators.
2. **Document Management:** Add secure document download, preview, file-type validation, and centralized storage.
3. **Testing:** Add unit tests for business logic and integration tests for API endpoints.
4. **Performance:** Implement server-side pagination, optimized queries, and appropriate database indexes.
5. **Auditability:** Extend audit tracking to capture user information and timestamps for important claim operations.
6. **User Experience:** Add improved loading indicators, validation messages, confirmation dialogs, and responsive layouts.
7. **Deployment:** Containerize the application and prepare deployment configuration.

## 8. AI-Assisted Development

AI development tools were used during implementation to support:
- Project setup and architecture planning.
- API and frontend implementation.
- Debugging and resolving integration issues.
- Reviewing implementation approaches.

AI-generated suggestions were reviewed and tested before being incorporated. A separate AI Working Journal documents the prompts, suggestions, decisions, and verification performed during development.

## 9. Conclusion

ProtectYou Claims Workbench provides a working foundation for managing insurance claims through an Angular frontend, ASP.NET Core Web API, and SQL Server database.

The solution focuses on maintainability, clear separation of responsibilities, and the core claim-management workflow while leaving room for future security, performance, and scalability improvements.
