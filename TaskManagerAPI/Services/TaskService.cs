using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TaskService> _logger;
        
        public TaskService(AppDbContext context, ILogger<TaskService> logger)
        {
            _context = context;
            _logger = logger;
        }
        
        public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync()
        {
            _logger.LogInformation("Obteniendo todas las tareas");
            
            var tasks = await _context.Tasks
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            
            return tasks.Select(MapToResponse);
        }
        
        public async Task<TaskResponse?> GetTaskByIdAsync(int id)
        {
            _logger.LogInformation($"Obteniendo tarea con ID: {id}");
            
            var task = await _context.Tasks.FindAsync(id);
            return task != null ? MapToResponse(task) : null;
        }
        
        public async Task<TaskResponse> CreateTaskAsync(TaskRequest request)
        {
            _logger.LogInformation($"Creando nueva tarea: {request.Title}");
            
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Priority = ValidatePriority(request.Priority),
                CreatedAt = DateTime.UtcNow
            };
            
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation($"Tarea creada con ID: {task.Id}");
            
            return MapToResponse(task);
        }
        
        public async Task<TaskResponse?> UpdateTaskAsync(int id, TaskRequest request)
        {
            _logger.LogInformation($"Actualizando tarea con ID: {id}");
            
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                _logger.LogWarning($"Tarea con ID {id} no encontrada");
                return null;
            }
            
            task.Title = request.Title;
            task.Description = request.Description;
            task.Priority = ValidatePriority(request.Priority);
            task.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            
            return MapToResponse(task);
        }
        
        public async Task<bool> DeleteTaskAsync(int id)
        {
            _logger.LogInformation($"Eliminando tarea con ID: {id}");
            
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                _logger.LogWarning($"Tarea con ID {id} no encontrada para eliminar");
                return false;
            }
            
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            
            return true;
        }
        
        public async Task<bool> ToggleTaskCompletionAsync(int id)
        {
            _logger.LogInformation($"Cambiando estado de tarea con ID: {id}");
            
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                _logger.LogWarning($"Tarea con ID {id} no encontrada");
                return false;
            }
            
            task.IsCompleted = !task.IsCompleted;
            task.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            
            return true;
        }
        
        private static TaskResponse MapToResponse(TaskItem task)
        {
            return new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                Priority = task.Priority,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
        
        private static string ValidatePriority(string priority)
        {
            var validPriorities = new[] { "Low", "Medium", "High" };
            return validPriorities.Contains(priority, StringComparer.OrdinalIgnoreCase) 
                ? char.ToUpper(priority[0]) + priority[1..].ToLower() 
                : "Medium";
        }
    }
}
