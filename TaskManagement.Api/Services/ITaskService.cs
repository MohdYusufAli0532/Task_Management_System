using TaskManagement.Api.DTOs;

namespace TaskManagement.Api.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItemDto>> GetAllTasksAsync();
        Task<TaskItemDto?> GetTaskByIdAsync(int id);
        Task<TaskItemDto> CreateTaskAsync(CreateTaskDto createDto);
        Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskDto updateDto);
        Task<bool> DeleteTaskAsync(int id);
    }
}
