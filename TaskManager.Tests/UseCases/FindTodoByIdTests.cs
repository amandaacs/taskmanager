using Moq;
using TaskManager.Application.Interfaces;
using TaskManager.Application.UseCases;
using TaskManager.Domain.Entities;

namespace TaskManager.Tests
{
    public class FindTodoByIdTests
    {
        [Fact]
        public async Task Return_Todo_When_Found()
        {
            var mockRepo = new Mock<ITodoRepository>();
            var todo = new Todo {
                Title = "Tarefa teste",
                ExpirationDate = DateTime.UtcNow.AddDays(1)
            };
            todo.Id = 1;

            mockRepo.Setup(t => t.GetByIdAsync(1)).ReturnsAsync(todo);
            var useCase = new FindTodoById(mockRepo.Object);

            var result = await useCase.ExecuteAsync(1);

            Assert.Equal(1, result.Id);
            Assert.Equal("Tarefa teste", result.Title);
        }

        [Fact]
        public async Task Throw_When_Todo_Not_Found()
        {
            var mockRepo = new Mock<ITodoRepository>();
            mockRepo.Setup(t => t.GetByIdAsync(1)).ReturnsAsync((Todo)null);

            var useCase = new FindTodoById(mockRepo.Object);

            await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(1));
        }

    }
}
