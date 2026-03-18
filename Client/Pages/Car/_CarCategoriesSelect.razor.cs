namespace Client.Pages.Car;

public partial class _CarCategoriesSelect : MixedStateComponent<TableResponse<CategoryView>, string>
{
    [Inject] UInjector Injector { get; set; } = null!;
    [Inject] ICategoryService CategoryService { get; set; } = null!;

    [Parameter]
    public CategoryView? Value { get; set; }

    [Parameter]
    public EventCallback<CategoryView> ValueChanged { get; set; }

    [Parameter]
    public bool Required { get; set; } = false;

    [Parameter]
    public string? Label { get; set; }

    [Parameter]
    public Expression<Func<CategoryView>>? For { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? Attributes { get; set; }

    private async Task UpdateValue(CategoryView value)
    {
        Value = value;

        await ValueChanged.InvokeAsync(Value);
        await InvokeAsync(() => StateHasChanged());
    }
    protected override MutableState<string>.Options GetMutableStateOptions()
        => new() { InitialValue = null! };

    protected override async Task<TableResponse<CategoryView>> ComputeState(CancellationToken cancellationToken)
    {
        return await CategoryService.GetAll(new() { PageSize = 100 }, cancellationToken);
    }

    private async Task<IEnumerable<CategoryView>> Search(string value, CancellationToken cancellationToken = default)
    {
        MutableState.Set(value);
        MutableState.Invalidate();

        await Task.Delay(30);

        return State?.GetValue(Injector).Items ?? [];
    }
}