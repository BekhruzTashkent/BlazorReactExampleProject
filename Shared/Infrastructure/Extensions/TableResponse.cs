[DataContract, MemoryPackable]
public partial class TableResponse<T> where T : class
{
    [property: DataMember] public List<T> Items { get; set; } = [];

    [property: DataMember] public int TotalItems { get; set; }
}