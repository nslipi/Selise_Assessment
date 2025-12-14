namespace TaskManagement.API.Application.Handlers
{
    using MediatR;
    using Microsoft.EntityFrameworkCore;
    using TaskManagement.API.Application.Commands;
    using TaskManagement.API.Application.Queries;
    using TaskManagement.API.Domain.Entities;
    using TaskManagement.API.Domain.Enums;
    using TaskManagement.API.Domain.Events;
    using TaskManagement.API.Infrastructure.Data;
    using TaskManagement.API.Infrastructure.Messaging;

    public class TaskHandlers :
        IRequestHandler<CreateTaskCommand, int>,
        IRequestHandler<UpdateTaskCommand>,
        IRequestHandler<UpdateTaskStatusCommand>,
        IRequestHandler<GetAllTasksQuery, List<TaskItem>>,
        IRequestHandler<GetTaskByIdQuery, TaskItem?>
    {
        private readonly AppDbContext _context;
        private readonly RabbitMqPublisher _publisher;
      

        public TaskHandlers(AppDbContext context, RabbitMqPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        // MANAGER → CREATE TASK
       

        public async Task<int> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                AssignedToUserId = request.AssignedToUserId,
                CreatedByUserId = request.CreatedByUserId,
                TeamId = request.TeamId,
                DueDate = request.DueDate
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync(cancellationToken);

            // Publish event
            _publisher.PublishTaskEvent(new TaskEvent
            {
                TaskId = task.Id,
                EventType = "Created",
                EventTime = DateTime.UtcNow
            });

            return task.Id;
        }

        // MANAGER → UPDATE TASK (NOT STATUS)
        public async Task Handle(UpdateTaskCommand request, CancellationToken ct)
        {
            var task = await _context.Tasks.FindAsync(request.Id);
            if (task == null) return;

            task.Title = request.Title;
            task.Description = request.Description;
            task.DueDate = request.DueDate;

            await _context.SaveChangesAsync(ct);
        }

        // EMPLOYEE → UPDATE STATUS ONLY
        public async Task Handle(UpdateTaskStatusCommand request, CancellationToken ct)
        {
            var task = await _context.Tasks.FindAsync(request.TaskId);
            if (task == null) return;

            task.Status = request.Status;

            _context.Notifications.Add(new Notification
            {
                Message = $"Task #{task.Id} marked as {task.Status}",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);
        }

        // GET ALL TASKS
        public async Task<List<TaskItem>> Handle(GetAllTasksQuery request, CancellationToken ct)
        {
            return await _context.Tasks.ToListAsync(ct);
        }

        // GET TASK BY ID
        public async Task<TaskItem?> Handle(GetTaskByIdQuery request, CancellationToken ct)
        {
            return await _context.Tasks.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        }
    }

}
