# Sistema distribuido de autenticacion y seguridad

Solucion para AA01 con tres APIs independientes y tres bases de datos SQL Server:

- `Auth.Api`: registro local, login JWT, Google/OpenID Connect, recuperacion de contrasena y administracion.
- `Usuarios.Api`: perfiles propios protegidos por JWT.
- `Notificaciones.Api`: envio SMTP y registro de los resultados.

## Ejecucion local

1. Ejecutar las migraciones en cada proyecto:

```powershell
dotnet ef database update --project Auth.Api\Auth.Api.csproj
dotnet ef database update --project Usuarios.Api\Usuarios.Api.csproj
dotnet ef database update --project Notificaciones.Api\Notificaciones.Api.csproj
```

2. Configurar secretos locales. Nunca agregarlos a `appsettings.json` ni al repositorio.

```powershell
dotnet user-secrets set "Jwt:Key" "<clave-aleatoria-larga>" --project Auth.Api\Auth.Api.csproj
dotnet user-secrets set "Jwt:Key" "<misma-clave>" --project Usuarios.Api\Usuarios.Api.csproj
dotnet user-secrets set "Authentication:Google:ClientId" "<client-id>" --project Auth.Api\Auth.Api.csproj
dotnet user-secrets set "Authentication:Google:ClientSecret" "<client-secret>" --project Auth.Api\Auth.Api.csproj
```

3. Iniciar cada API. Las direcciones HTTP locales son `5001`, `5102` y `5103`; para Google se usa `https://localhost:7072/signin-google`.

## Flujos de prueba

| Flujo | API iniciadora | Resultado |
|---|---|---|
| Registro local | Auth.Api | Crea identidad Cliente y perfil en Usuarios.Api. |
| Login | Auth.Api | Devuelve JWT firmado con roles. |
| Perfil propio | Usuarios.Api | Requiere JWT valido; acepta solo el usuario autenticado. |
| Google | Auth.Api | Valida identidad de Google y emite JWT propio. |
| Recuperacion | Auth.Api -> Notificaciones.Api | Solicita correo sin revelar si una cuenta existe. |
| Administracion | Auth.Api | Solo `Administrador`; administra roles y estado de cuentas. |

## Seguridad

- Las APIs no comparten DbContext ni tablas entre ellas.
- La comunicacion interna usa `IHttpClientFactory`, timeout y clave de servicio en `X-Internal-Key`.
- Passwords se manejan mediante ASP.NET Core Identity; no se guardan en texto plano.
- Los endpoints administrativos y de perfiles validan JWT, roles y propiedad del recurso.
- La cuenta del ultimo administrador activo no puede perder ese rol ni ser deshabilitada.

La coleccion de Postman esta en `postman/AA01-Seguridad-Distribuida.postman_collection.json`.
