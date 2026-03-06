using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RS1_2024_25.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserTableUseAppUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "FK_UserEvents_User_UserId",
                table: "UserEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_User_VolunteerId",
                table: "UserRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerInterests_User_UserId",
                table: "VolunteerInterests");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.AddForeignKey(
                name: "FK_Achievements_AppUsers_UserId",
                table: "Achievements",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventTaskAssignments_AppUsers_VolunteerId",
                table: "EventTaskAssignments",
                column: "VolunteerId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_AppUsers_UserId",
                table: "Feedbacks",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AppUsers_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Recommendations_AppUsers_VolunteerId",
                table: "Recommendations",
                column: "VolunteerId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserEvents_AppUsers_UserId",
                table: "UserEvents",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_AppUsers_VolunteerId",
                table: "UserRatings",
                column: "VolunteerId",
                principalTable: "AppUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerInterests_AppUsers_UserId",
                table: "VolunteerInterests",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Achievements_AppUsers_UserId",
                table: "Achievements");

            migrationBuilder.DropForeignKey(
                name: "FK_EventTaskAssignments_AppUsers_VolunteerId",
                table: "EventTaskAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_AppUsers_UserId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AppUsers_UserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Recommendations_AppUsers_VolunteerId",
                table: "Recommendations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEvents_AppUsers_UserId",
                table: "UserEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_AppUsers_VolunteerId",
                table: "UserRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerInterests_AppUsers_UserId",
                table: "VolunteerInterests");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MyTaskID = table.Column<int>(type: "int", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.ID);
                    table.ForeignKey(
                        name: "FK_User_MyTasks_MyTaskID",
                        column: x => x.MyTaskID,
                        principalTable: "MyTasks",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_MyTaskID",
                table: "User",
                column: "MyTaskID");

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
    }
}
