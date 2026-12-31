# DataArc Orchestration Framework Demo

<img width="5120" height="2820" alt="OrchestrationFrameworkDemo" src="https://github.com/user-attachments/assets/ec60902e-dc7f-45da-b319-e24e779aac43" />

A public, end-to-end demonstration of **use-case-oriented orchestration in .NET**.

This repository shows how DataArc can keep business policy, application coordination, persistence mechanics, observability, and presentation concerns separate without requiring every use case to grow into a collection of repositories, handlers, commands, queries, and persistence-aware services.

The demo uses multiple EF Core `DbContext` boundaries over a single physical SQL Server database and coordinates one employee onboarding use case across Identity, HR, Finance, IT, and Operations.

---

## Version 2.1.0 — Assembly-separated modular monolith

Version 2.1.0 introduces physical separation of the application, domain, orchestration, and persistence modules while preserving the existing in-process transactional employee onboarding workflow.

The architecture intentionally remains a modular monolith.

This release introduces:

- Module-specific application assemblies.
- Module-specific orchestration assemblies.
- Module-specific persistence assemblies.
- Use-case-oriented organization across architectural layers.
- A dedicated Persistence SharedKernel.
- Independent persistence module registration.
- Complete database composition across physically separated assemblies.
- Expanded employee onboarding response contracts.
- Enhanced end-to-end integration testing.

The existing business policies, relational database structure, and transactional behavior are preserved.

This establishes a validated architectural baseline for future evolution towards independently hosted microservices.

---

## DataArc ecosystem and Microsoft Learn

This demonstration is built around reusable components of the **DataArc .NET ecosystem**.

**DataArc.EntityFrameworkCore** is listed in Microsoft's [EF Core tools and extensions documentation](https://learn.microsoft.com/en-us/ef/core/extensions/#dataarcentityframeworkcore).

The listing makes the library discoverable to EF Core developers; it is not a Microsoft certification or endorsement.

