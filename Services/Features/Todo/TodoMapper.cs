[Mapper]
public static partial class TodoMapper 
{
    #region Usable
    public static TodoView MapToView(this TodoEntity src) => src.To();
    public static List<TodoView> MapToViewList(this List<TodoEntity> src)=> src.ToList();
    public static TodoEntity MapFromView(this TodoView src) => src.From();
    public static IQueryable<TodoView> MapToView(this IQueryable<TodoEntity> src) => src.MapWithProjection();
    #endregion

    #region Internal
    [UserMapping(Default = true)]
    private static partial TodoView To(this TodoEntity src);
    private static partial List<TodoView> ToList(this List<TodoEntity> src);
    private static partial TodoEntity From(this TodoView TodoView);
    public static partial void From(TodoView personView, TodoEntity personEntity);
    private static partial IQueryable<TodoView> MapWithProjection(this IQueryable<TodoEntity> src);

    #endregion
}