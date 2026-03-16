using AutoMapper;
using TodoListApp.Identity.DataAccess.Repositories;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Services.DatabaseServices;

/// <summary>
/// Service for database operations related to to-do tasks.
/// </summary>
public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly ITodoTaskRepository taskRepository;
    private readonly ITodoListRepository listRepository;
    private readonly ITagRepository tagRepository;
    private readonly ICommentRepository commentRepository;
    private readonly IAuthRepository authRepository;
    private readonly IMapper mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskDatabaseService"/> class.
    /// </summary>
    /// <param name="taskRepository">The task repository.</param>
    /// <param name="todoListRepository">The to-do list repository.</param>
    /// <param name="tagRepository">The tag repository.</param>
    /// <param name="commentRepository">The comment repository.</param>
    /// <param name="authRepository">The authentication repository.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public TodoTaskDatabaseService(
        ITodoTaskRepository taskRepository,
        ITodoListRepository todoListRepository,
        ITagRepository tagRepository,
        ICommentRepository commentRepository,
        IAuthRepository authRepository,
        IMapper mapper)
    {
        this.taskRepository = taskRepository;
        this.listRepository = todoListRepository;
        this.tagRepository = tagRepository;
        this.commentRepository = commentRepository;
        this.authRepository = authRepository;
        this.mapper = mapper;
    }

    /// <inheritdoc/>
    public Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(taskDto);

        return AddInternalAsync();

        async Task<TodoTaskModel> AddInternalAsync()
        {
            var todoList = await this.listRepository.GetByIdAsync(todoListId);

            if (todoList == null)
            {
                throw new KeyNotFoundException($"TodoList with id {todoListId} not found");
            }

            ValidateEditPermissions(todoList, currentUserId);

            var entity = this.mapper.Map<TodoTaskEntity>(taskDto);
            entity.TodoListId = todoListId;
            entity.Status = TaskStatus.Active;
            entity.CreatedDate = DateTime.UtcNow;

            var modelAssignedUser = (taskDto as TodoTaskModel)?.AssignedToUserId;
            if (!string.IsNullOrWhiteSpace(modelAssignedUser))
            {
                var user = await this.authRepository.FindUserByEmailAsync(modelAssignedUser);
                if (user != null)
                {
                    entity.AssignedToUserId = user.Id;
                }
            }
            else
            {
                entity.AssignedToUserId = todoList.OwnerId;
            }

            await this.taskRepository.AddAsync(entity);
            await this.taskRepository.SaveChangesAsync();

            var model = this.mapper.Map<TodoTaskModel>(entity);
            model.CanEdit = true;

            if (!string.IsNullOrEmpty(entity.AssignedToUserId))
            {
                var assignedUser = await this.authRepository.FindUserByIdAsync(entity.AssignedToUserId);
                model.AssignedToUserId = assignedUser?.Email;
            }

            return model;
        }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId, PaginationParameters parameters, string currentUserId)
    {
        var todoTasks = await this.taskRepository.GetAllByTodoListIdAsync(todoListId, parameters);
        var models = this.mapper.Map<List<TodoTaskModel>>(todoTasks);

        var todoList = await this.listRepository.GetByIdAsync(todoListId);
        bool canEdit = HasEditPermissions(todoList, currentUserId);

        foreach (var model in models)
        {
            model.CanEdit = canEdit;

            if (!string.IsNullOrEmpty(model.AssignedToUserId))
            {
                var user = await this.authRepository.FindUserByIdAsync(model.AssignedToUserId);
                model.AssignedToUserId = user?.Email ?? model.AssignedToUserId;
            }
        }

        return models;
    }

    /// <inheritdoc/>
    public async Task<TodoTaskModel?> GetByIdAsync(int id, string currentUserId)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        var model = this.mapper.Map<TodoTaskModel>(entity);
        model.CanEdit = HasEditPermissions(entity.TodoList, currentUserId);

        if (!string.IsNullOrEmpty(entity.AssignedToUserId))
        {
            var user = await this.authRepository.FindUserByIdAsync(entity.AssignedToUserId);
            model.AssignedToUserId = user?.Email ?? entity.AssignedToUserId;
        }

        foreach (var comment in model.Comments.Where(c => !string.IsNullOrEmpty(c.UserId)))
        {
            var author = await this.authRepository.FindUserByIdAsync(comment.UserId);
            comment.AuthorEmail = author?.Email ?? string.Empty;
        }

        return model;
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id, string currentUserId)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        ValidateEditPermissions(entity.TodoList, currentUserId);

        this.taskRepository.Delete(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public Task UpdateAsync(int id, TodoTask taskDto, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(taskDto);

        return UpdateInternalAsync();

        async Task UpdateInternalAsync()
        {
            var entity = await this.taskRepository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"TodoTask with id {id} not found");
            }

            ValidateEditPermissions(entity.TodoList, currentUserId);

            this.mapper.Map(taskDto, entity);

            var modelAssignedUser = taskDto.AssignedToUserId;
            if (!string.IsNullOrWhiteSpace(modelAssignedUser))
            {
                if (modelAssignedUser.Contains('@', StringComparison.OrdinalIgnoreCase))
                {
                    var user = await this.authRepository.FindUserByEmailAsync(modelAssignedUser);
                    if (user != null)
                    {
                        entity.AssignedToUserId = user.Id;
                    }
                }
            }
            else
            {
                entity.AssignedToUserId = entity.TodoList.OwnerId;
            }

            this.taskRepository.Update(entity);
            await this.taskRepository.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task ChangeStatusAsync(int id, TaskStatus newStatus, string currentUserId)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        ValidateEditPermissions(entity.TodoList, currentUserId);

        entity.Status = newStatus;
        this.taskRepository.Update(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(
        string userId,
        PaginationParameters parameters,
        TaskStatus? statusFilter = null,
        TaskSortOption? sortBy = null)
    {
        var todoTasks = await this.taskRepository.GetAssignedTasksAsync(userId, statusFilter, sortBy, parameters);

        var models = this.mapper.Map<List<TodoTaskModel>>(todoTasks);
        var entitiesList = todoTasks.ToList();

        for (int i = 0; i < models.Count; i++)
        {
            models[i].CanEdit = HasEditPermissions(entitiesList[i].TodoList, userId);

            if (!string.IsNullOrEmpty(models[i].AssignedToUserId))
            {
                var user = await this.authRepository.FindUserByIdAsync(models[i].AssignedToUserId!);
                models[i].AssignedToUserId = user?.Email ?? models[i].AssignedToUserId;
            }
        }

        return models;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TodoTaskModel>> SearchTasksAsync(string userId, TaskSearchParameters parameters)
    {
        var tasks = await this.taskRepository.SearchTasksAsync(userId, parameters);

        var models = this.mapper.Map<List<TodoTaskModel>>(tasks);
        var entitiesList = tasks.ToList();

        for (int i = 0; i < models.Count; i++)
        {
            models[i].CanEdit = HasEditPermissions(entitiesList[i].TodoList, userId);

            if (!string.IsNullOrEmpty(models[i].AssignedToUserId))
            {
                var user = await this.authRepository.FindUserByIdAsync(models[i].AssignedToUserId!);
                models[i].AssignedToUserId = user?.Email ?? models[i].AssignedToUserId;
            }
        }

        return models;
    }

    /// <inheritdoc/>
    public async Task AddTagToTaskAsync(int taskId, string tagName, string currentUserId)
    {
        var task = await this.taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
        }

        ValidateEditPermissions(task.TodoList, currentUserId);

        var tag = await this.tagRepository.GetByNameAsync(tagName);

        if (tag == null)
        {
            tag = new TagEntity { Name = tagName, CreatorId = currentUserId };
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

    /// <inheritdoc/>
    public async Task RemoveTagFromTaskAsync(int taskId, int tagId, string currentUserId)
    {
        var task = await this.taskRepository.GetByIdAsync(taskId);

        if (task == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
        }

        ValidateEditPermissions(task.TodoList, currentUserId);

        var tagToRemove = task.Tags.FirstOrDefault(t => t.Id == tagId);
        if (tagToRemove != null)
        {
            task.Tags.Remove(tagToRemove);
            this.taskRepository.Update(task);
            await this.taskRepository.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public Task<CommentModel> AddCommentToTaskAsync(int taskId, Comment commentDto, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        return AddCommentInternalAsync();

        async Task<CommentModel> AddCommentInternalAsync()
        {
            var task = await this.taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
            }

            ValidateEditPermissions(task.TodoList, currentUserId);

            var commentEntity = this.mapper.Map<CommentEntity>(commentDto);
            commentEntity.TodoTaskEntityId = taskId;
            commentEntity.CreatedAt = DateTime.UtcNow;
            commentEntity.UserId = currentUserId;

            await this.commentRepository.AddAsync(commentEntity);
            await this.commentRepository.SaveChangesAsync();

            return this.mapper.Map<CommentModel>(commentEntity);
        }
    }

    /// <inheritdoc/>
    public Task<CommentModel> UpdateCommentAsync(int taskId, int commentId, Comment commentDto, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        return UpdateCommentInternalAsync();

        async Task<CommentModel> UpdateCommentInternalAsync()
        {
            var task = await this.taskRepository.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
            }

            ValidateEditPermissions(task.TodoList, currentUserId);

            var commentEntity = await this.commentRepository.GetByIdAsync(commentId);
            if (commentEntity == null || commentEntity.TodoTaskEntityId != taskId)
            {
                throw new KeyNotFoundException($"Comment with id {commentId} for task {taskId} not found");
            }

            if (commentEntity.UserId != currentUserId)
            {
                throw new UnauthorizedAccessException("You can only modify your own comments.");
            }

            commentEntity.Text = commentDto.Text;

            this.commentRepository.Update(commentEntity);
            await this.commentRepository.SaveChangesAsync();

            return this.mapper.Map<CommentModel>(commentEntity);
        }
    }

    /// <inheritdoc/>
    public async Task RemoveCommentFromTaskAsync(int taskId, int commentId, string currentUserId)
    {
        var task = await this.taskRepository.GetByIdAsync(taskId);
        if (task == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {taskId} not found");
        }

        ValidateEditPermissions(task.TodoList, currentUserId);

        var commentEntity = await this.commentRepository.GetByIdAsync(commentId);
        if (commentEntity == null || commentEntity.TodoTaskEntityId != taskId)
        {
            throw new KeyNotFoundException($"Comment with id {commentId} for task {taskId} not found");
        }

        if (commentEntity.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You can only modify your own comments.");
        }

        this.commentRepository.Delete(commentEntity);
        await this.commentRepository.SaveChangesAsync();
    }

    private static bool HasEditPermissions(TodoListEntity? todoList, string currentUserId)
    {
        if (todoList == null)
        {
            return false;
        }

        bool isOwner = todoList.OwnerId == currentUserId;
        bool isEditor = todoList.Collaborators.Any(c => c.UserId == currentUserId && c.Role == CollaboratorRoles.Editor);

        return isOwner || isEditor;
    }

    private static void ValidateEditPermissions(TodoListEntity? todoList, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        bool isOwner = todoList.OwnerId == currentUserId;
        bool isEditor = todoList.Collaborators.Any(c => c.UserId == currentUserId && c.Role == CollaboratorRoles.Editor);

        if (!isOwner && !isEditor)
        {
            throw new UnauthorizedAccessException("You are a Viewer. You do not have permission to modify this list or its tasks.");
        }
    }
}
