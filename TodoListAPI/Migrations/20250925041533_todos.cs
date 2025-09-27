using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoListAPI.Migrations
{
    /// <inheritdoc />
    public partial class todos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ToDoLists",
                columns: new[] { "Id", "Date", "Task1", "Task2", "Task3" },
                values: new object[,]
                {
                    { new Guid("27b5414a-7823-4c60-9cc7-e6ab8cbef265"), "25/06/25", "Buy books", "watch motivational videos", "Save money" },
                    { new Guid("630e0e92-bea7-44b8-bcde-069a816e2f77"), "30/09/25", "subscribe", "Resign", "Save money" },
                    { new Guid("e7176fa7-4489-470d-96e4-6d7e75fa2a11"), "22/05/25", "wash cloth", "finish up todo list application", "Save money" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ToDoLists",
                keyColumn: "Id",
                keyValue: new Guid("27b5414a-7823-4c60-9cc7-e6ab8cbef265"));

            migrationBuilder.DeleteData(
                table: "ToDoLists",
                keyColumn: "Id",
                keyValue: new Guid("630e0e92-bea7-44b8-bcde-069a816e2f77"));

            migrationBuilder.DeleteData(
                table: "ToDoLists",
                keyColumn: "Id",
                keyValue: new Guid("e7176fa7-4489-470d-96e4-6d7e75fa2a11"));
        }
    }
}
