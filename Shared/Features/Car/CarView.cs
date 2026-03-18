[DataContract, MemoryPackable]
[ParameterComparer(typeof(ByValueParameterComparer))]
public partial class CarView
{
    [property: DataMember] public string Name { get; set; } = null!;
    [property: DataMember] public string Image { get; set; } = null!;
    [property: DataMember] public string Price { get; set; } = null!;
    [property: DataMember] public string Color { get; set; } = null!;
    [property: DataMember] public long CategoryId { get; set; }
    [property: DataMember] public CategoryView? CategoryView { get; set; } = null;
    [property: DataMember] public long Id { get; set; }

    public override bool Equals(object? o)
    {
        var other = o as CarView;
        return other?.Id == Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}