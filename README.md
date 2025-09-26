# Registro Académico API

API REST en .NET 9 (adaptada al SDK instalado) para gestión de estudiantes, profesores, materias e inscripciones.

## Requisitos
- .NET 9 SDK
- MySQL 8+

## Configuración
Actualizar `appsettings.json` o variables de entorno:

```
ConnectionStrings__DefaultConnection=server=localhost;port=3306;database=academic;user=root;password=Password123!
AllowedOrigins__0=http://localhost:4200
```

## Migraciones (pendiente crear)
```
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```
(La semilla de 5 profesores y 10 materias se aplica en la primera migración)

## Ejecutar
```
dotnet run
```
Swagger: https://localhost:5001/swagger

## Pendiente / Siguientes pasos
- Crear carpeta Migrations con `dotnet ef`
- Añadir pruebas unitarias (xUnit)
- Mejorar perfiles AutoMapper y uso real (ahora mapeo manual en servicios)
- Agregar logging Serilog (configuración mínima)
- Optimizar consultas classmates (actual mezcla de múltiples queries)

## Docker (ejemplo)
Ver `Dockerfile`.
