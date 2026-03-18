[Route("api/cars")]
[ApiController, JsonifyErrors]
public partial class CarController : ControllerBase
{
    private readonly ICarService _car;
    private readonly ICommander _commander;

    public CarController(ICarService car, ICommander commander)
    {
        _car = car;
        _commander = commander;
    }

    [HttpGet("")]
    public Task<TableResponse<CarView>> GetAll([FromQuery] TableOptions options, CancellationToken cancellationToken)
    {
        return _car.GetAll(options, cancellationToken);
    }

    [HttpGet("{Id}")]
    public Task<CarView> Get([FromRoute] long Id, CancellationToken cancellationToken)
    {
        return _car.Get(Id, cancellationToken);
    }

    [HttpPost]
    public Task Create([FromBody] CarView entity, CancellationToken cancellationToken)
    {
        var command = new CreateCarCommand(Session.Default, entity);
        return _commander.Call(command, cancellationToken);
    }

    [HttpPut]
    public Task Update([FromBody] CarView entity, CancellationToken cancellationToken)
    {
        var command = new UpdateCarCommand(Session.Default, entity);
        return _commander.Call(command, cancellationToken);
    }

    [HttpDelete("{id}")]
    public Task Delete([FromRoute] long id, CancellationToken cancellationToken)
    {
        var command = new DeleteCarCommand(Session.Default, id);
        return _commander.Call(command, cancellationToken);
    }
}
