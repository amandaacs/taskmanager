using Moq;
using TaskManager.Application.Interfaces;
using TaskManager.Application.UseCases;
using TaskManager.Domain.Entities;

namespace TaskManager.Tests
{
    public class DeleteTodoTests
    {
        [Fact]
        public async Task Delete_Todo_When_It_Exists()
        {
            var mockRepo = new Mock<ITodoRepository>();
            var todo = new Todo
            {
               Title = "Tarefa teste",
               ExpirationDate =  DateTime.UtcNow.AddDays(1)
            };
            todo.Id = 1;

            mockRepo.Setup(t => t.GetByIdAsync(1)).ReturnsAsync(todo);
            var useCase = new DeleteTodo(mockRepo.Object);

            await useCase.ExecuteAsync(1);

            mockRepo.Verify(t => t.DeleteTodoAsync(1), Times.Once);
        }

        [Fact]
        public async Task Throw_When_Todo_Not_Found()
        {
            var mockRepo = new Mock<ITodoRepository>();
            mockRepo.Setup(t => t.GetByIdAsync(1)).ReturnsAsync((Todo)null);

            var useCase = new DeleteTodo(mockRepo.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.ExecuteAsync(1));
        }

    }
}
