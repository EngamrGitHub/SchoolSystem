using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSupervisor2ToCommittee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExamCommittees_Teachers_SupervisorId",
                table: "ExamCommittees");

            migrationBuilder.AddColumn<int>(
                name: "Supervisor2Id",
                table: "ExamCommittees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExamCommittees_Supervisor2Id",
                table: "ExamCommittees",
                column: "Supervisor2Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExamCommittees_Teachers_Supervisor2Id",
                table: "ExamCommittees",
                column: "Supervisor2Id",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExamCommittees_Teachers_SupervisorId",
                table: "ExamCommittees",
                column: "SupervisorId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExamCommittees_Teachers_Supervisor2Id",
                table: "ExamCommittees");

            migrationBuilder.DropForeignKey(
                name: "FK_ExamCommittees_Teachers_SupervisorId",
                table: "ExamCommittees");

            migrationBuilder.DropIndex(
                name: "IX_ExamCommittees_Supervisor2Id",
                table: "ExamCommittees");

            migrationBuilder.DropColumn(
                name: "Supervisor2Id",
                table: "ExamCommittees");

            migrationBuilder.AddForeignKey(
                name: "FK_ExamCommittees_Teachers_SupervisorId",
                table: "ExamCommittees",
                column: "SupervisorId",
                principalTable: "Teachers",
                principalColumn: "Id");
        }
    }
}
