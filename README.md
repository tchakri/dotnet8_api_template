
# Template README

This README describes the template itself and how to install/use it. When you instantiate the template a project-local README will also be created inside the generated project.

Install locally:

```powershell
dotnet new install C:\path\to\c\dotnet_templates\dotnet8_api_template
```

Create a project (single-word):

```powershell
dotnet new dotnet8api -n MyApp
```

Create a project (dotted name):

```powershell
dotnet new dotnet8api -n Contoso.Platform.MyApp
```

The instantiated project contains a project-local `README.md` with quick build and run steps. The template also includes a `.gitignore` tuned for .NET / Visual Studio.

## Swagger (template flag: --enable-swagger)

This template includes optional Swagger (Swashbuckle) support controlled by the `--enable-swagger` template parameter.

Behavior summary:

- Template parameter name: `enableSwagger` (use `--enable-swagger` on the CLI).
- Default value: `false` (the template ships with Swagger disabled by default; change the default in the template or pass `--enable-swagger true` to enable at creation time).
- Runtime activation: even when enabled at template instantiation, Swagger is only activated at runtime if the application is running in the Development environment (i.e. `ASPNETCORE_ENVIRONMENT=Development`). This keeps Swagger disabled in Production by default.
- Auto-open: when Swagger is enabled and the app is running in Development, the generated app attempts a best-effort open of the Swagger UI in the default browser on application start.

Usage examples

Create a project with Swagger enabled (instantiation-time):
```powershell
dotnet new dotnet8api -n Contoso.Platform.MyApp --apiType Controllers --enableSwagger
```

Create a project with Swagger disabled (instantiation-time):
```powershell
dotnet new dotnet8api -n Contoso.Platform.MyApp --apiType Controllers --enableSwagger:false
```

Run the generated app with Development environment (Swagger UI will be available at /swagger if enabled):
```powershell
# Windows cmd.exe
set ASPNETCORE_ENVIRONMENT=Development
dotnet run

# PowerShell
$Env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run
```

Notes

- The template injects Swagger configuration and metadata (title/version/contact) into the generated Program files when `--enable-swagger` is true. You can edit the generated `Program.*.cs` files to customize title, version, contact, or to change how/when Swagger appears.
- If you want Swagger always enabled (not restricted to Development) you can remove or adjust the `IsDevelopment()` runtime guard in the generated program files after creating the project.
- If you'd like these values (title, contact email, etc.) exposed as template parameters so they can be set at instantiation time, I can add them as symbols in `.template.config/template.json`.

### Developer HTTPS certificate

HTTPS for the generated project uses the local development certificate. If you don't have or trust the dev certificate on your machine you may see browser warnings or HTTPS failures. To create and trust the certificate run:

```powershell
dotnet dev-certs https --trust
```

On Windows this will prompt to trust the certificate. After trusting the cert, running the generated app (in Development) will serve HTTPS at https://localhost:5001 by default.

