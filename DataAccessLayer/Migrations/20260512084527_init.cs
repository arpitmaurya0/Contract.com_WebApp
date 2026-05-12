using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployeeDetails",
                columns: table => new
                {
                    Employee_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Employee_Full_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Join_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Employee_Experience = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Employee_Career_Level = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Employee_Skill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Off_Shore_Start_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Off_Shore_End_Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeDetails", x => x.Employee_ID);
                });

            migrationBuilder.CreateTable(
                name: "UserDetails",
                columns: table => new
                {
                    User_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    User_First_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Last_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_EmailId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetails", x => x.User_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeDetails");

            migrationBuilder.DropTable(
                name: "UserDetails");
        }
    }
}
