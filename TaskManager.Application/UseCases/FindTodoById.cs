using System;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.UseCases;

public class FindTodoById
{
    private readonly ITodoRepository _todoRepository;
    public FindTodoById(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<TodoResponse> ExecuteAsync(int id)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null)
        {
            throw new KeyNotFoundException("Tarefa não encontrada!");
        }
        return new TodoResponse
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            ExpirationDate = todo.ExpirationDate,
            Status = todo.Status,
            CompletedDate = todo.CompletedDate
        };
    }
}
