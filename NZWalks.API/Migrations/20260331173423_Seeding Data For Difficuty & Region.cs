using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDataForDifficutyRegion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("1e7d24eb-19d8-4987-804a-5633ae326a82"), "Medium" },
                    { new Guid("a09da99f-a9df-465c-8094-c12807c2b6e9"), "Hard" },
                    { new Guid("be4ead86-4470-405b-ab8f-903752c940e3"), "Easy" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("709c9089-dd4e-4cb3-a69c-afb0d7bd91bf"), "CAN", "Canterbury", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQyXo8vX9z5mPq7r8s9t0u1v2w3x4y5z6a7b8c&s" },
                    { new Guid("aaeab4f2-6ba5-47c7-a71e-e0324b455b57"), "OTG", "Otago", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQyXo8vX9z5mPq7r8s9t0u1v2w3x4y5z6a7b8c&s" },
                    { new Guid("d30f5549-45b0-40e3-8d2c-a639a9ecc47e"), "WGN", "Wellington", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpAR91TQPAZ4jPJC-4uUScmcH_6jpSOYEhMA&s" },
                    { new Guid("d37738a7-042a-402a-b7fb-57ae88779921"), "WTC", "West Coast", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQyXo8vX9z5mPq7r8s9t0u1v2w3x4y5z6a7b8c&s" },
                    { new Guid("eeecf240-8756-43e9-9563-487f67ec6a46"), "AUK", "Auckland", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTZ9KED6IcRxeV3Uhn38CLfRtpby2gObqHezA&s" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("1e7d24eb-19d8-4987-804a-5633ae326a82"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("a09da99f-a9df-465c-8094-c12807c2b6e9"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("be4ead86-4470-405b-ab8f-903752c940e3"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("709c9089-dd4e-4cb3-a69c-afb0d7bd91bf"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("aaeab4f2-6ba5-47c7-a71e-e0324b455b57"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d30f5549-45b0-40e3-8d2c-a639a9ecc47e"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d37738a7-042a-402a-b7fb-57ae88779921"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("eeecf240-8756-43e9-9563-487f67ec6a46"));
        }
    }
}
