[DataContract, MemoryPackable]
public partial record CreateCarCommand([property: DataMember] Session Session, [property: DataMember] CarView Entity) : ISessionCommand<CarView>; 

[DataContract, MemoryPackable]
public partial record UpdateCarCommand([property: DataMember] Session Session, [property: DataMember] CarView Entity) : ISessionCommand<CarView>; 

[DataContract, MemoryPackable]
public partial record DeleteCarCommand([property: DataMember] Session Session, [property: DataMember] long Id) : ISessionCommand<CarView>; 