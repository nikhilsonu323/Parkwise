using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parkwise.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddReceiptSequenceAndCompletedExitIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "receipt_number_seq");

            migrationBuilder.Sql(
                """
                SELECT setval(
                    'receipt_number_seq',
                    GREATEST((SELECT COUNT(*) FROM parking_sessions), 1),
                    (SELECT COUNT(*) > 0 FROM parking_sessions)
                );
                """);

            migrationBuilder.CreateIndex(
                name: "IX_parking_sessions_Completed_ExitTime",
                table: "parking_sessions",
                column: "ExitTime",
                descending: new bool[0],
                filter: "\"Status\" = 2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_parking_sessions_Completed_ExitTime",
                table: "parking_sessions");

            migrationBuilder.DropSequence(
                name: "receipt_number_seq");
        }
    }
}
