
namespace TodoListAPI.Model.DTO
{
    public class CreateToDoDto
    {
        

        public string Date { get; set; }

        public string Task1 { get; set; }

        public string Task2 { get; set; }

        public string Task3 { get; set; }
        public Guid Id { get; internal set; }
    }
}
