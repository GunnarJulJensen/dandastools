├── 1. DandasTools.Core             (Class Library)
│   ├── Models/
│   │   └── Customer.cs
│   ├── Interfaces/
│   │   └── ICustomerRepository.cs
│   └── Services/
│       └── DatabaseState.cs
│
├── 2. DandasTools.Infrastructure   (Class Library - Refererer til MyProject.Core)
│   └── Repositories/
│       └── AccessCustomerRepository.cs
│
└── 3. DandasTools.UI               (MAUI Blazor App - Refererer til Core & Infrastructure)
    ├── MauiProgram.cs
    └── Pages/
        └── Customers.razor
Ansvarsfordeling i 3-lags arkitekturen

 * `1. DandasTools.Core (Hjertet i din applikation)`
Dette projekt indeholder modeller, interfaces og tilstandshandtering. 
Det har ingen afhængigheder til hverken UI (MAUI) eller databaserelaterede pakker.

 * `  2. DandasTools.Infrastructure (Databaselaget)`
Dette projekt har en reference til DandasTools.Core samt dine databasedrivere (f.eks. Sylvan.Data.Access). Her implementeres interfacet fra Core.

* `  3. DandasTools.UI (MAUI Blazor App) `
UI-projektet samler det hele. Det har referencer til både Core (for modeller og state) og Infrastructure
(for at registrere repositories i DI containeren ved opstart).
# dotnet run --project DandasTools\DandasTools.UI.csproj --framework net9.0-windows10.0.19041.0