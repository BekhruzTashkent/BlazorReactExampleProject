namespace Client.Core.Components;

public partial class UTCTable<Tclass> where Tclass : class
{
    [Inject]
    private UInjector Injector { get; set; } = null!;

    [Parameter]
    public RenderFragment<Tclass> ChildContent { get; set; } = null!;

    [Parameter]
    public TableResponse<Tclass> Values { get; set; } = null!;

    [Parameter]
    public string[] SortColumns { get; set; } = null!;

    [Parameter]
    public bool Search { get; set; } = true;

    [Parameter]
    public IMutableState<TableOptions> MutableState { get; set; } = null!;

    [Parameter]
    public RenderFragment? HeadContent { get; set; }

    private void PageChanged(int page)
    {
        MutableState.Value.Page = page;
        InvalidState();
    }

    private void PageSizeChanged(int pageSize)
    {
        MutableState.Value.PageSize = pageSize;
        InvalidState();
    }

    private void OnSearch(string text)
    {
        MutableState.Value.Search = text;
        InvalidState();
    }

    private void InvalidState()
    {
        Injector.PageHistoryState.SetPage(MutableState);
        MutableState.Invalidate();
    }

    private int Count()
    {
        return (Values.TotalItems + MutableState.Value.PageSize - 1) / MutableState.Value.PageSize;
    }
}