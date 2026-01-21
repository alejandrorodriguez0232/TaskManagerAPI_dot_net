using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Functions
{
    public class TasksFunctions
    {
        private readonly ITaskService _taskService;
        private readonly ILogger<TasksFunctions> _logger;
        private readonly ServiceBusService _serviceBusService;

        public TasksFunctions(ITaskService taskService, ILogger<TasksFunctions> logger, ServiceBusService serviceBusService)
        {
            _taskService = taskService;
            _logger = logger;
            _serviceBusService = serviceBusService;
        }

        [Function("GetAllTasks")]
        public async Task<HttpResponseData> GetAllTasks(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "tasks")] HttpRequestData req)
        {
            _logger.LogInformation("GetAllTasks function processed a request.");
            
            var tasks = await _taskService.GetAllTasksAsync();
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(tasks);
            return response;
        }

        [Function("GetTaskById")]
        public async Task<HttpResponseData> GetTaskById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "tasks/{id}")] HttpRequestData req,
            int id)
        {
            _logger.LogInformation($"GetTaskById function processed a request for ID: {id}");
            
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            }
            
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(task);
            return response;
        }

        [Function("CreateTask")]
        public async Task<HttpResponseData> CreateTask(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "tasks")] HttpRequestData req)
        {
            _logger.LogInformation("CreateTask function processed a request.");
            
            var request = await req.ReadFromJsonAsync<TaskRequest>();
            if (request == null)
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid task data");
                return badResponse;
            }
            
            var task = await _taskService.CreateTaskAsync(request);
            
            // Notify via Service Bus (simulated in local)
            await _serviceBusService.SendTaskCreatedEventAsync(task.Id, task.Title);
            
            var response = req.CreateResponse(System.Net.HttpStatusCode.Created);
            await response.WriteAsJsonAsync(task);
            return response;
        }

        [Function("UpdateTask")]
        public async Task<HttpResponseData> UpdateTask(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "tasks/{id}")] HttpRequestData req,
            int id)
        {
            _logger.LogInformation($"UpdateTask function processed a request for ID: {id}");
            
            var request = await req.ReadFromJsonAsync<TaskRequest>();
            if (request == null)
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid task data");
                return badResponse;
            }
            
            var task = await _taskService.UpdateTaskAsync(id, request);
            if (task == null)
            {
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            }
            
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(task);
            return response;
        }

        [Function("DeleteTask")]
        public async Task<HttpResponseData> DeleteTask(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "tasks/{id}")] HttpRequestData req,
            int id)
        {
            _logger.LogInformation($"DeleteTask function processed a request for ID: {id}");
            
            var result = await _taskService.DeleteTaskAsync(id);
            if (!result)
            {
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            }
            
            return req.CreateResponse(System.Net.HttpStatusCode.NoContent);
        }

        [Function("ToggleTaskCompletion")]
        public async Task<HttpResponseData> ToggleTaskCompletion(
            [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "tasks/{id}/toggle")] HttpRequestData req,
            int id)
        {
            _logger.LogInformation($"ToggleTaskCompletion function processed a request for ID: {id}");
            
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            }
            
            var result = await _taskService.ToggleTaskCompletionAsync(id);
            if (!result)
            {
                return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            }
            
            // Get the updated task to send in the response
            var updatedTask = await _taskService.GetTaskByIdAsync(id);
            
            // Notify via Service Bus (simulated in local)
            if (updatedTask != null)
            {
                await _serviceBusService.SendTaskStatusChangedEventAsync(updatedTask.Id, updatedTask.IsCompleted);
                
                var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
                await response.WriteAsJsonAsync(updatedTask);
                return response;
            }
            
            return req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
        }
    }
}
