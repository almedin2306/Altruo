using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RS1_2024_25.API.Migrations
{
    /// <inheritdoc />
    public partial class CleanupAuthSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Achievements_Users_UserId",
                table: "Achievements");

            migrationBuilder.DropForeignKey(
                name: "FK_EventTaskAssignments_Users_VolunteerId",
                table: "EventTaskAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_Users_UserId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_UserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Recommendations_Users_VolunteerId",
                table: "Recommendations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEvents_Users_UserId",
                table: "UserEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_VolunteerId",
                table: "UserRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_MyTasks_MyTaskID",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerInterests_Users_UserId",
                table: "VolunteerInterests");

            migrationBuilder.DropTable(
                name: "MyAuthenticationTokens");

            migrationBuilder.DropTable(
                name: "MyAppUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "User");

            migrationBuilder.RenameIndex(
                name: "IX_Users_MyTaskID",
                table: "User",
                newName: "IX_User_MyTaskID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Achievements_User_UserId",
                table: "Achievements",
                column: "UserId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_EventTaskAssignments_User_VolunteerId",
                table: "EventTaskAssignments",
                column: "VolunteerId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_User_UserId",
                table: "Feedbacks",
                column: "UserId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_User_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recommendations_User_VolunteerId",
                table: "Recommendations",
                column: "VolunteerId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_User_MyTasks_MyTaskID",
                table: "User",
                column: "MyTaskID",
                principalTable: "MyTasks",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_UserEvents_User_UserId",
                table: "UserEvents",
                column: "UserId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_User_VolunteerId",
                table: "UserRatings",
                column: "VolunteerId",
                principalTable: "User",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerInterests_User_UserId",
                table: "VolunteerInterests",
                column: "UserId",
                principalTable: "User",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Achievements_User_UserId",
                table: "Achievements");

            migrationBuilder.DropForeignKey(
                name: "FK_EventTaskAssignments_User_VolunteerId",
                table: "EventTaskAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_User_UserId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_User_UserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Recommendations_User_VolunteerId",
                table: "Recommendations");

            migrationBuilder.DropForeignKey(
                name: "FK_User_MyTasks_MyTaskID",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEvents_User_UserId",
                table: "UserEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_User_VolunteerId",
                table: "UserRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerInterests_User_UserId",
                table: "VolunteerInterests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.RenameTable(
                name: "User",
                newName: "Users");

            migrationBuilder.RenameIndex(
                name: "IX_User_MyTaskID",
                table: "Users",
                newName: "IX_Users_MyTaskID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "ID");

            migrationBuilder.CreateTable(
                name: "MyAppUsers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    IsManager = table.Column<bool>(type: "bit", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MyAppUsers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MyAuthenticationTokens",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MyAppUserId = table.Column<int>(type: "int", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MyAuthenticationTokens", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MyAuthenticationTokens_MyAppUsers_MyAppUserId",
                        column: x => x.MyAppUserId,
                        principalTable: "MyAppUsers",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MyAuthenticationTokens_MyAppUserId",
                table: "MyAuthenticationTokens",
                column: "MyAppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Achievements_Users_UserId",
                table: "Achievements",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_EventTaskAssignments_Users_VolunteerId",
                table: "EventTaskAssignments",
                column: "VolunteerId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_Users_UserId",
                table: "Feedbacks",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recommendations_Users_VolunteerId",
                table: "Recommendations",
                column: "VolunteerId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_UserEvents_Users_UserId",
                table: "UserEvents",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_VolunteerId",
                table: "UserRatings",
                column: "VolunteerId",
                principalTable: "Users",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_MyTasks_MyTaskID",
                table: "Users",
                column: "MyTaskID",
                principalTable: "MyTasks",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerInterests_Users_UserId",
                table: "VolunteerInterests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "ID");
        }
    }
}
