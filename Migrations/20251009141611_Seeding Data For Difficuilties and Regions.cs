using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalksAPI_Ver1._0.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDataForDifficuiltiesandRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Diffculties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("1d041812-34ec-4427-8ef1-9157004fed8d"), "Easy" },
                    { new Guid("2a0ca75a-f358-475b-8472-5f6f88a9b6c3"), "Medium" },
                    { new Guid("61248098-0891-485c-b051-0d69bef74972"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("33696993-ecc8-492e-96ce-f3189804fce7"), "STL", "Sountland", "STL.png" },
                    { new Guid("71c9e4b5-b9f4-4d97-a94e-bdda02c46380"), "Ack", "Auckland", "Ach.png" },
                    { new Guid("7a469ebf-ba82-4bdd-b6d5-e4a8c1bcb3fa"), "STL", "Nelson", "STL.png" },
                    { new Guid("8a1bdab8-4eb6-4353-a15b-ee7d28bd5f59"), "NTL", "Northland", "NTL.png" },
                    { new Guid("e658139e-86f2-49a0-949a-8949d557576c"), "BOP", "Bay of Plenty", "BOP.png" },
                    { new Guid("f082b1d1-a2ad-4d5f-a167-3d430b635a63"), "WGN", "Wellington", "WGN.png" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Diffculties",
                keyColumn: "Id",
                keyValue: new Guid("1d041812-34ec-4427-8ef1-9157004fed8d"));

            migrationBuilder.DeleteData(
                table: "Diffculties",
                keyColumn: "Id",
                keyValue: new Guid("2a0ca75a-f358-475b-8472-5f6f88a9b6c3"));

            migrationBuilder.DeleteData(
                table: "Diffculties",
                keyColumn: "Id",
                keyValue: new Guid("61248098-0891-485c-b051-0d69bef74972"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("33696993-ecc8-492e-96ce-f3189804fce7"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("71c9e4b5-b9f4-4d97-a94e-bdda02c46380"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("7a469ebf-ba82-4bdd-b6d5-e4a8c1bcb3fa"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("8a1bdab8-4eb6-4353-a15b-ee7d28bd5f59"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("e658139e-86f2-49a0-949a-8949d557576c"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("f082b1d1-a2ad-4d5f-a167-3d430b635a63"));
        }
    }
}
