using AutoMapper;
using ToDoAPI.DTOs;
using ToDoAPI.Models;

namespace ToDoAPI.Mappings
{
    public class TaskProfile : Profile 
    {
        public TaskProfile()
        {
            CreateMap<TaskItem,TaskResponseDto>();
            CreateMap<CreateTaskDto,TaskItem>();
            CreateMap<UpdateTaskDto,TaskItem>();
        }
    }
}
