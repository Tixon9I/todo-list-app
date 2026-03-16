using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

/// <summary>
/// Repository implementation for managing comment entities.
/// </summary>
public class CommentRepository : BaseRepository<CommentEntity>, ICommentRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CommentRepository"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    public CommentRepository(TodoListDbContext dbContext)
        : base(dbContext)
    {
    }
}
