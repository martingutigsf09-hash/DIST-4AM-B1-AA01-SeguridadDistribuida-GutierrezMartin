# Diagrama de arquitectura

```mermaid
flowchart LR
    U[Usuario / Navegador] -->|Registro, login, Google, recuperación| A[Auth.Api : 7072]
    A -->|Identity, roles, JWT| DB1[(AuthDB)]
    A -->|HTTP JSON + X-Internal-Key| P[Usuarios.Api : 7102]
    P -->|Perfiles| DB2[(UsuariosDB)]
    A -->|HTTP JSON + X-Internal-Key| N[Notificaciones.Api : 7103]
    N -->|Historial de envío| DB3[(NotificacionesDB)]
    N -->|SMTP STARTTLS| G[Gmail SMTP]
    U -->|OpenID Connect| GO[Google Identity]
    GO -->|Identidad validada| A
```

Cada API posee su propio `DbContext` y base de datos. Los secretos se guardan exclusivamente en User Secrets.
