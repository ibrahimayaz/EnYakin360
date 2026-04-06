using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnYakin360.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveShadowServiceCategoryId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceProviderCategories_ServiceCategories_ServiceCategoryId",
                schema: "eny",
                table: "ServiceProviderCategories");

            migrationBuilder.DropIndex(
                name: "IX_ServiceProviderCategories_ServiceCategoryId",
                schema: "eny",
                table: "ServiceProviderCategories");

            migrationBuilder.DropColumn(
                name: "ServiceCategoryId",
                schema: "eny",
                table: "ServiceProviderCategories");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServiceCategoryId",
                schema: "eny",
                table: "ServiceProviderCategories",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderCategories_ServiceCategoryId",
                schema: "eny",
                table: "ServiceProviderCategories",
                column: "ServiceCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceProviderCategories_ServiceCategories_ServiceCategoryId",
                schema: "eny",
                table: "ServiceProviderCategories",
                column: "ServiceCategoryId",
                principalSchema: "eny",
                principalTable: "ServiceCategories",
                principalColumn: "Id");
        }
    }
}
