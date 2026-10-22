using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreMovie.Api.Infrastructure.Migrations
{
    /// <summary>
    /// Las FKs reales de PromotionConfigure eran columnas sombra creadas por EF (MeansPaymentId, BankId1,
    /// ProductCategoryId1, obligatorias) porque las declaradas (MeansPaymentCode, BankId int, ProductCategoryId int)
    /// no coincidían con las claves Guid. Se eliminan las declaradas, que nunca se usaron, y se renombran las
    /// sombra conservando sus datos. Las tres pasan a ser opcionales.
    /// Migración editada a mano: la generada borraba BankId1/ProductCategoryId1 y convertía int a uniqueidentifier.
    /// </summary>
    public partial class FixPromotionConfigureForeignKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_Banks_BankId1",
                table: "PromotionConfigures");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_MethodPayments_MeansPaymentId",
                table: "PromotionConfigures");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_ProductCategories_ProductCategoryId1",
                table: "PromotionConfigures");

            migrationBuilder.DropIndex(
                name: "IX_PromotionConfigures_BankId1",
                table: "PromotionConfigures");

            migrationBuilder.DropIndex(
                name: "IX_PromotionConfigures_ProductCategoryId1",
                table: "PromotionConfigures");

            // Columnas declaradas en la entidad que EF nunca usó como FK.
            migrationBuilder.DropColumn(
                name: "MeansPaymentCode",
                table: "PromotionConfigures");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "PromotionConfigures");

            migrationBuilder.DropColumn(
                name: "ProductCategoryId",
                table: "PromotionConfigures");

            // Las FKs reales toman el nombre correcto conservando los datos.
            migrationBuilder.RenameColumn(
                name: "BankId1",
                table: "PromotionConfigures",
                newName: "BankId");

            migrationBuilder.RenameColumn(
                name: "ProductCategoryId1",
                table: "PromotionConfigures",
                newName: "ProductCategoryId");

            migrationBuilder.AlterColumn<Guid>(
                name: "MeansPaymentId",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "BankId",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductCategoryId",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "PorcentajeDeDescuento",
                table: "PromotionConfigures",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_BankId",
                table: "PromotionConfigures",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_ProductCategoryId",
                table: "PromotionConfigures",
                column: "ProductCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_Banks_BankId",
                table: "PromotionConfigures",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_MethodPayments_MeansPaymentId",
                table: "PromotionConfigures",
                column: "MeansPaymentId",
                principalTable: "MethodPayments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_ProductCategories_ProductCategoryId",
                table: "PromotionConfigures",
                column: "ProductCategoryId",
                principalTable: "ProductCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>
        /// Vuelve al esquema anterior. Falla si hay líneas sin medio de pago, banco o categoría,
        /// porque en el esquema anterior esas columnas eran obligatorias.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_Banks_BankId",
                table: "PromotionConfigures");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_MethodPayments_MeansPaymentId",
                table: "PromotionConfigures");

            migrationBuilder.DropForeignKey(
                name: "FK_PromotionConfigures_ProductCategories_ProductCategoryId",
                table: "PromotionConfigures");

            migrationBuilder.DropIndex(
                name: "IX_PromotionConfigures_BankId",
                table: "PromotionConfigures");

            migrationBuilder.DropIndex(
                name: "IX_PromotionConfigures_ProductCategoryId",
                table: "PromotionConfigures");

            migrationBuilder.AlterColumn<decimal>(
                name: "PorcentajeDeDescuento",
                table: "PromotionConfigures",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "MeansPaymentId",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "BankId",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductCategoryId",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "BankId",
                table: "PromotionConfigures",
                newName: "BankId1");

            migrationBuilder.RenameColumn(
                name: "ProductCategoryId",
                table: "PromotionConfigures",
                newName: "ProductCategoryId1");

            migrationBuilder.AddColumn<Guid>(
                name: "MeansPaymentCode",
                table: "PromotionConfigures",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BankId",
                table: "PromotionConfigures",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductCategoryId",
                table: "PromotionConfigures",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_BankId1",
                table: "PromotionConfigures",
                column: "BankId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_ProductCategoryId1",
                table: "PromotionConfigures",
                column: "ProductCategoryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_Banks_BankId1",
                table: "PromotionConfigures",
                column: "BankId1",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionConfigures_MethodPayments_MeansPaymentId",
                table: "PromotionConfigures",
                column: "MeansPaymentId",
                principalTable: "MethodPayments",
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
    }
}