- **[DataArc.EntityFrameworkCore (free)](https://github.com/SolidArcSoftware/DataArc.EntityFrameworkCore)** — reusable EF Core bulk and parallel execution capabilities.
- **DataArc.Orchestrator and DataArc.Observer (free)** — explicit use-case orchestration and in-process observation, both usable independently of this demo.
- **DataArc.EntityFrameworkCore.SqlServer (commercial)** — advanced SQL Server capabilities, including multi-DbContext transaction coordination and the DDL Builder exercised by this repository's integration test.

**[Explore free packages and commercial SQL Server licensing](https://dataarc.dev/Content/Pricing/Pricing)**

> The runnable Web UI/API demo uses the supplied SQL setup script. The integration-test path that exercises the commercial SQL Server DDL Builder requires a valid DataArc licence or configured server key. See [Integration-test licensing](#integration-test-licensing) below.

---

## Why use a dedicated orchestration layer?

The goal is not to remove architectural boundaries. The goal is to stop creating abstractions simply because a pattern says they must exist.

A dedicated orchestration layer helps avoid:

- **Repositories for repository's sake**
- **Repositories for every database or persistence permutation**
- **CQRS + command/query + handler proliferation where the use case does not need it**
- **Multiple command/query classes for every database-column or persistence permutation**
- **Handler and event-handler sprawl**
- **Application services that know too much about EF Core, transactions, connections, or save order**

Traditional application-layer plumbing can become surprisingly large when a single use case needs to read state, apply business rules, write to several persistence boundaries, emit events, and commit atomically.

DataArc takes a different approach:

> **A use case may query and command within the same explicit orchestrator when that is what the use case actually requires.**

The orchestrator coordinates infrastructure and persistence.

The domain owns business rules.

The application service coordinates the use case.

Ports isolate the application from orchestration implementation.

Observers provide logs, traces, metrics, and other reactions to domain decisions.

That keeps the code aligned with the business operation rather than forcing the business operation to align with a plumbing pattern.

---

## What this demo demonstrates

The employee onboarding use case crosses five application persistence boundaries:

| Module | Responsibility |
|---|---|
| Auth | Resolves the existing Identity user |
| HR | Creates the employee and department assignment |
| Finance | Creates the payroll record |
| IT | Creates the access request |
| Operations | Creates the onboarding task |

The use case is intentionally implemented as a single in-process, transactional workflow.

If execution succeeds, the transaction commits once.

If a persistence or system failure occurs, the transaction is rolled back and the exception propagates as a technical failure.

Business rejection is handled earlier by domain policy and is **not** represented as a failed persistence operation.

---

## Architecture at a glance

```mermaid
flowchart TD
    UI[Web UI] --> API[Web API]
    API --> SERVICE[EmployeeOnboardingService]

    SERVICE -->|Prepare| PREP_PORT[IHROrchestrationPort - Prepare]
    PREP_PORT --> PREP[PrepareEmployeeOnboardingOrchestrator]

    SERVICE --> DOMAIN[Rich Domain Value Object]
    DOMAIN --> POLICY[OnboardEmployeePolicy]
    POLICY --> RESULT[PolicyResult]

    RESULT --> OBS[Observer Pipeline]
    OBS --> TELEMETRY[Logs / Traces / Metrics]

    RESULT -->|Accepted| EXEC_PORT[IHROrchestrationPort - Execute]
    RESULT -->|Rejected| API

    EXEC_PORT --> EXEC[OnboardEmployeeOrchestrator]

    PREP --> AUTH[(Auth DbContext)]
    PREP --> HR[(HR DbContext)]
    PREP --> FIN[(Finance DbContext)]
    PREP --> IT[(IT DbContext)]
    PREP --> OPS[(Operations DbContext)]

    EXEC --> HR
    EXEC --> FIN
    EXEC --> IT
    EXEC --> OPS

    AUTH --> DB[(Single SQL Server Database)]
    HR --> DB
    FIN --> DB
    IT --> DB
    OPS --> DB
```

The important boundary is:

```text
Application
    ↓
Port
    ↓
Orchestration
    ↓
Persistence
```

The application layer does not need to know about `DbContext`, shared SQL connections, transaction ownership, save order, rollback mechanics, or how many persistence boundaries participate in the use case.

The orchestration layer is deliberately permitted to coordinate infrastructure directly.

---

## Physical module separation

Each application module is physically separated into the assemblies required to fulfill its responsibilities.

| Module | Domain | Features | Orchestration | Persistence |
|---|---|---|---|---|
| Auth | | Yes | Yes | Yes |
| HR | Yes | Yes | Yes | Yes |
| Finance | | | | Yes |
| IT | | | | Yes |
| Operations | | | | Yes |

Finance, IT, and Operations currently participate in an HR-owned business use case.

They do not independently own domain policies or application use cases requiring additional architectural layers in the current demonstration.

Additional layers should be introduced when meaningful responsibilities justify them.

> **Architectural consistency does not require structural symmetry.**

---

## Use-case-oriented organization

The demonstration organizes use-case-specific concerns consistently across the domain, application feature, and orchestration layers.

For example:

```text
Demo.Application.Domain.HR
└── UseCases
    └── EmployeeOnboarding
        ├── Events
        ├── Policies
        │   └── Contexts
        └── ValueObjects

Demo.Application.Features.HR
└── UseCases
    └── EmployeeOnboarding
        ├── Contracts
        ├── Dtos
        ├── Ports
        └── Services

Demo.Orchestration.HR
└── UseCases
    └── EmployeeOnboarding
        ├── Observers
        │   └── Telemetry
        └── Orchestrators
```

This combines vertical slice organization with layered architectural responsibilities.

Objects specific to a use case remain together within that use case.

Genuinely reusable domain concepts can reside outside individual use-case folders when reuse justifies their extraction.

The goal is to make the implementation of a business operation discoverable without sacrificing architectural separation.

---

## Domain SharedKernel

The domain SharedKernel contains reusable domain abstractions shared by application domain modules.

```text
Demo.Application.Domain.SharedKernel
```

The Domain SharedKernel represents shared domain concerns and remains independent of persistence and orchestration implementations.

Business policies and use-case-specific value objects remain within their owning domain assemblies.

---

## Persistence SharedKernel

The demonstration introduces a dedicated **Persistence SharedKernel** to support relational composition across physically separated persistence assemblies targeting a single SQL Server database.

```mermaid
flowchart TD
    AUTH[Demo.Persistence.Auth] --> SHARED[Demo.Persistence.Shared]
    HR[Demo.Persistence.HR] --> SHARED
    FIN[Demo.Persistence.Finance] --> SHARED
    IT[Demo.Persistence.IT] --> SHARED
    OPS[Demo.Persistence.Operations] --> SHARED
```

The Persistence SharedKernel contains persistence models and contracts that are genuinely required across module boundaries.

Shared database models currently include:

```text
Demo.Persistence.Shared
└── DbModels
    ├── AuthUser.cs
    └── Employee.cs
```

Module-specific persistence models remain within their respective persistence assemblies.

For example:

- PayrollRecord belongs to Finance.
- AccessRequest belongs to IT.
- OnboardingTask belongs to Operations.
- Employer, Department, and EmployeeDepartment belong to HR.

The governing principles are:

- Module-specific persistence assemblies do not reference one another.
- Shared persistence models reside within the Persistence SharedKernel.
- The Persistence SharedKernel does not reference module-specific persistence assemblies.
- Relational database constraints remain intact.
- Module-specific relationships can be defined through their owning EF Core models and contexts.

The Persistence SharedKernel is distinct from the Domain SharedKernel.

It represents shared relational persistence concerns rather than shared domain behavior or business rules.

All five DbContexts can be composed into a complete relational database using the DataArc SQL Server DDL Builder.

---

## The application service stays thin

The service coordinates the use case without owning persistence mechanics or business rules.

Conceptually, the flow is:

```csharp
var preparedEmployee =
    await _hrOrchestration.PrepareEmployeeOnboardingAsync(...);

var policyContext =
    new OnboardEmployeePolicyContext(
        new OnBoardEmployeeValueObject(...));

var policyResult =
    _employeeOnboardingPolicy.Apply(policyContext);

await _observableEventHandler.DispatchAsync(
    policyResult.DomainEvents);

if (!policyResult.IsSuccess)
{
    return new OnboardEmployeeResponseDto
    {
        FailureReason = policyResult.Message
    };
}

var output =
    await _hrOrchestration.OnboardEmployeeAsync(
        new OnboardEmployeeInput(...));

return new OnboardEmployeeResponseDto
{
    EmployeeId = output.EmployeeId,
    EmployeeDepartmentId = output.EmployeeDepartmentId,
    PayrollRecordId = output.PayrollRecordId,
    AccessRequestId = output.AccessRequestId,
    OnboardingTaskId = output.OnboardingTaskId
};
```

There are three deliberately different failure outcomes:

```text
Validation failure
    → the request itself is invalid

Policy rejection
    → the request is valid, but a business rule rejects the operation

System / persistence failure
    → an exception propagates from execution
```

Those concepts are not collapsed into one generic failed path.

---

## Rich domain policy

The orchestration layer gathers facts. It does not decide whether onboarding is allowed.

Prepared persistence state is translated into a rich domain value object, and the policy makes the business decision.

Examples of policy decisions in the demo include:

- The Identity user must exist.
- The employee must not already be onboarded.
- An employee must not already exist for the selected Identity user.
- Onboarding records must not already exist for the same workflow.

The value object gives persisted facts domain meaning, while the policy decides whether those facts permit the use case.

This keeps business rules out of:

- Controllers and endpoints.
- Persistence code.
- EF Core entities.
- Orchestrators.
- Application plumbing.

---

## Observation is part of the design

A policy decision is useful to more than the caller.

The demo dispatches the domain events produced by the policy:

```csharp
await _observableEventHandler.DispatchAsync(
    policyResult.DomainEvents);
```

Observers can then record the same business decision through:

- Structured logs.
- Traces.
- Metrics.
- Diagnostics.
- Future auditing or integrations.

The UI receives the policy message, while Aspire/OpenTelemetry can expose the corresponding accepted or rejected decision operationally.

A business rejection is therefore visible both to the user and to the system operator without duplicating the rule.

A policy acceptance event represents the acceptance of the business decision. It is not, by itself, confirmation that the subsequent persistence transaction has committed.

---

## Ports keep orchestration replaceable

The application depends on an orchestration port rather than directly on orchestration implementation details.

For HR onboarding, that boundary is represented by:

```text
IHROrchestrationPort
```

The application asks for a use case to be prepared or executed.

It does not need to know:

- Which DbContext is used.
- How many contexts participate.
- How connections are shared.
- How the transaction is created.
- Which entity is saved first.
- How rollback is performed.

That makes orchestration an explicit application capability rather than persistence logic leaking into application services.

---

## Persistence orchestration

The execution orchestrator receives an already-approved instruction.

It does **not** decide:

- Whether onboarding is allowed.
- Whether the employee should exist.
- Whether the user qualifies.
- What business rule should reject the operation.

It coordinates persistence.

The onboarding transaction creates five records:

| Module | Record |
|---|---|
| HR | Employee |
| HR | EmployeeDepartment |
| Finance | PayrollRecord |
| IT | AccessRequest |
| Operations | OnboardingTask |

The Auth module participates in preparation by resolving the existing Identity user.

The different EF Core contexts represent application boundaries while targeting the same physical relational database.

The execution orchestrator coordinates the participating write contexts using a shared SQL connection, one local transaction, and one final commit.

This means the creation of the employee, department assignment, payroll record, access request, and onboarding task forms one atomic persistence operation.

---

## Workflow values are supplied to execution

The orchestrator is not responsible for inventing business state such as:

```text
Employee onboarding status
Access level
Access-request status
Onboarding-task name
Onboarding-task status
Payroll activation
Effective date
Due date
```

Those values are supplied through the orchestration input.

The execution orchestrator persists the approved instruction rather than making new business decisions while saving it.

This makes future policy changes possible without redesigning the persistence workflow.

---

## Complete onboarding response

A successful employee onboarding operation returns the generated identifiers of all five persisted records.

```csharp
public sealed class OnboardEmployeeResponseDto
{
    public int EmployeeId { get; set; }
    public int EmployeeDepartmentId { get; set; }
    public int PayrollRecordId { get; set; }
    public int AccessRequestId { get; set; }
    public int OnboardingTaskId { get; set; }

    public string? FailureReason { get; set; }
}
```

These identifiers are populated from the execution orchestrator after the coordinated persistence transaction has successfully committed.

The Web UI exposes the complete persisted outcome.

For example:

```text
Identity user employee50@solidarcsoftware.com was successfully
onboarded in 323 milliseconds.

Created records:
- HR Employee 8
- HR Department Assignment 8
- Finance Payroll Record 8
- IT Access Request 8
- Operations Onboarding Task 8
```

The execution time shown is an observed demonstration result, not a formal performance benchmark.

---

## This is an in-process workflow, not a durable workflow engine

The onboarding flow is intentionally simple:

```text
Prepare
    ↓
Policy
    ↓
Execute
    ↓
Commit
```

It does not currently provide:

- Persisted workflow instances.
- Checkpoint/resume.
- Retry scheduling.
- Long-running workflow state.
- Compensation orchestration.
- Process recovery after host termination.

The transaction either commits or rolls back.

Downstream records such as an access request or onboarding task may then continue through their own lifecycles independently.

For example:

```text
Employee onboarding: Completed
Access request: Requested
Onboarding task: Created
Payroll record: Active
```

Completed means the onboarding use case itself committed successfully.

It does not imply that every downstream activity created by onboarding has already completed.

---

# Running the demo

## Prerequisites

You will need:

- .NET 10 SDK.
- SQL Server.
- A connection string configured for the demo database.
- NuGet access to the DataArc packages referenced by the solution.

The Web UI/API demo and the DDL Builder integration-test path intentionally have different setup requirements.

Docker and Azure Service Bus are not required for the current modular monolith demonstration.

---

## 1. Create the demo database

Before starting the application, run:

```text
setup/SetupDemoDatabase.sql
```

against your SQL Server instance.

The supplied SQL script creates the physical database:

```text
DataArcOrchestrationDemo
```

It also creates:

- ASP.NET Core Identity tables.
- HR schema and tables.
- Finance schema and tables.
- IT schema and tables.
- Operations schema and tables.
- Relational constraints.

The supplied SQL script is the supported setup path for running the Web API and Web UI demo.

The application intentionally fails fast when the demo database is unavailable rather than silently creating application infrastructure at runtime.

Reference data required by the demonstration is seeded during Web API startup.

**No commercial DataArc licence is required to run the demonstration using this setup path.**

---

## 2. Configure the connection string

The persistence modules use the shared connection name:

```text
DataArcDemoDb
```

In the Web API configuration:

```text
src/Presentation/Demo.WebApi/appsettings.json
```

configure the connection string for your SQL Server instance.

For example:

```json
{
  "ConnectionStrings": {
    "DataArcDemoDb": "Server=.;Database=DataArcOrchestrationDemo;Integrated Security=SSPI;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

All five DbContext boundaries target the same physical demo database.

The integration tests use a separate database configuration.

| Database | Purpose |
|---|---|
| DataArcOrchestrationDemo | Running Web API and Web UI demonstration |
| DataArcOrchestrationDemo_Integration | Automated integration testing |

Only the first database is required when running the demonstration.

The integration-test database is created automatically when running the licensed DDL Builder integration tests.

---

## 3. Start the Aspire application

Run the solution through the Aspire AppHost:

```text
Demo.Host.Aspire.AppHost
```

The AppHost starts the Web API and Web UI and configures service discovery between them.

The Aspire dashboard provides operational visibility into the running applications.

The observer pipeline exposes policy decisions through application telemetry.

You can watch accepted and rejected onboarding decisions alongside the running services.

---

## 4. Import Identity users

Employee onboarding begins with an existing Identity user.

Use the **Import Users** feature in the demo UI to create demonstration Identity users before onboarding them.

The user import feature demonstrates the DataArc.EntityFrameworkCore bulk execution pipeline.

The onboarding API accepts the Identity username rather than exposing the Identity database key as a public input contract.

The preparation orchestrator resolves that username to the persisted Identity user before policy evaluation.

---

## 5. Run employee onboarding

Open the employee onboarding page and submit an existing Identity username.

The demo will:

1. Resolve the Identity user.
2. Gather onboarding state across the participating persistence boundaries.
3. Build the domain policy context.
4. Evaluate the onboarding policy.
5. Dispatch accepted or rejected domain events to observers.
6. If accepted, execute the transactional persistence workflow.
7. Create the employee and department assignment.
8. Create the Finance payroll record.
9. Create the IT access request.
10. Create the Operations onboarding task.
11. Commit once.
12. Return the identifiers of all five persisted records.

A policy rejection is surfaced to the UI as meaningful business information rather than as a generic validation message.

Try submitting the same username again after successfully onboarding an employee.

The domain policy will reject the request because the employee has already been onboarded.

You can also submit a username that does not exist to demonstrate rejection of an unresolved Identity user.

---

# Integration test and SQL Server tooling

The integration test exercises the complete employee onboarding use case against a real SQL Server database.

The integration-test setup demonstrates the commercial SQL Server tooling in:

```text
DataArc.EntityFrameworkCore.SqlServer
```

The test registers all application modules and composes the physical database from their independent EF Core contexts.

Conceptually:

```csharp
var databaseBuilder =
    _databaseFactory.CreateDatabaseBuilder();

var demoDatabase =
    databaseBuilder
        .IncludeDbContext<AuthDbContext>()
        .IncludeDbContext<HrDbContext>()
        .IncludeDbContext<ItDbContext>()
        .IncludeDbContext<OperationsDbContext>()
        .IncludeDbContext<FinanceDbContext>()
        .Build(
            generateScripts: true,
            applyChanges: true);

demoDatabase.ExecuteDrop();
demoDatabase.ExecuteCreate();
```

This demonstrates:

- Multi-DbContext relational composition.
- Composition of models from separate persistence assemblies.
- Shared persistence model integration.
- Database creation through DataArc.
- Preservation of relational constraints.
- Generated SQL scripts.
- The complete employee onboarding workflow against SQL Server.

The DDL Builder composes the individual models into one relational database without requiring a single application-wide DbContext.

---

## Integration-test database configuration

The integration-test configuration is located in:

```text
tests/Demo.Integration.Tests/appsettings.json
```

For example:

```json
{
  "ConnectionStrings": {
    "DataArcDemoDb": "Server=.;Database=DataArcOrchestrationDemo_Integration;Integrated Security=SSPI;TrustServerCertificate=True;MultipleActiveResultSets=True"
  },
  "DataArc": {
    "LicenseKey": ""
  }
}
```

> **Important:** The integration test is destructive by design. The configured integration-test database is dropped and recreated before each test.

Always use a dedicated disposable integration-test database.

Never point the integration tests at the database used by the running demonstration or any database containing data that must be retained.

---

## Integration-test licensing

The Web UI demo can be started using the supplied SQL setup script.

The integration-test DDL Builder path is different: it demonstrates commercial SQL Server functionality and therefore requires a valid DataArc licence or configured server key.

That separation is intentional:

```text
Web demo
    → supplied SQL script
    → DataArcOrchestrationDemo
    → no commercial licence required

Integration test
    → DataArc SQL Server DDL Builder
    → DataArcOrchestrationDemo_Integration
    → commercial licence required
```

If you do not have a commercial licence for DataArc.EntityFrameworkCore.SqlServer, the integration test may fail during licence activation.

This does not prevent you from running the demonstration using the supplied SQL script.

For licensing information, visit:

[DataArc free and commercial licensing](https://dataarc.dev/Content/Pricing/Pricing)

---

## Generated SQL scripts

The integration-test project keeps generated DDL scripts visible within its project structure.

The generated scripts demonstrate how the DataArc DDL Builder composes the separate EF Core models into one relational database schema.

This keeps database generation visible as part of the demonstration rather than hiding it entirely within build output.

---

## Integration-test verification

The employee onboarding integration test verifies the successful orchestration response and the committed persistence outcome across the participating modules.

The test queries the database using independently created EF Core contexts.

It validates:

- Identity user resolution.
- Successful employee onboarding.
- Employee creation.
- Employer association.
- Department assignment.
- Employee salary and onboarding status.
- Active payroll record creation.
- Payroll salary and currency.
- IT access request creation.
- Operations onboarding task creation.
- Consistency of the persisted employee relationships.

The test uses `SingleAsync()` when resolving the expected records to verify that exactly one matching record exists for the relevant relationship.

This goes beyond verifying that the application service returned a successful response.

It verifies that the successful business operation produced its expected persisted outcome.

The successful workflow test does not, by itself, constitute a dedicated failure-injection test of transaction rollback.

---

# Project responsibilities

The solution is physically organized into domain, application feature, application module, orchestration, infrastructure, presentation, host, and integration-test projects.

## Domain

```text
Demo.Application.Domain.SharedKernel
Demo.Application.Domain.HR
```

Contains:

- Shared domain abstractions.
- Business policies.
- Rich domain value objects.
- Policy contexts.
- Domain events.

The domain remains independent of infrastructure and persistence implementations.

---

## Application features

```text
Demo.Application.Features.Auth
Demo.Application.Features.HR
```

Contains:

- Application services.
- Request and response DTOs.
- Orchestration input and output contracts.
- Orchestration ports.
- Feature registration.

Application feature services coordinate use cases but do not perform EF Core persistence.

---

## Application modules

```text
Demo.Application.Modules.Auth
Demo.Application.Modules.HR
Demo.Application.Modules.Finance
Demo.Application.Modules.IT
Demo.Application.Modules.Operations
```

Contains module-level dependency injection registration and composition.

Each application module registers the architectural components required for its responsibilities.

Not every module requires a dedicated domain, feature, or orchestration assembly.

---

## Orchestration

```text
Demo.Orchestration.Auth
Demo.Orchestration.HR
```

Contains:

- Orchestrator implementations.
- Orchestration adapters.
- Explicit persistence coordination.
- Use-case-specific observers.
- Telemetry.
- Orchestration registration.

This is where infrastructure coordination and persistence workflow mechanics live.

It is deliberately separate from the application feature and domain layers.

HR orchestration can reference the persistence implementations required to execute the HR-owned employee onboarding use case.

This cross-module coordination is intentional within the current modular monolith.

---

## Persistence

```text
Demo.Persistence.Auth
Demo.Persistence.HR
Demo.Persistence.Finance
Demo.Persistence.IT
Demo.Persistence.Operations
Demo.Persistence.Shared
```

Contains:

- EF Core DbContext implementations.
- Module-specific persistence models.
- Shared persistence models and contracts.
- Persistence-module registration.
- Module-specific persistence support.

Each persistence module registers its own context factory while participating in the host-managed logging pipeline.

The module-specific persistence assemblies do not directly reference one another.

---

## Web API

```text
Demo.WebApi
```

Maps application outcomes to HTTP semantics.

For example:

```text
Successful onboarding
    → 200 OK

Business-policy rejection
    → 422 Unprocessable Entity

Technical/system failure
    → exception / server error
```

The feature service itself does not depend on HTTP concepts.

---

## Web application

```text
Demo.Host.Aspire.Web
```

Provides a simple UI for exercising the demonstration.

Its purpose is to make the architecture visible:

- Import Identity users.
- Trigger employee onboarding.
- See successful persisted outcomes across all participating modules.
- See meaningful policy rejections.
- Compare UI behavior with Aspire logs, traces, and metrics.

---

## Aspire host

```text
Demo.Host.Aspire.AppHost
Demo.Host.Aspire.ServiceDefaults
```

Provides:

- Local application orchestration.
- Service discovery.
- Shared service configuration.
- Logging.
- Health checks.
- Metrics and tracing.

The current AppHost coordinates the Web API and Web UI.

The business modules execute within one Web API host.

---

## Integration tests

```text
Demo.Integration.Tests
```

Provides:

- Composition of the complete demonstration.
- Licensed DDL Builder database generation.
- Database reset and reference-data seeding.
- End-to-end employee onboarding integration testing.
- Verification of committed records across the persistence modules.

The integration-test project intentionally references the application modules required to compose and validate the complete demonstration.

---

# Why not repositories everywhere?

Repositories remain valid when they provide a meaningful domain abstraction.

This demonstration intentionally shows that they are **not required merely to create a persistence boundary**.

Without an explicit orchestration layer, a multi-context use case can easily produce:

```text
Application Service
    → Repository A
    → Repository B
    → Repository C
    → Command A
    → Command Handler A
    → Query B
    → Query Handler B
    → Event C
    → Event Handler C
    → Transaction coordination somewhere else
```

The use case becomes fragmented across plumbing classes.

DataArc instead permits the persistence workflow to remain explicit:

```text
Application
    → Domain policy
    → Port
    → Orchestrator
        → Query what the use case needs
        → Command what the use case needs
        → Coordinate persistence boundaries
        → Commit once
```

The orchestration layer is deliberately allowed to know about infrastructure.

Additional repositories are not required solely to hide EF Core from a layer whose responsibility is to coordinate persistence.

The important principle is not "never use repositories."

It is:

> **Do not create repositories, handlers, commands, or queries solely to satisfy architectural ceremony when an explicit use-case orchestrator expresses the operation more clearly.**

---

# Why not CQRS everywhere?

CQRS is valuable when separate read and write models solve an actual problem.

It becomes expensive when every small application interaction is mechanically decomposed into:

```text
Command
Command Handler
Query
Query Handler
Event
Event Handler
```

and then multiplied again for every persistence or column permutation.

The orchestration framework does not prohibit CQRS.

It simply does not require a use case to pretend that its reads and writes are unrelated when they belong to one coherent operation.

An orchestrator may query the state it needs and execute the commands required by the same approved use case.

---

# Reducing handler and event sprawl

Domain events remain useful in this demonstration.

The distinction is that events are used deliberately.

The employee onboarding policy emits an accepted or rejected domain event because that decision is valuable to observers.

The observer pipeline can then provide telemetry without turning every persistence step into another application handler.

This keeps events focused on meaningful domain or operational signals instead of using them as mandatory plumbing between every line of a use case.

---

# Failure semantics

The demonstration deliberately separates business failure from system failure.

## Business rejection

A valid request may still violate a business rule.

The domain policy returns a rejection and a meaningful reason.

That reason is visible to the caller, and the corresponding domain event is visible to observers.

## System failure

A SQL error, connection failure, unexpected persistence problem, or other technical failure is not converted into a fake business result.

The execution orchestrator attempts to roll back the transaction and allows the exception to propagate.

This prevents technical failures from masquerading as domain decisions.

---

# Logging and telemetry

EF Core uses the host-managed `Microsoft.Extensions.Logging` pipeline.

Persistence modules do not create private static LoggerFactory instances.

Typed application and orchestration loggers, EF Core diagnostics, and observer telemetry therefore participate in the same host logging infrastructure.

These can be surfaced through Aspire/OpenTelemetry.

The integration-test host also explicitly registers logging so that orchestrators and observers can resolve their typed loggers outside the Web API host.

---

# Testing philosophy

The integration test is intentionally focused on the business use case rather than demonstrating a large testing-framework abstraction.

Its purpose is to validate the complete execution path:

```text
Application service
    → Preparation orchestration
    → Domain policy
    → Port
    → Execution orchestration
    → Multiple EF Core contexts
    → SQL Server
    → Committed persistence verification
```

The demo avoids turning the test project into a testing-framework showcase.

The product, business workflow, and architectural flow remain the focus.

---

# DataArc components demonstrated

## DataArc.Orchestrator

Explicit input/output application orchestration without handler-per-message ceremony.

## DataArc.Observer

In-process domain-event dispatch with a natural hook for logs, traces, metrics, auditing, and other reactions.

## DataArc.EntityFrameworkCore

EF Core-oriented persistence capabilities, including bulk execution demonstrated through the Identity user import feature.

## DataArc.EntityFrameworkCore.SqlServer

Commercial SQL Server functionality, including the database-definition and DDL Builder path demonstrated by the integration test.

The DDL Builder can compose multiple EF Core context models into a single relational database schema.

See [free and commercial licensing](https://dataarc.dev/Content/Pricing/Pricing) for the current offering and terms.

---

# Design principles demonstrated by the repository

The demo intentionally follows these rules:

1. **Business rules belong in the domain.**
2. Persistence facts may inform policy, but persistence does not make policy decisions.
3. Application services coordinate; they do not become persistence layers.
4. Ports isolate the application from orchestration implementation.
5. Execution orchestrators coordinate infrastructure and do not invent business rules.
6. Business rejection and technical failure are different concepts.
7. Observers react to domain decisions without coupling telemetry to policy.
8. Multiple DbContext boundaries do not require repository proliferation.
9. Queries and commands may coexist in one orchestrator when they are part of one coherent use case.
10. Architecture should reduce plumbing, not manufacture it.
11. Physical module separation does not require structural symmetry.
12. Shared persistence concerns should be limited to genuinely shared models and contracts.
13. Domain SharedKernel and Persistence SharedKernel concerns remain distinct.
14. Use-case organization should reflect business purpose rather than technical classification alone.
15. Architectural evolution should preserve validated behavior between milestones.

---

# Current demo scope

The repository is deliberately focused.

Version 2.1.0 demonstrates an assembly-separated modular monolith with a single relational database and explicit cross-module orchestration.

It demonstrates one clear cross-module use case rather than attempting to become:

- A generic workflow engine.
- A repository framework.
- A CQRS framework.
- A mediator replacement for every message in the application.
- A complete HR system.
- A distributed transaction coordinator for independently hosted microservices.

The point is to show how explicit orchestration, domain policy, observation, and persistence boundaries can work together while keeping the application understandable.

---

# Architectural evolution

The modular monolith establishes the baseline for a future microservices demonstration.

The planned evolution introduces:

- Independently hosted modules.
- Message-driven orchestration.
- Azure Service Bus integration.
- Aspire-managed infrastructure.
- Independent service persistence ownership.
- Distributed workflow consistency.

The existing domain policy and use-case ownership remain central to that evolution.

The execution mechanism changes without requiring the underlying business purpose of the employee onboarding use case to change.

These distributed capabilities are not part of the current 2.1.0 modular monolith release.

---

## Final thought

The orchestration layer is not there to move business logic out of the domain.

It is there to give **cross-boundary execution mechanics a proper home**.

That leaves each layer with a clearer job:

```text
Domain
    → decides

Application
    → coordinates

Observation
    → reacts and records

Orchestration
    → executes the approved persistence workflow

Persistence
    → stores state

Presentation
    → communicates outcomes
```

That is the architecture this demonstration is intended to make visible.