using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingdataforDifficultiesandRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("05dfa5e4-d53e-43b6-b9c1-524152a3f16e"), "Easy" },
                    { new Guid("1dec99ce-d2bc-4083-a9bb-e352ba75e227"), "Medium" },
                    { new Guid("25b244f7-7166-4768-bcab-90e8ac8196a8"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("1a1a9878-31cb-4b8a-8654-dee5e2c67f66"), "NSN", "Nelson", "nelson_img.jpg" },
                    { new Guid("4258c6b4-9c88-4106-b65b-74129b491ba9"), "WGN", "Wellington", "wellington_img.jpg" },
                    { new Guid("ae806278-c386-4e9e-a7df-f5b25be561c2"), "NTL", "Northland", null },
                    { new Guid("bc6622ea-9746-4655-8c7f-31e25d74c893"), "AKL", "Auckland", "auckland_img.jpg" },
                    { new Guid("df9d7e3d-f11a-4d2a-8215-6a5bb1bcd070"), "BOP", "Bay Of Plenty", null },
                    { new Guid("ff554466-2a93-4d32-b85f-2f9ccf5a52b6"), "STL", "Southland", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("05dfa5e4-d53e-43b6-b9c1-524152a3f16e"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("1dec99ce-d2bc-4083-a9bb-e352ba75e227"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("25b244f7-7166-4768-bcab-90e8ac8196a8"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("1a1a9878-31cb-4b8a-8654-dee5e2c67f66"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("4258c6b4-9c88-4106-b65b-74129b491ba9"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("ae806278-c386-4e9e-a7df-f5b25be561c2"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("bc6622ea-9746-4655-8c7f-31e25d74c893"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("df9d7e3d-f11a-4d2a-8215-6a5bb1bcd070"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("ff554466-2a93-4d32-b85f-2f9ccf5a52b6"));
        }
    }
}
