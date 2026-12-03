using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcosistemaAcademico.Migrations
{
    /// <inheritdoc />
    public partial class ValidacionesYMejoras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Adapta los datos creados con la versión anterior (sin límites) para que
            // los cambios de esta migración no fallen: recorta los textos largos y
            // resuelve los valores repetidos que impedirían crear los índices únicos.
            migrationBuilder.Sql(@"
                UPDATE [Usuarios] SET [Rol] = LEFT([Rol], 20) WHERE LEN([Rol]) > 20;
                UPDATE [Usuarios] SET [PasswordHash] = LEFT([PasswordHash], 100) WHERE LEN([PasswordHash]) > 100;
                UPDATE [Usuarios] SET [Nombre] = LEFT([Nombre], 50) WHERE LEN([Nombre]) > 50;
                UPDATE [Usuarios] SET [Correo] = LEFT([Correo], 100) WHERE LEN([Correo]) > 100;
                UPDATE [Usuarios] SET [Apellido] = LEFT([Apellido], 50) WHERE LEN([Apellido]) > 50;
                UPDATE [Tutores] SET [Especialidad] = LEFT([Especialidad], 60) WHERE LEN([Especialidad]) > 60;
                UPDATE [Tutores] SET [Disponibilidad] = LEFT([Disponibilidad], 100) WHERE LEN([Disponibilidad]) > 100;
                UPDATE [TutorAsignaturas] SET [NivelDominio] = LEFT([NivelDominio], 20) WHERE LEN([NivelDominio]) > 20;
                UPDATE [Seguimientos] SET [Observaciones] = LEFT([Observaciones], 500) WHERE LEN([Observaciones]) > 500;
                UPDATE [Repositorios] SET [Ubicacion] = LEFT([Ubicacion], 100) WHERE LEN([Ubicacion]) > 100;
                UPDATE [Repositorios] SET [Tipo] = LEFT([Tipo], 20) WHERE LEN([Tipo]) > 20;
                UPDATE [Repositorios] SET [Sede] = LEFT([Sede], 60) WHERE LEN([Sede]) > 60;
                UPDATE [Repositorios] SET [Nombre] = LEFT([Nombre], 100) WHERE LEN([Nombre]) > 100;
                UPDATE [Recursos] SET [UrlRuta] = LEFT([UrlRuta], 300) WHERE LEN([UrlRuta]) > 300;
                UPDATE [Recursos] SET [Titulo] = LEFT([Titulo], 150) WHERE LEN([Titulo]) > 150;
                UPDATE [Recursos] SET [Tipo] = LEFT([Tipo], 20) WHERE LEN([Tipo]) > 20;
                UPDATE [Estudiantes] SET [Matricula] = LEFT([Matricula], 9) WHERE LEN([Matricula]) > 9;
                UPDATE [Estudiantes] SET [Carrera] = LEFT([Carrera], 60) WHERE LEN([Carrera]) > 60;
                UPDATE [Emparejamientos] SET [Estado] = LEFT([Estado], 20) WHERE LEN([Estado]) > 20;
                UPDATE [Diagnosticos] SET [Observaciones] = LEFT([Observaciones], 500) WHERE LEN([Observaciones]) > 500;
                UPDATE [Diagnosticos] SET [NivelRiesgo] = LEFT([NivelRiesgo], 10) WHERE LEN([NivelRiesgo]) > 10;
                UPDATE [Diagnosticos] SET [Fortalezas] = LEFT([Fortalezas], 500) WHERE LEN([Fortalezas]) > 500;
                UPDATE [Diagnosticos] SET [Debilidades] = LEFT([Debilidades], 500) WHERE LEN([Debilidades]) > 500;
                UPDATE [Asignaturas] SET [Nombre] = LEFT([Nombre], 100) WHERE LEN([Nombre]) > 100;
                UPDATE [Asignaturas] SET [Descripcion] = LEFT([Descripcion], 500) WHERE LEN([Descripcion]) > 500;
                UPDATE [Asignaturas] SET [Codigo] = LEFT([Codigo], 7) WHERE LEN([Codigo]) > 7;
                UPDATE [Asignaturas] SET [Area] = LEFT([Area], 60) WHERE LEN([Area]) > 60;
                UPDATE [Administradores] SET [NivelAcceso] = LEFT([NivelAcceso], 20) WHERE LEN([NivelAcceso]) > 20;
                UPDATE [Administradores] SET [Departamento] = LEFT([Departamento], 60) WHERE LEN([Departamento]) > 60;
                UPDATE [Administradores] SET [Cargo] = LEFT([Cargo], 60) WHERE LEN([Cargo]) > 60;
            ");

            // Correos repetidos: se conserva el más antiguo; los demás quedan marcados para corregirlos
            migrationBuilder.Sql(@"
                UPDATE u SET Correo = LEFT(CONCAT('duplicado', u.Id, '.', u.Correo), 100)
                FROM [Usuarios] u
                WHERE EXISTS (SELECT 1 FROM [Usuarios] o WHERE o.Correo = u.Correo AND o.Id < u.Id);
            ");

            // Matrículas repetidas: se conserva la más antigua; las demás reciben una provisional (X + Id)
            migrationBuilder.Sql(@"
                UPDATE e SET Matricula = 'X' + RIGHT('00000000' + CAST(e.Id AS varchar(10)), 8)
                FROM [Estudiantes] e
                WHERE EXISTS (SELECT 1 FROM [Estudiantes] o WHERE o.Matricula = e.Matricula AND o.Id < e.Id);
            ");

            // Códigos de asignatura repetidos: igual que las matrículas
            migrationBuilder.Sql(@"
                UPDATE a SET Codigo = 'X' + RIGHT('000000' + CAST(a.Id AS varchar(10)), 6)
                FROM [Asignaturas] a
                WHERE EXISTS (SELECT 1 FROM [Asignaturas] o WHERE o.Codigo = a.Codigo AND o.Id < a.Id);
            ");

            // Asignaciones tutor-asignatura repetidas: se deja solo la primera
            migrationBuilder.Sql(@"
                DELETE t FROM [TutorAsignaturas] t
                WHERE EXISTS (SELECT 1 FROM [TutorAsignaturas] o
                              WHERE o.TutorId = t.TutorId AND o.AsignaturaId = t.AsignaturaId AND o.Id < t.Id);
            ");

            migrationBuilder.DropIndex(
                name: "IX_TutorAsignaturas_TutorId",
                table: "TutorAsignaturas");

            migrationBuilder.AlterColumn<string>(
                name: "Rol",
                table: "Usuarios",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Usuarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Usuarios",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Usuarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Apellido",
                table: "Usuarios",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Especialidad",
                table: "Tutores",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Disponibilidad",
                table: "Tutores",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NivelDominio",
                table: "TutorAsignaturas",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Observaciones",
                table: "Seguimientos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ubicacion",
                table: "Repositorios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Repositorios",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Sede",
                table: "Repositorios",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Repositorios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UrlRuta",
                table: "Recursos",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "Recursos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Recursos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Matricula",
                table: "Estudiantes",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Carrera",
                table: "Estudiantes",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Emparejamientos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Observaciones",
                table: "Diagnosticos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NivelRiesgo",
                table: "Diagnosticos",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Fortalezas",
                table: "Diagnosticos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Debilidades",
                table: "Diagnosticos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Asignaturas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Asignaturas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Asignaturas",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Area",
                table: "Asignaturas",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NivelAcceso",
                table: "Administradores",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Departamento",
                table: "Administradores",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Cargo",
                table: "Administradores",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TutorAsignaturas_TutorId_AsignaturaId",
                table: "TutorAsignaturas",
                columns: new[] { "TutorId", "AsignaturaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Matricula",
                table: "Estudiantes",
                column: "Matricula",
                unique: true,
                filter: "[Matricula] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Asignaturas_Codigo",
                table: "Asignaturas",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_TutorAsignaturas_TutorId_AsignaturaId",
                table: "TutorAsignaturas");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_Matricula",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Asignaturas_Codigo",
                table: "Asignaturas");

            migrationBuilder.AlterColumn<string>(
                name: "Rol",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Apellido",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Especialidad",
                table: "Tutores",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Disponibilidad",
                table: "Tutores",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NivelDominio",
                table: "TutorAsignaturas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Observaciones",
                table: "Seguimientos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Ubicacion",
                table: "Repositorios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Repositorios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Sede",
                table: "Repositorios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Repositorios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "UrlRuta",
                table: "Recursos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "Recursos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Recursos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Matricula",
                table: "Estudiantes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(9)",
                oldMaxLength: 9);

            migrationBuilder.AlterColumn<string>(
                name: "Carrera",
                table: "Estudiantes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Emparejamientos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Observaciones",
                table: "Diagnosticos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NivelRiesgo",
                table: "Diagnosticos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Fortalezas",
                table: "Diagnosticos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Debilidades",
                table: "Diagnosticos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Asignaturas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Asignaturas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Asignaturas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(7)",
                oldMaxLength: 7);

            migrationBuilder.AlterColumn<string>(
                name: "Area",
                table: "Asignaturas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "NivelAcceso",
                table: "Administradores",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Departamento",
                table: "Administradores",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Cargo",
                table: "Administradores",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.CreateIndex(
                name: "IX_TutorAsignaturas_TutorId",
                table: "TutorAsignaturas",
                column: "TutorId");
        }
    }
}
