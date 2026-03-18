

[SkipGeneration]
public class CategoryEntity : BaseEntity
{
  
    public string CategoryName { get; set; } = null!;
    public string CarType { get; set; } = null!;
    public List<CarEntity> Cars { get; set; } = [];

}