using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AcademicRegistry.Migrations
{
	/// <inheritdoc />
	public partial class InitialCreate : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AlterDatabase()
				.Annotation("MySql:CharSet", "utf8mb4");

			migrationBuilder.CreateTable(
				name: "Professors",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
					Name = table.Column<string>(type: "varchar(255)", nullable: false)
						.Annotation("MySql:CharSet", "utf8mb4")
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Professors", x => x.Id);
				})
				.Annotation("MySql:CharSet", "utf8mb4");

			migrationBuilder.CreateTable(
				name: "Students",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
					Name = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
						.Annotation("MySql:CharSet", "utf8mb4"),
					Email = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
						.Annotation("MySql:CharSet", "utf8mb4"),
					CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
					UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Students", x => x.Id);
				})
				.Annotation("MySql:CharSet", "utf8mb4");

			migrationBuilder.CreateTable(
				name: "Subjects",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
					Name = table.Column<string>(type: "varchar(255)", nullable: false)
						.Annotation("MySql:CharSet", "utf8mb4"),
					Credits = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
					ProfessorId = table.Column<int>(type: "int", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Subjects", x => x.Id);
					table.ForeignKey(
						name: "FK_Subjects_Professors_ProfessorId",
						column: x => x.ProfessorId,
						principalTable: "Professors",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
				})
				.Annotation("MySql:CharSet", "utf8mb4");

			migrationBuilder.CreateTable(
				name: "Enrollments",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
					StudentId = table.Column<int>(type: "int", nullable: false),
					SubjectId = table.Column<int>(type: "int", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Enrollments", x => x.Id);
					table.ForeignKey(
						name: "FK_Enrollments_Students_StudentId",
						column: x => x.StudentId,
						principalTable: "Students",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
					table.ForeignKey(
						name: "FK_Enrollments_Subjects_SubjectId",
						column: x => x.SubjectId,
						principalTable: "Subjects",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
				})
				.Annotation("MySql:CharSet", "utf8mb4");

			migrationBuilder.InsertData(
				table: "Professors",
				columns: new[] { "Id", "Name" },
				values: new object[,]
				{
					{ 1, "Prof. Gomez" },
					{ 2, "Prof. Lopez" },
					{ 3, "Prof. Smith" },
					{ 4, "Prof. Chen" },
					{ 5, "Prof. Alvarez" }
				});

			migrationBuilder.InsertData(
				table: "Subjects",
				columns: new[] { "Id", "Credits", "Name", "ProfessorId" },
				values: new object[,]
				{
					{ 1, 3, "Matemáticas I", 1 },
					{ 2, 3, "Programación I", 1 },
					{ 3, 3, "Física I", 2 },
					{ 4, 3, "Química I", 2 },
					{ 5, 3, "Historia Universal", 3 },
					{ 6, 3, "Inglés Técnico", 3 },
					{ 7, 3, "Bases de Datos", 4 },
					{ 8, 3, "Algoritmos", 4 },
					{ 9, 3, "Estadística", 5 },
					{ 10, 3, "Redes I", 5 }
				});

			migrationBuilder.CreateIndex(
				name: "IX_Enrollments_StudentId_SubjectId",
				table: "Enrollments",
				columns: new[] { "StudentId", "SubjectId" },
				unique: true);

			migrationBuilder.CreateIndex(
				name: "IX_Enrollments_SubjectId",
				table: "Enrollments",
				column: "SubjectId");

			migrationBuilder.CreateIndex(
				name: "IX_Professors_Name",
				table: "Professors",
				column: "Name",
				unique: true);

			migrationBuilder.CreateIndex(
				name: "IX_Students_Email",
				table: "Students",
				column: "Email",
				unique: true);

			migrationBuilder.CreateIndex(
				name: "IX_Subjects_Name",
				table: "Subjects",
				column: "Name",
				unique: true);

			migrationBuilder.CreateIndex(
				name: "IX_Subjects_ProfessorId",
				table: "Subjects",
				column: "ProfessorId");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "Enrollments");

			migrationBuilder.DropTable(
				name: "Students");

			migrationBuilder.DropTable(
				name: "Subjects");

			migrationBuilder.DropTable(
				name: "Professors");
		}
	}
}
