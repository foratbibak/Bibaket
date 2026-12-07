using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bibaket.Ifra.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitCritas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Comment_Criterias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment_Criterias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Comment_Criteria_Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommentId = table.Column<int>(type: "int", nullable: false),
                    CriteriaId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment_Criteria_Ratings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comment_Criteria_Ratings_Comment_Criterias_CriteriaId",
                        column: x => x.CriteriaId,
                        principalTable: "Comment_Criterias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comment_Criteria_Ratings_ProductComments_CommentId",
                        column: x => x.CommentId,
                        principalTable: "ProductComments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Criteria_Ratings_CommentId",
                table: "Comment_Criteria_Ratings",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Criteria_Ratings_CriteriaId",
                table: "Comment_Criteria_Ratings",
                column: "CriteriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comment_Criteria_Ratings");

            migrationBuilder.DropTable(
                name: "Comment_Criterias");
        }
    }
}
