using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Services.DatabaseServices;

public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly ITodoTaskRepository taskRepository;
    private readonly ITodoListRepository listRepository;
    private readonly ITagRepository tagRepository;
    private readonly ICommentRepository commentRepository;
    private readonly IMapper mapper;

    public TodoTaskDatabaseService(ITodoTaskRepository taskRepository, ITodoListRepository todoListRepository, ITagRepository tagRepository, ICommentRepository commentRepository, IMapper mapper)
    {
        this.taskRepository = taskRepository;
        this.listRepository = todoListRepository;
        this.tagRepository = tagRepository;
        this.commentRepository = commentRepository;
        this.mapper = mapper;
    }

    public async Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(taskDto);

        var todoList = await this.listRepository.GetByIdAsync(todoListId);

        if (todoList == null)
        {
            throw new KeyNotFoundException($"TodoList with id {todoListId} not found");
        }

        var entity = this.mapper.Map<TodoTaskEntity>(taskDto);
        entity.TodoListId = todoListId;
        entity.Status = TaskStatus.Active;
        entity.AssignedToUserId = currentUserId;
        entity.CreatedDate = DateTime.UtcNow;

        await this.taskRepository.AddAsync(entity);
        await this.taskRepository.SaveChangesAsync();

        return this.mapper.Map<TodoTaskModel>(entity);
    }

    public async Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId, PaginationParameters parameters)
    {
        var todoTasks = await this.taskRepository.GetAllByTodoListIdAsync(todoListId, parameters);
        return this.mapper.Map<IEnumerable<TodoTaskModel>>(todoTasks);
    }

    public async Task<TodoTaskModel?> GetByIdAsync(int id)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);
        return this.mapper.Map<TodoTaskModel>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        this.taskRepository.Delete(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, TodoTask taskDto)
    {
        ArgumentNullException.ThrowIfNull(taskDto);

        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        this.mapper.Map(taskDto, entity);
        this.taskRepository.Update(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int id, TaskStatus newStatus)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        entity.Status = newStatus;
        this.taskRepository.Update(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(
        string userId,
        PaginationParameters parameters,
        TaskStatus? statusFilter = null,
        TaskSortOption? sortBy = null)
    {
        var todoTasks = await this.taskRepository.GetAssignedTasksAsync(
            userId,
            statusFilter,
            sortBy,
            parameters);
        return this.mapper.Map<IEnumerable<TodoTaskModel>>(todoTasks);
    }

    public async Task<IEnumerable<TodoTaskModel>> SearchTasksAsync(string userId, TaskSearchParameters parameters)
    {
        var tasks = await this.taskRepository.SearchTasksAsync(userId, parameters);
        return this.mapper.Map<IEnumerable<TodoTaskModel>>(tasks);
    }

    public async Task AddTagToTaskAsync(int taskId, string tagName)
    {
        var task = await this.taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
        }

        var tag = await this.tagRepository.GetByNameAsync(tagName);

        if (tag == null)
        {
            tag = new TagEntity { Name = tagName };
            await this.tagRepository.AddAsync(tag);
            await this.tagRepository.SaveChangesAsync();
        }

        if (task.Tags.All(t => t.Id != tag.Id))
        {
            task.Tags.Add(tag);
            this.taskRepository.Update(task);
            await this.taskRepository.SaveChangesAsync();
        }
    }

    public async Task RemoveTagFromTaskAsync(int taskId, int tagId)
    {
        var task = await this.taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
        }

        var tagToRemove = task.Tags.FirstOrDefault(t => t.Id == tagId);
        if (tagToRemove != null)
        {
            task.Tags.Remove(tagToRemove);
            this.taskRepository.Update(task);
            await this.taskRepository.SaveChangesAsync();
        }
    }

    public async Task<CommentModel> AddCommentToTaskAsync(int taskId, Comment commentDto)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        var task = await this.taskRepository.GetByIdAsync(taskId);
        if (task == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
        }

        var commentEntity = this.mapper.Map<CommentEntity>(commentDto);
        commentEntity.TodoTaskEntityId = taskId;
        commentEntity.CreatedAt = DateTime.UtcNow;

        await this.commentRepository.AddAsync(commentEntity);
        await this.commentRepository.SaveChangesAsync();

        return this.mapper.Map<CommentModel>(commentEntity);
    }

    public async Task<CommentModel> UpdateCommentAsync(int taskId, int commentId, Comment commentDto)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        var commentEntity = await this.commentRepository.GetByIdAsync(commentId);
        if (commentEntity == null || commentEntity.TodoTaskEntityId != taskId)
        {
            throw new KeyNotFoundException($"Comment with id {commentId} for task {taskId} not found");
        }

        commentEntity.Text = commentDto.Text;

        this.commentRepository.Update(commentEntity);
        await this.commentRepository.SaveChangesAsync();

        return this.mapper.Map<CommentModel>(commentEntity);
    }

    public async Task RemoveCommentFromTaskAsync(int taskId, int commentId)
    {
        var commentEntity = await this.commentRepository.GetByIdAsync(commentId);
        if (commentEntity == null || commentEntity.TodoTaskEntityId != taskId)
        {
            throw new KeyNotFoundException($"Comment with id {commentId} for task {taskId} not found");
        }

        this.commentRepository.Delete(commentEntity);
        await this.commentRepository.SaveChangesAsync();
    }
}
