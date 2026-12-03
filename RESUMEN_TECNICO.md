# Ecosistema Académico: resumen técnico para traspaso

> **Repositorio:** `Alberto-2134/Proyecto-2`. 
> Instalación, credenciales y lista de funciones: ver `README.md`.

---

## 1. Qué es

Aplicación web para gestionar tutorías académicas. Los diagnósticos detectan a los estudiantes en riesgo, un algoritmo de afinidad **les asigna tutor automáticamente**, el tutor acepta o rechaza la tutoría y registra el progreso, y el estudiante consulta su avance y sus recursos.

```
Asignaturas ──< TutorAsignatura >── Tutores   (solo asignaturas del área del tutor)
     │                                 │
Diagnóstico (Bajo/Medio/Alto) ──► asignación automática (EmparejamientoService)
     │                                 │
Estudiante ──── Emparejamiento ────────┘   Pendiente → (tutor acepta) Activo → (progreso 100 %) Finalizado
                      │                    Pendiente → (tutor rechaza) Cancelado → reasignación automática
               Seguimientos (progreso, calificaciones) → actualizan el estado
Recursos → Asignatura + Repositorio + Tutor autor
```

## 2. Stack y arquitectura

| Capa | Tecnología |
|---|---|
| Framework | ASP.NET Core MVC, .NET 10 |
| ORM y BD | EF Core 10.0.15 + **SQL Server** (LocalDB por defecto; la cadena se configura en `appsettings.json`) |
| Autenticación | Cookies (2 h con renovación deslizante), claims `NameIdentifier`, `Name`, `Email` y `Role`; la sesión se revalida en cada petición |
| Contraseñas | BCrypt.Net-Next |
| Front | Razor, Bootstrap 5, jQuery Validation Unobtrusive, Chart.js 4.4.1 (en `wwwroot/lib`, sin CDN) |
| Cultura | `es-DO` fija (fechas `dd/MM/yyyy`, punto decimal) |

**Capas:**
- **Controladores.** Uno por módulo, con `AppDbContext` inyectado.
- **Servicios.** `Services/EmparejamientoService.cs` (algoritmo y asignación) y `Services/ControlIntentosLogin.cs` (límite de intentos de login, en `IMemoryCache`).
- **Reglas de validación.** DataAnnotations en las entidades y ViewModels, más el atributo propio `[EnCatalogo]` (`Models/Validaciones/`). Las listas y los límites están centralizados en `Models/Catalogos.cs`.

**Patrón CRUD:** `Index` (tabla con buscador), `Formulario` (partial cargado en un modal), `Guardar` (POST: devuelve JSON `{ok}` o el partial con errores) y `Eliminar` (POST). Todo el JavaScript común está en `wwwroot/js/site.js`, con atributos `data-form-url`, `data-eliminar-id`, `form[data-ajax]` y `data-filtro`. Los modales y botones comunes son parciales (`Views/Shared/_ModalesCrud`, `_BotonesFila`, `_Encabezado`, `_CamposPersona`, `_Alertas`).

## 3. Modelo de datos

TPT: `Usuario` → `Estudiante`, `Tutor` y `Administrador` (una tabla por tipo). Entidades: `Asignatura`, `TutorAsignatura`, `DiagnosticoAcademico`, `Emparejamiento`, `SeguimientoAcademico`, `Repositorio` y `RecursoAcademico`.

- Todas las FK con `DeleteBehavior.Restrict` (SQL Server no admite rutas de borrado en cascada múltiples). Los borrados con dependencias muestran un mensaje y sugieren desactivar el registro.
- Decimales con precisión (5,2). Los textos tienen longitud máxima (ya no `nvarchar(max)`).
- **Índices únicos:** `Usuarios.Correo`, `Estudiantes.Matricula`, `Asignaturas.Codigo` y `TutorAsignaturas(TutorId, AsignaturaId)`.
- **Migraciones:** `Inicial` y `ValidacionesYMejoras`. Se aplican solas al arrancar (`Database.Migrate()` en `Program.cs`). El script equivalente para SSMS está en `BaseDatos/EcosistemaAcademicoDB.sql` (idempotente, probado dos veces seguidas).

