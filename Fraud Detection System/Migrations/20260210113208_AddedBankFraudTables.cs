using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fraud_Detection_System.Migrations
{
    /// <inheritdoc />
    public partial class AddedBankFraudTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccounts_Customers_CustomerId",
                table: "BankAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_FraudDetection_Customers_CustomerId",
                table: "FraudDetection");

            migrationBuilder.DropIndex(
                name: "IX_BankAccounts_CustomerId",
                table: "BankAccounts");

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

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_CustomerId",
                table: "BankAccounts",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccounts_Customers_CustomerId",
                table: "BankAccounts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_FraudDetections_Customers_CustomerId",
                table: "FraudDetections",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankAccounts_Customers_CustomerId",
                table: "BankAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_FraudDetections_Customers_CustomerId",
                table: "FraudDetections");

            migrationBuilder.DropIndex(
                name: "IX_BankAccounts_CustomerId",
                table: "BankAccounts");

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

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_CustomerId",
                table: "BankAccounts",
                column: "CustomerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BankAccounts_Customers_CustomerId",
                table: "BankAccounts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FraudDetection_Customers_CustomerId",
                table: "FraudDetection",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");
        }
    }
}
