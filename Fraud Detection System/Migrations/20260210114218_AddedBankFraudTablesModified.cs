using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fraud_Detection_System.Migrations
{
    /// <inheritdoc />
    public partial class AddedBankFraudTablesModified : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FraudDetections_Customers_CustomerId",
                table: "FraudDetections");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FraudDetections",
                table: "FraudDetections");

            migrationBuilder.RenameTable(
                name: "FraudDetections",
                newName: "FraudDetection");

            migrationBuilder.RenameIndex(
                name: "IX_FraudDetections_CustomerId",
                table: "FraudDetection",
                newName: "IX_FraudDetection_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FraudDetection",
                table: "FraudDetection",
                column: "FraudId");

            migrationBuilder.AddForeignKey(
                name: "FK_FraudDetection_Customers_CustomerId",
                table: "FraudDetection",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FraudDetection_Customers_CustomerId",
                table: "FraudDetection");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FraudDetection",
                table: "FraudDetection");

            migrationBuilder.RenameTable(
                name: "FraudDetection",
                newName: "FraudDetections");

            migrationBuilder.RenameIndex(
                name: "IX_FraudDetection_CustomerId",
                table: "FraudDetections",
                newName: "IX_FraudDetections_CustomerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FraudDetections",
                table: "FraudDetections",
                column: "FraudId");

            migrationBuilder.AddForeignKey(
                name: "FK_FraudDetections_Customers_CustomerId",
                table: "FraudDetections",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");
        }
    }
}
