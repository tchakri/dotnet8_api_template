# Project README

This file is included in the instantiated project and provides quick build/run steps.

Build and run

```powershell
cd TodoApp
dotnet restore
dotnet build
dotnet run --project TodoApp.csproj
```

Open in Visual Studio:

```powershell
start .\\TodoApp.sln
```

Notes:
- The project short name and namespace are computed from the template name you provided. If you passed a dotted name like `Contoso.Platform.MyApp` the namespace in code will be the sanitized full name and filenames will use the short name `MyApp`.
- In source files the placeholder `TodoAppNamespace` will be replaced with the full sanitized namespace for the generated project (for example `Contoso.Platform.MyApp`).
 - In source files the placeholder `TodoAppNamespace` will be replaced with the full sanitized namespace for the generated project (for example `Contoso.Platform.MyApp`).

Namespace used in code (in this README the token below will be replaced during instantiation):

```
TodoAppNamespace
```
