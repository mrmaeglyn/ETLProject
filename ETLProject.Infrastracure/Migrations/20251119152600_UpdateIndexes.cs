using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ETLProject.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IDX_ETLENTITY_FAREAMOUNT-TRIPDISTANCE",
                table: "ETLEntities");

            migrationBuilder.RenameIndex(
                name: "IDX_ETLENTITY_PICKUP-DROPOFF-PASSENGERCOUNT",
                table: "ETLEntities",
                newName: "IX_ETLEntities_Tpep_pickup_datetime_Tpep_dropoff_datetime_Passenger_count");

            migrationBuilder.CreateIndex(
                name: "IX_ETLEntities_Tpep_pickup_datetime_Tpep_dropoff_datetime",
                table: "ETLEntities",
                columns: new[] { "Tpep_pickup_datetime", "Tpep_dropoff_datetime" });

            migrationBuilder.CreateIndex(
                name: "IX_ETLEntities_Trip_distance",
                table: "ETLEntities",
                column: "Trip_distance");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ETLEntities_Tpep_pickup_datetime_Tpep_dropoff_datetime",
                table: "ETLEntities");

            migrationBuilder.DropIndex(
                name: "IX_ETLEntities_Trip_distance",
                table: "ETLEntities");

            migrationBuilder.RenameIndex(
                name: "IX_ETLEntities_Tpep_pickup_datetime_Tpep_dropoff_datetime_Passenger_count",
                table: "ETLEntities",
                newName: "IDX_ETLENTITY_PICKUP-DROPOFF-PASSENGERCOUNT");

            migrationBuilder.CreateIndex(
                name: "IDX_ETLENTITY_FAREAMOUNT-TRIPDISTANCE",
                table: "ETLEntities",
                columns: new[] { "Fare_amount", "Trip_distance" });
        }
    }
}
