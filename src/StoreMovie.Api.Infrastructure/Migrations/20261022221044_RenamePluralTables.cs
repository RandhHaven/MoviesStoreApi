using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreMovie.Api.Infrastructure.Migrations
{
    public partial class RenamePluralTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Localitys_Countries_CountryId",
                table: "Localitys");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_ProductCategorys_ProductCategoryId1",
                table: "PromotionConfigures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductCategorys",
                table: "ProductCategorys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Localitys",
                table: "Localitys");

            migrationBuilder.RenameTable(
                name: "ProductCategorys",
                newName: "ProductCategories");

            migrationBuilder.RenameTable(
                name: "Localitys",
                newName: "Localities");

            migrationBuilder.RenameIndex(
                name: "IX_Localitys_CountryId",
                table: "Localities",
                newName: "IX_Localities_CountryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductCategories",
                table: "ProductCategories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Localities",
                table: "Localities",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Localities_Countries_CountryId",
                table: "Localities",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_ProductCategories_ProductCategoryId1",
                table: "PromotionConfigures",
                column: "ProductCategoryId1",
                principalTable: "ProductCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Localities_Countries_CountryId",
                table: "Localities");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_ProductCategories_ProductCategoryId1",
                table: "PromotionConfigures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductCategories",
                table: "ProductCategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Localities",
                table: "Localities");

            migrationBuilder.RenameTable(
                name: "ProductCategories",
                newName: "ProductCategorys");

            migrationBuilder.RenameTable(
                name: "Localities",
                newName: "Localitys");

            migrationBuilder.RenameIndex(
                name: "IX_Localities_CountryId",
                table: "Localitys",
                newName: "IX_Localitys_CountryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductCategorys",
                table: "ProductCategorys",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Localitys",
                table: "Localitys",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Localitys_Countries_CountryId",
                table: "Localitys",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_ProductCategorys_ProductCategoryId1",
                table: "PromotionConfigures",
                column: "ProductCategoryId1",
                principalTable: "ProductCategorys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
