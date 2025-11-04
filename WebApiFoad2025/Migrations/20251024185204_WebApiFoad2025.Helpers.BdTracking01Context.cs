using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApiFoad2025.Migrations
{
    /// <inheritdoc />
    public partial class WebApiFoad2025HelpersBdTracking01Context : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserColis",
                columns: table => new
                {
                    IdUserColis = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomUserColis = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    PrenomUserColis = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    EmailUserColis = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AdresseUserColis = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    StatutUserColis = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CniUserColis = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TelUserColis = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserColis", x => x.IdUserColis);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserColis");
        }
    }
}
