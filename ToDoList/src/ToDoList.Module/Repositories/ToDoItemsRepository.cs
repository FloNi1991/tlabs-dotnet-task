using System.Collections.Generic;
using System.Linq;
using TestApp.ToDoList.Entity;
using TestApp.ToDoList.Store;
using TestApp.ToDoList.Queries.ToDoItems;

namespace TestApp.ToDoList.Repository
{
  /// <summary>
  /// Repository for managing to-do items.
  /// </summary>
  public class ToDoItemsRepository : IToDoItemsRepository
  {
    private readonly ToDoListDbContext context;
    /// <summary>
    /// Ctor. Seeds initial data.
    /// </summary>
    /// <param name="context"></param>
    public ToDoItemsRepository(ToDoListDbContext context)
    {
      this.context = context;

      if (!context.ToDoItems.Any())
      {
        context.ToDoItems.AddRange(
        new[] {
          new ToDoItem { Title = "Laundry"},
          new ToDoItem { Title = "Grocery Shopping", IsCompleted = true},
          new ToDoItem { Title = "Pay Bills"},
          new ToDoItem { Title = "Clean the House", IsCompleted = true},
        }
      );
        context.SaveChanges();
      }
    }
    /// <inheritdoc/>
    public ICollection<ToDoItem> GetAllItems(ToDoItemQuery query)
    {
      IQueryable<ToDoItem> items = context.ToDoItems;

      if(!string.IsNullOrWhiteSpace(query.Search))
      {
        var search = query.Search.Trim();
        items = items.Where(x => x.Title.Contains(search));
      }

      if (query.IsCompleted.HasValue)
      {
        items = items.Where(x => x.IsCompleted == query.IsCompleted.Value);
      }

      items = ApplySorting(items, query);

      return items.ToList();
    }

    private static IQueryable<ToDoItem> ApplySorting(IQueryable<ToDoItem> items, ToDoItemQuery query) 
      => (query.SortBy, query.SortDirection) switch {
        (ToDoItemSortBy.Title, SortDirection.Ascending) => items.OrderBy(x => x.Title).ThenBy(x => x.Id),
        (ToDoItemSortBy.Title, SortDirection.Descending) => items.OrderByDescending(x => x.Title).ThenBy(x => x.Id),

        (ToDoItemSortBy.CompletedAt, SortDirection.Ascending) => items.OrderBy(x => x.CompletedAt).ThenBy(x => x.Id),
        (ToDoItemSortBy.CompletedAt, SortDirection.Descending) => items.OrderByDescending(x => x.CompletedAt).ThenBy(x => x.Id),

        (ToDoItemSortBy.CreatedAt, SortDirection.Ascending) => items.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),
        (ToDoItemSortBy.CreatedAt, SortDirection.Descending) => items.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id),
      };
    

    /// <inheritdoc/>
    public ToDoItem GetItemById(int id)
    {
      return context.ToDoItems.Find(id);
    }
    /// <inheritdoc/>
    public ToDoItem Create(ToDoItem item)
    {
      context.ToDoItems.Add(item);
      context.SaveChanges();
      return item;
    }
    /// <inheritdoc/>
    public ToDoItem Update(ToDoItem item)
    {
      context.ToDoItems.Update(item);
      context.SaveChanges();
      return item;
    }
    /// <inheritdoc/>
    public void Delete(int id)
    {
      var item = context.ToDoItems.Find(id);
      if (item != null)
      {
        context.ToDoItems.Remove(item);
        context.SaveChanges();
      }
    }

  }
}