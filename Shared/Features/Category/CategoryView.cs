[DataContract, MemoryPackable]
[ParameterComparer(typeof(ByValueParameterComparer))]
public partial class CategoryView
{
    [property: DataMember] public string CategoryName { get; set; } = null!;
    [property: DataMember] public string CarType { get; set; } = null!;
    [property: DataMember] public List<CarView> CarsView { get; set; } = [];
    [property: DataMember] public long Id { get; set; }

    public override bool Equals(object? o)
    {
        var other = o as CategoryView;
        return other?.Id == Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}