[Route("api/categories")]
[ApiController, JsonifyErrors]
public partial class CategoryController : ControllerBase
{
    private readonly ICategoryService _category;
    private readonly ICommander _commander;

    public CategoryController(ICategoryService category, ICommander commander)
    {
        _category = category;
        _commander = commander;
    }

    [HttpGet("")]
    public Task<TableResponse<CategoryView>> GetAll([FromQuery] TableOptions options, CancellationToken cancellationToken)
    {
        return _category.GetAll(options, cancellationToken);
    }

    [HttpGet("{Id}")]
    public Task<CategoryView> Get([FromRoute] long Id, CancellationToken cancellationToken)
    {
        return _category.Get(Id, cancellationToken);
    }

    [HttpPost]
    public Task Create([FromBody] CategoryView entity, CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(Session.Default, entity);
        return _commander.Call(command, cancellationToken);
    }

    [HttpPut]
    public Task Update([FromBody] CategoryView entity, CancellationToken cancellationToken)
    {
        var command = new UpdateCategoryCommand(Session.Default, entity);
        return _commander.Call(command, cancellationToken);
    }

    [HttpDelete("{id}")]
    public Task Delete([FromRoute] long id, CancellationToken cancellationToken)
    {
        var command = new DeleteCategoryCommand(Session.Default, id);
        return _commander.Call(command, cancellationToken);
    }
}
