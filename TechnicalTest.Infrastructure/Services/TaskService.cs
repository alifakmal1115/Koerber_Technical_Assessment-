using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TaskItem>> GetTasksAsync(TaskFilter filter, CancellationToken cancellationToken = default)
    {
        IQueryable<TaskItem> query = _db.Tasks.AsNoTracking().OrderByDescending(t => t.CreatedAt);
        query = filter switch
        {
            TaskFilter.Completed => query.Where(t => t.IsCompleted),
            TaskFilter.Pending => query.Where(t => !t.IsCompleted),
            _ => query
        };
        var list = await query.ToListAsync(cancellationToken);
        return list;
    }

    public async Task<TaskItem> AddTaskAsync(string title, string? description, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));

        var item = new TaskItem
        {
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
        _db.Tasks.Add(item);
        await _db.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<TaskItem?> ToggleCompleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity is null)
            return null;
        entity.IsCompleted = !entity.IsCompleted;
        await _db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<TaskItem?> UpdateTitleAsync(int id, string title, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity is null)
            return null;
        entity.Title = title.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id, string title, string? description, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required", nameof(title));
        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity is null)
            return null;
        entity.Title = title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> DeleteTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity is null)
            return false;
        _db.Tasks.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
