using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGTM.Migrations
{
    /// <inheritdoc />
    public partial class AgregarUsuariosYActualizarPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[Usuarios]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [Usuarios] (
                        [UsuarioID] int NOT NULL IDENTITY,
                        [Nombre] nvarchar(100) NOT NULL,
                        [UsuarioLogin] nvarchar(50) NOT NULL,
                        [PasswordHash] nvarchar(255) NOT NULL,
                        [Rol] nvarchar(20) NOT NULL,
                        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([UsuarioID])
                    );
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[Usuarios]', N'U') IS NOT NULL
                BEGIN
                    DROP TABLE [Usuarios];
                END
                """);
        }
    }
}
