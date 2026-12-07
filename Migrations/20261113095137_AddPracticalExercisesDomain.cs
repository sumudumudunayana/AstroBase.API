using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AstroBase.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPracticalExercisesDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PracticalExercises",
                columns: table => new
                {
                    PracticalExerciseId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExerciseNumber = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Scenario = table.Column<string>(type: "text", nullable: false),
                    LearningObjective = table.Column<string>(type: "text", nullable: false),
                    InitialConditions = table.Column<string>(type: "text", nullable: false),
                    AvailableActions = table.Column<string>(type: "text", nullable: false),
                    EvaluationCriteria = table.Column<string>(type: "text", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticalExercises", x => x.PracticalExerciseId);
                    table.ForeignKey(
                        name: "FK_PracticalExercises_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "LessonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PracticalExerciseAttempts",
                columns: table => new
                {
                    PracticalExerciseAttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                    LearnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    PracticalExerciseId = table.Column<Guid>(type: "uuid", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    IsPassed = table.Column<bool>(type: "boolean", nullable: false),
                    ActionHistory = table.Column<string>(type: "text", nullable: false),
                    Feedback = table.Column<string>(type: "text", nullable: false),
                    AttemptedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticalExerciseAttempts", x => x.PracticalExerciseAttemptId);
                    table.ForeignKey(
                        name: "FK_PracticalExerciseAttempts_PracticalExercises_PracticalExerc~",
                        column: x => x.PracticalExerciseId,
                        principalTable: "PracticalExercises",
                        principalColumn: "PracticalExerciseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PracticalExerciseAttempts_LearnerId",
                table: "PracticalExerciseAttempts",
                column: "LearnerId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticalExerciseAttempts_LearnerId_PracticalExerciseId",
                table: "PracticalExerciseAttempts",
                columns: new[] { "LearnerId", "PracticalExerciseId" });

            migrationBuilder.CreateIndex(
                name: "IX_PracticalExerciseAttempts_PracticalExerciseId",
                table: "PracticalExerciseAttempts",
                column: "PracticalExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticalExercises_LessonId",
                table: "PracticalExercises",
                column: "LessonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PracticalExerciseAttempts");

            migrationBuilder.DropTable(
                name: "PracticalExercises");
        }
    }
}
