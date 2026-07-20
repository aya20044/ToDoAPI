using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoAPI.Data;
using ToDoAPI.DTOs;
using ToDoAPI.Models;

namespace ToDoAPI.Controllers
{
    [Route("api/[controller]")] //naming convention 
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public TasksController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetAll()
        {
            var tasks = await _context.Tasks.ToListAsync();
            var response = _mapper.Map<List<TaskResponseDto>>(tasks);
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetById(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();
            var response = _mapper.Map<TaskResponseDto>(task);
            return Ok(response);
        }
        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> Add([FromBody] CreateTaskDto dto)
        {
            var item = _mapper.Map<TaskItem>(dto);
            await _context.Tasks.AddAsync(item);
            await _context.SaveChangesAsync();
            var response = _mapper.Map<TaskResponseDto>(item);
            return Ok(response);

        }
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskResponseDto>> Edit(int id,[FromBody] UpdateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();
            _mapper.Map(dto, task);
            await _context.SaveChangesAsync();
            var response = _mapper.Map<TaskResponseDto>(task);
            return Ok(response);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete (int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
