# Ecosistema Académico

Aplicación web para gestionar **tutorías académicas**. Detecta estudiantes en riesgo mediante diagnósticos, les **asigna automáticamente el tutor más adecuado** y registra su progreso. Hay tres roles: **Administrador**, **Tutor** y **Estudiante**.

- ASP.NET Core MVC (.NET 10) + Entity Framework Core 10
- Base de datos **SQL Server**
- Bootstrap 5, jQuery Validation, Chart.js (todo servido localmente, funciona sin internet)

---

## 1. Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **SQL Server**, en cualquiera de estas versiones:
  - **LocalDB**, que viene con Visual Studio (no requiere configuración; es la opción por defecto).
  - **SQL Server Express o Developer** (gratuitos), para ver la base en SQL Server Management Studio (SSMS).
- Opcional: Visual Studio 2026 o VS Code.

## 2. Configurar la conexión a SQL Server

La cadena de conexión está en `appsettings.json`, en `ConnectionStrings:DefaultConnection`. Usa la que corresponda a tu instalación:

| Instalación | Cadena de conexión |
|---|---|
| LocalDB (por defecto) | `Server=(localdb)\\MSSQLLocalDB;Database=EcosistemaAcademicoDB;Trusted_Connection=True;TrustServerCertificate=True;` |
| SQL Server Express | `Server=localhost\\SQLEXPRESS;Database=EcosistemaAcademicoDB;Trusted_Connection=True;TrustServerCertificate=True;` |
| SQL Server Developer o Standard (instancia por defecto) | `Server=localhost;Database=EcosistemaAcademicoDB;Trusted_Connection=True;TrustServerCertificate=True;` |
| Con usuario y contraseña de SQL | `Server=localhost;Database=EcosistemaAcademicoDB;User Id=sa;Password=TU_CLAVE;TrustServerCertificate=True;` |

> En JSON, la barra invertida se escribe doble: `localhost\\SQLEXPRESS`.

## 3. Crear la base de datos

Elige **una** de estas dos opciones:

- **A. Automática (recomendada).** Basta con ejecutar la aplicación. Al arrancar, aplica las migraciones (crea o actualiza las tablas) y carga el administrador inicial y, en modo Desarrollo, los datos de ejemplo.
- **B. Con script SQL.** Abre `BaseDatos/EcosistemaAcademicoDB.sql` en SSMS, conectado a tu servidor, y ejecútalo (F5). Crea la base `EcosistemaAcademicoDB` con todas las tablas, claves e índices. Después ejecuta la aplicación para cargar los datos iniciales.

## 4. Ejecutar

**Visual Studio:** abre `EcosistemaAcademico.slnx` y pulsa F5 (perfil `https`).

**Línea de comandos:**

```bash
dotnet run --launch-profile https
```

Abre <https://localhost:7053> (o <http://localhost:5200>).

### Usuarios de prueba

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@ecosistema.com` | `Admin123*` |
| Estudiantes | `carlos.mendez@demo.com`, `ana.rodriguez@demo.com`, `luis.pena@demo.com`, `maria.santos@demo.com`, `jose.almonte@demo.com`, `laura.feliz@demo.com` | `Est123*` |
| Tutores | `rafael.perez@demo.com`, `miguel.torres@demo.com`, `carmen.vasquez@demo.com`, `pedro.martinez@demo.com`, `sofia.reyes@demo.com` | `Tutor123*` |

El administrador inicial se define en `appsettings.json` (`AdminInicial`). **Cambia su contraseña** antes de usar el sistema en producción. Los datos de ejemplo solo se cargan con `ASPNETCORE_ENVIRONMENT=Development`.

> Si tenías una base creada con una versión anterior del proyecto, bórrala para cargar los nuevos datos de ejemplo. En SSMS ejecuta `DROP DATABASE EcosistemaAcademicoDB`, o en la terminal:

```bash
dotnet ef database drop
```

---

## 5. Funciones

### Administrador
- Dashboard con indicadores, gráficas, estudiantes en riesgo sin tutor, carga de los tutores y **tutores pendientes de aprobación** (con botón *Aprobar*).
- Gestión de estudiantes, tutores, administradores, asignaturas, tutor-asignatura, diagnósticos, emparejamientos, seguimientos, recursos y repositorios, con buscador en todas las tablas.
- **Emparejamiento automático.** Eliges estudiante y asignatura y el sistema **asigna solo** al tutor con mayor afinidad. Se puede ver el ranking antes.
- **Emparejar a todos los estudiantes en riesgo** en un clic: asigna tutor a cada diagnóstico de riesgo Medio o Alto que aún no tenga tutor (primero los de riesgo Alto).
- Al registrar un diagnóstico de riesgo Medio o Alto, se asigna tutor automáticamente (casilla activada por defecto).

### Tutor
- Panel con sus estudiantes, diagnósticos, progreso y próxima sesión.
- **Aceptar o rechazar** las tutorías asignadas. Si rechaza, el sistema **reasigna automáticamente** al siguiente mejor tutor.
- Registrar seguimientos (solo de sus estudiantes) y publicar recursos (solo de las asignaturas que imparte).

### Estudiante
- Panel con sus tutorías, progreso, calificaciones, diagnósticos y recursos recomendados.

### Todos
- Cambiar contraseña. Cerrar sesión.

### Algoritmo de afinidad (0 a 100)
| Factor | Peso |
|---|---|
| Dominio de la asignatura (Avanzado 30 · Intermedio 20 · Básico 10) | 30 |
| Calificación del tutor (calificación / 5 × 30) | 30 |
| Experiencia (mín(años, 10) / 10 × 20) | 20 |
| Cupos libres ((1 − vigentes / capacidad) × 20) | 20 |

Solo participan tutores activos, con la asignatura asignada, con cupo y que no hayan rechazado antes a ese estudiante en esa asignatura.

---

## 6. Seguridad y validaciones

| Regla | Detalle |
|---|---|
| **Intentos de inicio de sesión** | Máximo **5** fallos seguidos por correo. Al quinto, el acceso se bloquea **15 minutos** con el mensaje "intenta de nuevo en X minutos". Tras cada fallo se indica cuántos intentos quedan. |
| **Correo** | Obligatorio con `@` y dominio (`nombre@dominio.com`). Máximo 100 caracteres. No se puede repetir. |
| **Nombre y apellido** | Entre 2 y **50 caracteres** (el campo no deja escribir más y muestra un contador), solo letras, tildes y espacios. |
| **Semestre** | Lista desplegable limitada a la duración de la carrera (Informática, Administración, Contabilidad, Educación, Enfermería, Mercadeo y Psicología: 8; Derecho e Ingenierías: 10; Medicina: 12). También se comprueba en el servidor. |
| **Promedio** | Entre 0 y 100. |
| **Carrera** | Solo de la lista oficial. Cualquier otro valor se rechaza, también si se envía saltándose el formulario. |
| **Especialidad del tutor** | Solo las áreas de estudio de la institución. Un tutor **solo puede impartir asignaturas de su área** y solo puede publicar recursos de asignaturas que imparte. |
| **Matrícula** | Formato `0000-0000`, única. |
| **Otros** | Calificaciones de 0 a 100, progreso de 0 a 100 %, fechas no futuras, enlaces `http(s)://`, código de asignatura `ABC-123` único. |

