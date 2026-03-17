namespace Client.Core.Layout;

public partial class MainLayout : LayoutComponentBase, IDisposable
{
    [CascadingParameter(Name = "IsDark")]
    public bool IsDark { get; set; }
    bool _drawerOpen = true;

    [Inject] private LayoutService LayoutService { get; set; } = null!;

    void DrawerToggle()
    {
        _drawerOpen = !_drawerOpen;
    }

    protected override void OnInitialized()
    {
        LayoutService.IsDarkMode = IsDark;
        LayoutService.Updated += OnLayoutServiceUpdated;
        Injector.NavigationManager.LocationChanged += OnLocationChanged;
        UIActionFailureTracker.Changed += OnUIActionFailureTrackerChanged;
    }
    private void OnLayoutServiceUpdated(object? sender, EventArgs e) => StateHasChanged();

    private readonly CultureInfo[] supportedCultures = SupportedLocales.Locales.Select(l => new CultureInfo(l)).ToArray();

    private CultureInfo Culture
    {
        get => CultureInfo.CurrentCulture;
        set
        {
            if (CultureInfo.CurrentCulture == value)
            {
                return;
            }
            var uri = new Uri(Injector.NavigationManager.Uri)
                .GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
            var cultureEscaped = Uri.EscapeDataString(value.Name);
            var uriEscaped = Uri.EscapeDataString(uri);
            Injector.JSRuntime.InvokeVoidAsyncIgnoreErrors("blazorCulture.set", value.Name);
            Injector.NavigationManager.NavigateTo(
                $"Culture/Set?culture={cultureEscaped}&redirectUri={uriEscaped}",
                forceLoad: true);
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        Injector.NavigationManager.LocationChanged -= OnLocationChanged;
        UIActionFailureTracker.Changed -= OnUIActionFailureTrackerChanged;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
        => UIActionFailureTracker.Clear();

    private void OnUIActionFailureTrackerChanged()
        => this.NotifyStateHasChanged();

    protected async void HandleLogout()
    {
        await Injector.JSRuntime.InvokeVoidAsync("BlazorHelpers.RedirectTo", "/Logout");
    }
}