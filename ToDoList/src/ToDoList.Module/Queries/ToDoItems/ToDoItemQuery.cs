namespace TestApp.ToDoList.Queries.ToDoItems
{
    public sealed class ToDoItemQuery
    {
        public string? Search { get; set; }
        public bool? IsCompleted { get; set; }
        public ToDoItemSortBy SortBy { get; set; } = ToDoItemSortBy.CreatedAt;
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
    }
}