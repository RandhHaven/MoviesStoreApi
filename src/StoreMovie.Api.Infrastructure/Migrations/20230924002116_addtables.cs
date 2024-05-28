using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreMovie.Api.Infrastructure.Migrations
{
    public partial class addtables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Created",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "FechaFin",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "MaximaCantidadDeCuotas",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "PorcentajeDeDescuento",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "ValorInteresCuotas",
                table: "Promotions");

            migrationBuilder.RenameColumn(
                name: "LastModifiedBy",
                table: "Promotions",
                newName: "LastModifiedByUserId");

            migrationBuilder.RenameColumn(
                name: "LastModified",
                table: "Promotions",
                newName: "LastDateModified");

            migrationBuilder.RenameColumn(
                name: "FechaModificacion",
                table: "Promotions",
                newName: "EndDate");

            migrationBuilder.RenameColumn(
                name: "FechaInicio",
                table: "Promotions",
                newName: "EffectiveDate");

            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "Promotions",
                newName: "DateCreated");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Promotions",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Promotions",
                newName: "Active");

            migrationBuilder.AddColumn<int>(
                name: "Code",
                table: "Promotions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PromocionName",
                table: "Promotions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MethodPayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodPayments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductCategorys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategorys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Provinces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Provinces_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PromotionConfigures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PromotionCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeansPaymentCode = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MeansPaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: true),
                    BankId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductCategoryId = table.Column<int>(type: "int", nullable: true),
                    ProductCategoryId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DuesQuanty = table.Column<int>(type: "int", nullable: true),
                    ValorInteresCuotas = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PorcentajeDeDescuento = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastDateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionConfigures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionConfigures_Banks_BankId1",
                        column: x => x.BankId1,
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromotionConfigures_MethodPayments_MeansPaymentId",
                        column: x => x.MeansPaymentId,
                        principalTable: "MethodPayments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromotionConfigures_ProductCategorys_ProductCategoryId1",
                        column: x => x.ProductCategoryId1,
                        principalTable: "ProductCategorys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromotionConfigures_Promotions_PromotionCode",
                        column: x => x.PromotionCode,
                        principalTable: "Promotions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_BankId1",
                table: "PromotionConfigures",
                column: "BankId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_MeansPaymentId",
                table: "PromotionConfigures",
                column: "MeansPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_ProductCategoryId1",
                table: "PromotionConfigures",
                column: "ProductCategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConfigures_PromotionCode",
                table: "PromotionConfigures",
                column: "PromotionCode");

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_CountryId",
                table: "Provinces",
                column: "CountryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PromotionConfigures");

            migrationBuilder.DropTable(
                name: "Provinces");

            migrationBuilder.DropTable(
                name: "Banks");

            migrationBuilder.DropTable(
                name: "MethodPayments");

            migrationBuilder.DropTable(
                name: "ProductCategorys");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "PromocionName",
                table: "Promotions");

            migrationBuilder.RenameColumn(
                name: "LastModifiedByUserId",
                table: "Promotions",
                newName: "LastModifiedBy");

            migrationBuilder.RenameColumn(
                name: "LastDateModified",
                table: "Promotions",
                newName: "LastModified");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "Promotions",
                newName: "FechaModificacion");

            migrationBuilder.RenameColumn(
                name: "EffectiveDate",
                table: "Promotions",
                newName: "FechaInicio");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                table: "Promotions",
                newName: "FechaCreacion");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Promotions",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "Active",
                table: "Promotions",
                newName: "Activo");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Promotions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaFin",
                table: "Promotions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaximaCantidadDeCuotas",
                table: "Promotions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeDeDescuento",
                table: "Promotions",
                type: "decimal(18,2)",
                maxLength: 200,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorInteresCuotas",
                table: "Promotions",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
