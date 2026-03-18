namespace Client.Pages.Category;

public partial class _CategoryCarsMultiSelect : ComputedStateComponent<TableResponse<CarView>>
{
    [Inject] UInjector Injector { get; set; } = null!;
    [Inject] ICarService CarService { get; set; } = null!;

    [Parameter]
    public List<CarView>? Value { get; set; }

    [Parameter]
    public EventCallback<List<CarView>> ValueChanged { get; set; }

    [Parameter]
    public bool Required { get; set; } = false;

    [Parameter]
    public string? Label { get; set; }

    [Parameter]
    public Expression<Func<List<CarView>>>? For { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? Attributes { get; set; }

    private async Task UpdateValue(List<CarView> value)
    {
        Value = value;

        await ValueChanged.InvokeAsync(Value);
        await InvokeAsync(() => StateHasChanged());
    }

    protected override async Task<TableResponse<CarView>> ComputeState(CancellationToken cancellationToken)
    {
        return await CarService.GetAll(new() { PageSize = 100 }, cancellationToken);
    }
}