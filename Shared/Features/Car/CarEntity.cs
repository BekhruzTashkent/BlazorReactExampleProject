

[SkipGeneration]
public class CarEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Image { get; set; } = null!;
    public string Price { get; set; } = null!;
    public string Color { get; set; } = null!;
    [ForeignKey(nameof(Category))]
    public long CategoryId { get; set; }
    public CategoryEntity? Category { get; set; }
}