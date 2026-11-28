# Evidencias de prueba

## Pruebas verificadas

| Caso | Evidencia | Resultado |
|---|---|---|
| Migraciones | AuthDB, UsuariosDB y NotificacionesDB creadas | Correcto |
| Registro local | `POST /api/auth/registro` | HTTP 201 |
| Login local | `POST /api/auth/login` | HTTP 200 y JWT |
| Perfil protegido | `GET /api/perfiles/mio` con JWT | HTTP 200 |
| Perfil sin JWT | `GET /api/perfiles/mio` sin token | HTTP 401 |
| Google OpenID Connect | `GET /api/auth/google` | JWT local con rol Cliente |
| Recuperación SMTP | `POST /api/auth/recuperar` | HTTP 202 y correo recibido |
| Restablecimiento | Enlace de correo y nueva contraseña | Login posterior HTTP 200 |
| Notificaciones sin clave | `POST /api/interno/correos` sin `X-Internal-Key` | HTTP 401 |
| Registro inválido | Datos no válidos | HTTP 400 |
| JWT alterado | Perfil con token modificado | HTTP 401 |
| Cliente en administración | `GET /api/admin/usuarios` como Cliente | HTTP 403 |
| Bloqueo | 5 contraseñas incorrectas y luego clave correcta | HTTP 401; bloqueo confirmado en AuthDB |
| Usuarios.Api caída | Registro mientras Usuarios.Api estaba detenida | HTTP 503; cuenta no activada |
| Notificaciones.Api caída | Recuperación mientras Notificaciones.Api estaba detenida | HTTP 202 genérico sin filtrar token |
| Timeout | Usuarios.Api configurada temporalmente a dirección no respondiente | HTTP 503 tras 12 segundos |

## Capturas para la entrega

La colección Postman contiene las solicitudes equivalentes. Ejecutarlas en Postman y tomar capturas de pantalla de cada resultado como evidencia visual para la entrega.
