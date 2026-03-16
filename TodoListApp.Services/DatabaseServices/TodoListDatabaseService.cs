using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

/// <summary>
/// Service for database operations related to to-do lists.
/// </summary>
public class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly ITodoListRepository todoListRepository;
    private readonly IMapper mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
    /// </summary>
    /// <param name="todoListRepository">The to-do list repository.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public TodoListDatabaseService(ITodoListRepository todoListRepository,  IMapper mapper)
    {
        this.todoListRepository = todoListRepository;
        this.mapper = mapper;
    }

    /// <inheritdoc/>
    public async Task<TodoListModel> GetTodoListByIdAsync(int id, string currentUserId)
    {
        var entity = await this.todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        var model = this.mapper.Map<TodoListModel>(entity);
        model.CanEdit = HasEditPermissions(entity, currentUserId);

        return model;
    }

    /// <inheritdoc/>
    public Task<IEnumerable<TodoListModel>> GetAllAsync(string userId, PaginationParameters parameters)
    {
        if (string.IsNullOrEmpty(userId))
        {
            throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));
        }

        return GetAllInternalAsync();

        async Task<IEnumerable<TodoListModel>> GetAllInternalAsync()
        {
            var todoLists = await this.todoListRepository.GetAllByUserIdAsync(userId, parameters);
            var models = this.mapper.Map<List<TodoListModel>>(todoLists);
            var entitiesList = todoLists.ToList();

            for (int i = 0; i < models.Count; i++)
            {
                models[i].CanEdit = HasEditPermissions(entitiesList[i], userId);
            }

            return models;
        }
    }

    /// <inheritdoc/>
    public Task<TodoListModel> AddAsync(TodoList todoList, string ownerId)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        ArgumentNullException.ThrowIfNull(ownerId);

        return AddInternalAsync();

        async Task<TodoListModel> AddInternalAsync()
        {
            var entity = this.mapper.Map<TodoListEntity>(todoList);
            entity.CreatedAt = DateTime.UtcNow;
            entity.OwnerId = ownerId;

            await this.todoListRepository.AddAsync(entity);
            await this.todoListRepository.SaveChangesAsync();

            var model = this.mapper.Map<TodoListModel>(entity);
            model.CanEdit = true;

            return model;
        }
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(int id, string currentUserId)
    {
        var entity = await this.todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        ValidateOwnerPermissions(entity, currentUserId);

        this.todoListRepository.Delete(entity);
        await this.todoListRepository.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public Task UpdateAsync(int id, TodoList todoList, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return UpdateInternalAsync();

        async Task UpdateInternalAsync()
        {
            var entity = await this.todoListRepository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"TodoList with id {id} not found");
            }

            ValidateOwnerPermissions(entity, currentUserId);

            this.mapper.Map(todoList, entity);

            this.todoListRepository.Update(entity);
            await this.todoListRepository.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<CollaboratorDto>> GetCollaboratorsAsync(int listId, string currentUserId)
    {
        var entity = await this.todoListRepository.GetByIdAsync(listId);
        if (entity == null)
        {
            throw new KeyNotFoundException("List not found");
        }

        bool isOwner = entity.OwnerId == currentUserId;
        bool isCollaborator = entity.Collaborators.Any(c => c.UserId == currentUserId);

        if (!isOwner && !isCollaborator)
        {
            throw new UnauthorizedAccessException("You do not have permission to view this list's collaborators.");
        }

        var collaborators = entity.Collaborators.Select(c => new CollaboratorDto
        {
            UserId = c.UserId,
            Role = c.Role,
        }).ToList();

        return collaborators;
    }

    /// <inheritdoc/>
    public Task AddCollaboratorAsync(int listId, CollaboratorDto collaborator, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(collaborator);

        return AddCollaboratorInternalAsync();

        async Task AddCollaboratorInternalAsync()
        {
            var entity = await this.todoListRepository.GetByIdAsync(listId);
            if (entity == null)
            {
                throw new KeyNotFoundException("List not found");
            }

            ValidateOwnerPermissions(entity, currentUserId);

            var existingCollab = entity.Collaborators.FirstOrDefault(c => c.UserId == collaborator.UserId);
            if (existingCollab != null)
            {
                existingCollab.Role = collaborator.Role;
            }
            else
            {
                entity.Collaborators.Add(new TodoListCollaboratorEntity
                {
                    TodoListId = listId,
                    UserId = collaborator.UserId,
                    Role = collaborator.Role,
                });
            }

            this.todoListRepository.Update(entity);
            await this.todoListRepository.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task RemoveCollaboratorAsync(int listId, string collaboratorId, string currentUserId)
    {
        var entity = await this.todoListRepository.GetByIdAsync(listId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {listId} not found");
        }

        ValidateOwnerPermissions(entity, currentUserId);

        var existingCollab = entity.Collaborators.FirstOrDefault(c => c.UserId == collaboratorId);
        if (existingCollab != null)
        {
            entity.Collaborators.Remove(existingCollab);
            this.todoListRepository.Update(entity);
            await this.todoListRepository.SaveChangesAsync();
        }
    }

    private static bool HasEditPermissions(TodoListEntity todoList, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        bool isOwner = todoList.OwnerId == currentUserId;
        bool isEditor = todoList.Collaborators.Any(c => c.UserId == currentUserId && c.Role == CollaboratorRoles.Editor);

        return isOwner || isEditor;
    }

    private static void ValidateOwnerPermissions(TodoListEntity todoList, string currentUserId)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        if (todoList.OwnerId != currentUserId)
        {
            throw new UnauthorizedAccessException("Only the list owner can modify or delete this to-do list.");
        }
    }
}
