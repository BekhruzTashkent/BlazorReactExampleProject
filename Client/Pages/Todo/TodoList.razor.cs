namespace Client.Pages.Todo;

public partial class TodoList : MixedStateComponent<TableResponse<TodoView>, TableOptions>
{
    [Inject] private UInjector Injector { get; set; } = null!;
    [Inject] private ITodoService TodoService { get; set; } = null!;

    private TableResponse<TodoView>? Items ;    
    private readonly string[] SortColumns = ["Name","ImageId","Id",];

    protected override MutableState<TableOptions>.Options GetMutableStateOptions()
    {
        var uri = Injector.NavigationManager.ToAbsoluteUri(Injector.NavigationManager.Uri);
        QueryHelpers.ParseQuery(uri.Query).TryGetValue("page", out var _initialCount);
        QueryHelpers.ParseQuery(uri.Query).TryGetValue("search", out var searchParam);
        _ = int.TryParse(_initialCount, out int count);
        return new() { InitialValue = new TableOptions() { Page = count == 0 ? 1 : count, PageSize = 15, SortLabel = "Id", SortDirection = 1, Search = searchParam } };
    }

    protected override async Task<TableResponse<TodoView>> ComputeState(CancellationToken cancellationToken = default)
    {
        var todos = await TodoService.GetAll(MutableState.Value, cancellationToken);
        return todos;
    }

    private async Task Delete(long Id, CancellationToken cancellationToken = default)
    {
        bool? result = await Injector.DialogService.ShowMessageBoxAsync(
            title: L["DeleteConfirmation"],
            message: L["UnDoneDelete"],
            yesText: "Delete!", 
            cancelText: L["Cancel"]
        );
        if (result ?? false)
        {
            await Injector.Commander.Run(new DeleteTodoCommand(Injector.Session, Id), cancellationToken);
            Injector.Snackbar.Add(L["SuccessDelete"], Severity.Success);
        }
    }
}