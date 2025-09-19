using Moq;
using TaskManager.Application.Interfaces;
using TaskManager.Application.UseCases;
using TaskManager.Domain.Entities;

namespace TaskManager.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task Return_All_Todos()
        {
            var mockRepo = new Mock<ITodoRepository>();
            var todos = new List<Todo>
        {
            new Todo{
                Title = "Tarefa teste 1", 
                ExpirationDate =  DateTime.UtcNow.AddDays(1) 
            },
            new Todo{
                Title = "Tarefa teste 2",
                ExpirationDate =  DateTime.UtcNow.AddDays(1)
            },

        };

            mockRepo.Setup(t => t.GetAllTodosAsync()).ReturnsAsync(todos);
            var useCase = new ListTodos(mockRepo.Object);

            var result = await useCase.ExecuteAsync();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, r => r.Title == "Tarefa teste 1");
            Assert.Contains(result, r => r.Title == "Tarefa teste 2");

        }
    }
}
