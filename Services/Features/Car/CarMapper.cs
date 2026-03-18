[Mapper]
public static partial class CarMapper 
{
    #region Usable
    public static CarView MapToView(this CarEntity src) => src.To();
    public static List<CarView> MapToViewList(this List<CarEntity> src)=> src.ToList();
    public static CarEntity MapFromView(this CarView src) => src.From();
    public static IQueryable<CarView> MapToView(this IQueryable<CarEntity> src) => src.MapWithProjection();
    #endregion

    #region Internal
    [UserMapping(Default = true)]
    [MapProperty("Category", "CategoryView")]
    private static partial CarView To(this CarEntity src);
    private static partial List<CarView> ToList(this List<CarEntity> src);
    [MapProperty("CategoryView", "Category")]
    private static partial CarEntity From(this CarView CarView);
    [MapProperty("CategoryView", "Category")]
    public static partial void From(CarView personView, CarEntity personEntity);
    private static partial IQueryable<CarView> MapWithProjection(this IQueryable<CarEntity> src);

    #endregion
}