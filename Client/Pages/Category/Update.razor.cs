namespace Client.Pages.Category;

public partial class Update : ComputedStateComponent<CategoryView>
{
    [Inject] UInjector Injector { get; set; } = null!;
    [Inject] ICategoryService CategoryService { get; set; } = null!;

    [Parameter]
    public long Id { get; set; }

    public bool Processing { get; set; } = false;

    public async Task OnSubmit(CategoryView entity)
    {
        Processing = true;

        var response = await Injector.Commander.Run(new UpdateCategoryCommand(Injector.Session, entity));
        if (response.HasError)
        {
            Injector.Snackbar.Add(L["Error"] + " : " + response.Error?.Message, Severity.Error);
        }
        else
        {
            Injector.Snackbar.Add(L["SuccessUpdate"], Severity.Success);
            Injector.NavigationManager.NavigateTo("/categories");
        }

        Processing = false;
    }

    protected override async Task<CategoryView> ComputeState(CancellationToken cancellationToken)
    {
        return await CategoryService.Get(Id, cancellationToken);
    }
}