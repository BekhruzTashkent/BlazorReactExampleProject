namespace Client.Pages.Todo;

public partial class Update : ComputedStateComponent<TodoView>
{
    [Inject] UInjector Injector { get; set; } = null!;
    [Inject] ITodoService TodoService { get; set; } = null!;

    [Parameter]
    public long Id { get; set; }

    public bool Processing { get; set; } = false;

    public async Task OnSubmit(TodoView entity)
    {
        Processing = true;

        var response = await Injector.Commander.Run(new UpdateTodoCommand(Injector.Session, entity));
        if (response.HasError)
        {
            Injector.Snackbar.Add(L["Error"] + " : " + response.Error?.Message, Severity.Error);
        }
        else
        {
            Injector.Snackbar.Add(L["SuccessUpdate"], Severity.Success);
            Injector.NavigationManager.NavigateTo("/todos");
        }

        Processing = false;
    }

    protected override async Task<TodoView> ComputeState(CancellationToken cancellationToken)
    {
        return await TodoService.Get(Id, cancellationToken);
    }
}