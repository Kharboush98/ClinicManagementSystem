using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddedDoctorCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Doctor_YearsOfExperience",
                table: "Doctors",
                sql: "YearsOfExperience >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Email",
                table: "Doctors",
                sql: "Email Like '_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Phone",
                table: "Doctors",
                sql: "Len(Phone) = 11 And (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Doctor_YearsOfExperience",
                table: "Doctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Email",
                table: "Doctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Phone",
                table: "Doctors");
        }
    }
}
