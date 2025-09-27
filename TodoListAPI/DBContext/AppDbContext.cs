using Microsoft.EntityFrameworkCore;
using TodoListAPI.Model.Domain;

namespace TodoListAPI.DBContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        //DbSet
        public DbSet<TodoListDB> ToDoLists {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var todo = new List<TodoListDB>()
            {
                new TodoListDB
                {
                    Id = Guid.NewGuid(),
                    Date= "22/05/25",
                    Task1= "wash cloth",
                    Task2= "finish up todo list application",
                    Task3 = "Save money"
                },
                new TodoListDB
                {
                    Id = Guid.NewGuid(),
                    Date= "25/06/25",
                    Task1= "Buy books",
                    Task2= "watch motivational videos",
                    Task3 = "Save money"
                },
                new TodoListDB
                {
                    Id = Guid.NewGuid(),
                    Date= "30/09/25",
                    Task1= "subscribe",
                    Task2= "Resign",
                    Task3 = "Save money"
                }
        };
            modelBuilder.Entity<TodoListDB>().HasData(todo);
            }
        



    }
}
