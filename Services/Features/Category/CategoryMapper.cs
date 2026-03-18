[Mapper]
public static partial class CategoryMapper 
{
    #region Usable
    public static CategoryView MapToView(this CategoryEntity src) => src.To();
    public static List<CategoryView> MapToViewList(this List<CategoryEntity> src)=> src.ToList();
    public static CategoryEntity MapFromView(this CategoryView src) => src.From();
    public static IQueryable<CategoryView> MapToView(this IQueryable<CategoryEntity> src) => src.MapWithProjection();
    #endregion

    #region Internal
    [UserMapping(Default = true)]
    [MapProperty("Cars", "CarsView")]
    private static partial CategoryView To(this CategoryEntity src);
    private static partial List<CategoryView> ToList(this List<CategoryEntity> src);
    [MapProperty("CarsView", "Cars")]
    private static partial CategoryEntity From(this CategoryView CategoryView);
    [MapProperty("CarsView", "Cars")]
    public static partial void From(CategoryView personView, CategoryEntity personEntity);
    private static partial IQueryable<CategoryView> MapWithProjection(this IQueryable<CategoryEntity> src);

    #endregion
}