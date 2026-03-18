namespace Client.Pages.Car;

public partial class Update : ComputedStateComponent<CarView>
{
    [Inject] UInjector Injector { get; set; } = null!;
    [Inject] ICarService CarService { get; set; } = null!;

    [Parameter]
    public long Id { get; set; }

    public bool Processing { get; set; } = false;

    public async Task OnSubmit(CarView entity)
    {
        Processing = true;

        var response = await Injector.Commander.Run(new UpdateCarCommand(Injector.Session, entity));
        if (response.HasError)
        {
            Injector.Snackbar.Add(L["Error"] + " : " + response.Error?.Message, Severity.Error);
        }
        else
        {
            Injector.Snackbar.Add(L["SuccessUpdate"], Severity.Success);
            Injector.NavigationManager.NavigateTo("/cars");
        }

        Processing = false;
    }

    protected override async Task<CarView> ComputeState(CancellationToken cancellationToken)
    {
        return await CarService.Get(Id, cancellationToken);
    }
}