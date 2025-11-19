using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ETLProject.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ETLEntities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tpep_pickup_datetime = table.Column<DateTime>(type: "datetime2", maxLength: 3, nullable: true),
                    Tpep_dropoff_datetime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Passenger_count = table.Column<int>(type: "int", nullable: false),
                    Trip_distance = table.Column<double>(type: "float", nullable: false),
                    Store_and_fwd_flag = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PULocationID = table.Column<int>(type: "int", nullable: false),
                    DOLocationID = table.Column<int>(type: "int", nullable: false),
                    Fare_amount = table.Column<double>(type: "float", nullable: false),
                    Tip_amount = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ETLEntities", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IDX_ETLENTITY_FAREAMOUNT-TRIPDISTANCE",
                table: "ETLEntities",
                columns: new[] { "Fare_amount", "Trip_distance" });

            migrationBuilder.CreateIndex(
                name: "IDX_ETLENTITY_PICKUP-DROPOFF-PASSENGERCOUNT",
                table: "ETLEntities",
                columns: new[] { "Tpep_pickup_datetime", "Tpep_dropoff_datetime", "Passenger_count" },
                unique: true,
                filter: "[Tpep_pickup_datetime] IS NOT NULL AND [Tpep_dropoff_datetime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ETLEntities_PULocationID",
                table: "ETLEntities",
                column: "PULocationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ETLEntities");
        }
    }
}
