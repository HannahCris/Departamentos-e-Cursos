# Academico - Associações entre classes (C# + EF Core)

Instituicao 1 <- * Departamento 1 <- * Curso

## Como executar
1. `dotnet restore`
2. `dotnet ef migrations add Initial` (ou `Add-Migration Initial` no Package Manager Console)
3. `dotnet ef database update` (ou `Update-Database`)
4. `dotnet run`

Requer SQL Server LocalDB (string de conexão em `appsettings.json`).
