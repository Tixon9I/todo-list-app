using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

/// <summary>
/// Repository interface for managing comment entities.
/// </summary>
public interface ICommentRepository : IRepository<CommentEntity>
{
}