## 4. Decisiones tomadas

| Tema | Decisión |
|---|---|
| Límite de login | 5 fallos seguidos por **correo** → bloqueo de 15 min. Se cuenta por correo, exista o no la cuenta, para no revelar qué correos están registrados. Se guarda en memoria: un reinicio del servidor lo pone a cero. |
| Asignación automática | El sistema crea el emparejamiento con el mejor tutor en estado **Pendiente** y el tutor lo acepta desde su panel. Si lo rechaza, se reasigna al siguiente; los tutores que ya rechazaron quedan excluidos. |
| Emparejamiento masivo | Recorre los diagnósticos Medio y Alto sin tutor vigente (primero los Alto y los de menor promedio). Omite los que ya fueron atendidos por una tutoría finalizada posterior al diagnóstico. |
| Emparejamiento manual | Se mantiene para casos especiales. Valida que el tutor imparta la asignatura, que tenga cupo y que el estudiante no tenga ya un tutor vigente en esa asignatura. El puntaje lo calcula el sistema. |
| Especialidad del tutor | Debe ser un **área de estudio** (`Catalogos.Areas`). La misma lista clasifica las asignaturas y un tutor solo puede impartir las de su área. |
| Carrera | Lista cerrada (`Catalogos.Carreras`). Se valida también en el servidor. |
| Rangos | Semestre según la duración de la carrera (`Catalogos.SemestresPorCarrera`: 8, 10 o 12), promedio de 0 a 100, nombre y apellido de 2 a 50 caracteres, solo letras. Se cambian en `Reglas`. |
| `NecesitaIntervencion` | Solo lo calcula el sistema (hay un diagnóstico Alto). Ya no se edita a mano. |
| Mensajes | Todo en español: DataAnnotations, errores de conversión (`ModelBindingMessageProvider`) y jQuery Validation (`validacion-es.js`). Tildes sin codificar en el HTML (`WebEncoderOptions`). |
| Seguridad | Antiforgery global, logout por POST, sesión invalidada al desactivar un usuario, acceso del tutor limitado a sus datos (comprobado en el servidor), admin inicial en `appsettings.json`. |

## 5. Pruebas realizadas

Contra SQL Server 2022 real, con la base creada desde cero. Se cubrió:
- Bloqueo tras 5 intentos (incluso con la contraseña correcta) y aviso de los intentos restantes.
- Registro y formularios: correo sin @, nombre con números o de más de 50 caracteres, nivel 20, promedio 150, matrícula inválida o repetida.
- Carrera y especialidad inventadas enviadas directamente al servidor, saltándose el formulario.
- Intento de registrarse como administrador.
- Tutor fuera de su área.
- Asignación automática (Pedro, 88,8, para María en Química), no duplicación y emparejamiento masivo (José → Sofía, sin reasignar a Luis).
- Diagnóstico con asignación automática.
- Tutor: aceptar, rechazar con reasignación, seguimiento con valores fuera de rango, acceso a datos ajenos (404) y a páginas de administración (denegado).
- Recursos del tutor, panel del estudiante, cambio de contraseña e invalidación de sesión.
- Ejecución del script SQL y arranque de la app sobre esa base.
- Sin errores de JavaScript ni excepciones del servidor.

El proyecto no incluye tests automatizados propios.

## 6. Pendiente y posibles mejoras (no bloquean la entrega)

- Proyecto de tests xUnit para `EmparejamientoService` y `ControlIntentosLogin`. Ya están aislados en servicios, así que es directo.
- Persistir el bloqueo de login en la BD si se despliega en varios servidores.
- Paginación en el servidor si las tablas crecen mucho (hoy el buscador filtra en el navegador).
- Subida real de archivos para los recursos (hoy son enlaces).
- Gestionar carreras y áreas desde la aplicación (hoy se editan en `Catalogos.cs`).
