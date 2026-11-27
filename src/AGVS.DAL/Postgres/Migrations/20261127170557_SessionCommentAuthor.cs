using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SessionCommentAuthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "commented_at",
                table: "training_sessions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "commented_by_id",
                table: "training_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_commented_by_id",
                table: "training_sessions",
                column: "commented_by_id");

            migrationBuilder.AddForeignKey(
                name: "fk_training_sessions_users_commented_by_id",
                table: "training_sessions",
                column: "commented_by_id",
                principalTable: "users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_training_sessions_users_commented_by_id",
                table: "training_sessions");

            migrationBuilder.DropIndex(
                name: "ix_training_sessions_commented_by_id",
                table: "training_sessions");

            migrationBuilder.DropColumn(
                name: "commented_at",
                table: "training_sessions");

            migrationBuilder.DropColumn(
                name: "commented_by_id",
                table: "training_sessions");
        }
    }
}