Todas las reglas se comprueban en el navegador (mensajes inmediatos en español) **y** en el servidor. Las listas de carreras y áreas se editan en `Models/Catalogos.cs`, y los límites en la clase `Reglas` del mismo archivo.

Además:
- Contraseñas cifradas con BCrypt.
- Token antifalsificación en todos los formularios.
- Cerrar sesión solo por POST.
- Si un administrador desactiva a un usuario, su sesión abierta se cierra.
- Cada tutor y estudiante solo puede ver y modificar sus propios datos.

---

## 7. Estructura

```
Controllers/     Un controlador por módulo + Account (login/registro), Home (paneles), Tutorias (aceptar/rechazar)
Services/        EmparejamientoService (algoritmo), ControlIntentosLogin (límite de intentos)
Models/          Entidades/, Data/ (DbContext y datos demo), Validaciones/, Catalogos.cs, ViewModels
Views/           Vistas Razor; Shared/ contiene el layout, modales y parciales comunes
Migrations/      Migraciones de EF Core (Inicial, ValidacionesYMejoras)
BaseDatos/       Script SQL para SQL Server
wwwroot/js/      site.js (modales, envío de formularios, buscador) y validacion-es.js
```

### Comandos útiles de EF Core

```bash
dotnet tool install --global dotnet-ef
```

```bash
dotnet ef migrations add NombreDelCambio
```

```bash
dotnet ef database update
```

```bash
dotnet ef migrations script --idempotent -o migraciones.sql
```

Si regeneras el script tras una nueva migración, copia su contenido en `BaseDatos/EcosistemaAcademicoDB.sql` debajo de la cabecera (`CREATE DATABASE`, `USE` y `SET QUOTED_IDENTIFIER ON`).

---

## 8. Diseño de la interfaz

Estilo *Clean Corporate*, definido en un único archivo: `wwwroot/css/app.css`. Bootstrap 5.3 se mantiene como base y se re-tematiza con sus variables CSS.

| Elemento | Detalle |
|---|---|
| Paleta | Azul corporativo `#1d4ed8`, azul marino `#0b1b36` (menú), neutros pizarra; estados verde, ámbar, rojo e info en tonos suaves |
| Tipografía | Inter (servida localmente en `wwwroot/lib/inter`) |
| Iconos | Bootstrap Icons 1.13 (en `wwwroot/lib/bootstrap-icons`) |
| Estructura | Menú lateral contraíble (se recuerda en el navegador), barra superior con migas y menú de usuario; en móvil el menú es un panel deslizante |
| Componentes | Tarjetas KPI, tablas con buscador sin tildes, contador y paginación, modales animados, notificaciones flotantes, confirmaciones en modal, estados vacíos y de carga |
| Animaciones | Entradas escalonadas, hover en tarjetas y botones, barra de carga al navegar. Se desactivan si el sistema pide "reducir movimiento" |

Todo funciona sin internet: no se usa ningún CDN.
