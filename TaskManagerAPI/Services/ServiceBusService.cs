using Microsoft.Extensions.Logging;

namespace TaskManagerAPI.Services
{
    public class ServiceBusService
    {
        private readonly ILogger<ServiceBusService> _logger;
        
        public ServiceBusService(ILogger<ServiceBusService> logger)
        {
            _logger = logger;
        }
        
        public Task SendTaskCreatedEventAsync(int taskId, string taskTitle)
        {
            // For local development, we'll just log the event
            _logger.LogInformation($"[SIMULADO Service Bus] Evento: Tarea creada - ID: {taskId}, Título: {taskTitle}");
            return Task.CompletedTask;
        }
        
        public Task SendTaskStatusChangedEventAsync(int taskId, bool isCompleted)
        {
            // For local development, we'll just log the event
            _logger.LogInformation($"[SIMULADO Service Bus] Evento: Estado cambiado - ID: {taskId}, Completada: {isCompleted}");
            return Task.CompletedTask;
        }
    }
}
