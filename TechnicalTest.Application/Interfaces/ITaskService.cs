using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.Interfaces;

public enum TaskFilter
{
    All,
    Completed,
    Pending
}

public interface ITaskService
{
    Task<IReadOnlyList<TaskItem>> GetTasksAsync(TaskFilter filter, CancellationToken cancellationToken = default);
    Task<TaskItem> AddTaskAsync(string title, string? description, CancellationToken cancellationToken = default);
    Task<TaskItem?> ToggleCompleteAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskItem?> UpdateTitleAsync(int id, string title, CancellationToken cancellationToken = default);
    Task<TaskItem?> UpdateTaskAsync(int id, string title, string? description, CancellationToken cancellationToken = default);
    Task<bool> DeleteTaskAsync(int id, CancellationToken cancellationToken = default);
}
