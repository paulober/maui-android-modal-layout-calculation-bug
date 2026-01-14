using System.Diagnostics;

namespace MauiApp2;

public partial class RotationBugPage : ContentPage
{
    private readonly RotationBugPageViewModel _viewModel;
    
    public RotationBugPage()
    {
        InitializeComponent();
        
        _viewModel = new RotationBugPageViewModel();
        BindingContext = _viewModel;
        
        // CRITICAL: Start with CenterLeft rotation (like main app does!)
        // NO bindings in XAML, so initial state is set in XAML directly
        
        // Start invisible for animation
        BackdropLayer.Opacity = 0;
        ContentLayer.Opacity = 0;
        ContentLayer.Scale = 0.8;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // CRITICAL: Wait for layout to be measured (before applying the workaround)
#if ANDROID
        await Task.Delay(200); // Android: Longer delay for proper layout measurement
#else
        await Task.Delay(100); // iOS: Shorter delay is sufficient
#endif

        Debug.WriteLine($"[RotationBug] After layout delay - ContentLayer.Width: {ContentLayer.Width:F2}");
        Debug.WriteLine($"[RotationBug] After layout delay - BadgeBox.Width: {BadgeBox.Width:F2}");
        Debug.WriteLine($"[RotationBug] After layout delay - BadgeBox.X: {BadgeBox.X:F2}");

        // ============================================================================
        // WORKAROUND FOR BUG: Apply rotation AFTER initial layout completes
        // ============================================================================
        // Uncomment the following lines to fix the positioning bug on Android:
        //
        //BadgeBox.HorizontalOptions = LayoutOptions.Start;
        //BadgeBox.Rotation = -90;
        //await Task.Delay(1); // Let rotation apply before calculating position
        //
        // And change the XAML to:
        // HorizontalOptions="Center" Rotation="0"
        // ============================================================================

        // Calculate position BEFORE animations
        CalculateBadgePosition();

        // Animate in
        await Task.Delay(50);
        var backdropTask = BackdropLayer.FadeToAsync(1, 150);
        await Task.Delay(50);
        var contentFadeTask = ContentLayer.FadeToAsync(1, 200);
        var contentScaleTask = ContentLayer.ScaleToAsync(1, 200);
        await Task.WhenAll(backdropTask, contentFadeTask, contentScaleTask);
    }

    private void OnTopLeftClicked(object sender, EventArgs e)
    {
        SetPosition("TopLeft", LayoutOptions.Start, LayoutOptions.Start, 0);
    }

    private void OnTopRightClicked(object sender, EventArgs e)
    {
        SetPosition("TopRight", LayoutOptions.End, LayoutOptions.Start, 0);
    }

    private void OnCenterLeftClicked(object sender, EventArgs e)
    {
        SetPosition("CenterLeft\n-90°", LayoutOptions.Start, LayoutOptions.Center, -90);
    }

    private void OnCenterRightClicked(object sender, EventArgs e)
    {
        SetPosition("CenterRight\n90°", LayoutOptions.End, LayoutOptions.Center, 90);
    }

    private void OnBottomLeftClicked(object sender, EventArgs e)
    {
        SetPosition("BottomLeft\n180°", LayoutOptions.Start, LayoutOptions.End, 180);
    }

    private void OnBottomRightClicked(object sender, EventArgs e)
    {
        SetPosition("BottomRight\n180°", LayoutOptions.End, LayoutOptions.End, 180);
    }

    private async void SetPosition(string label, LayoutOptions horizontal, LayoutOptions vertical, double rotation)
    {
        Debug.WriteLine($"[RotationBug] Setting position: {label}");
        Debug.WriteLine($"[RotationBug] HorizontalOptions: {horizontal}, VerticalOptions: {vertical}, Rotation: {rotation}");
        Debug.WriteLine($"[RotationBug] Platform: {DeviceInfo.Platform}");
        Debug.WriteLine($"[RotationBug] BEFORE - BadgeBox.X: {BadgeBox.X:F2}, BadgeBox.Y: {BadgeBox.Y:F2}");
        
        BadgeLabel.Text = label;
        
        // Set directly on BadgeBox (NO bindings!)
        BadgeBox.HorizontalOptions = horizontal;
        BadgeBox.VerticalOptions = vertical;
        BadgeBox.Rotation = rotation;
        BadgeBox.TranslationX = 0;
        BadgeBox.TranslationY = 0;
        
        // Also keep ViewModel in sync for reference
        _viewModel.HorizontalOptions = horizontal;
        _viewModel.VerticalOptions = vertical;
        _viewModel.Rotation = rotation;
        
        // Wait for layout and recalculate position (like BadgeOverlayPage)
        await Task.Delay(100);
        CalculateBadgePosition();
        
        // Log after calculation
        await Task.Delay(10);
        Debug.WriteLine($"[RotationBug] AFTER - BadgeBox.X: {BadgeBox.X:F2}, BadgeBox.Y: {BadgeBox.Y:F2}");
        Debug.WriteLine($"[RotationBug] AFTER - BadgeBox.TranslationX: {BadgeBox.TranslationX:F2}, TranslationY: {BadgeBox.TranslationY:F2}");
        Debug.WriteLine($"[RotationBug] AFTER - BadgeBox.Width: {BadgeBox.Width:F2}, BadgeBox.Height: {BadgeBox.Height:F2}");
        Debug.WriteLine($"[RotationBug] AFTER - ContentLayer.Width: {ContentLayer.Width:F2}, ContentLayer.Height: {ContentLayer.Height:F2}");
        Debug.WriteLine($"[RotationBug] ----------");
    }

    private void CalculateBadgePosition()
    {
        // Skip for non-rotated badges (check BadgeBox directly, not ViewModel)
        if (BadgeBox.Rotation != -90 && BadgeBox.Rotation != 90)
        {
            Debug.WriteLine($"[RotationBug] No rotation, skipping calculation");
            return;
        }

        var containerWidth = BadgeBox.Width;
        var containerHeight = BadgeBox.Height;
        var screenWidth = ContentLayer.Width;

        if (containerWidth <= 0 || containerHeight <= 0 || screenWidth <= 0)
        {
            Debug.WriteLine("[RotationBug] Invalid dimensions, skipping calculation");
            return;
        }

        Debug.WriteLine($"[RotationBug] ========== POSITION CALCULATION ==========");
        Debug.WriteLine($"[RotationBug] Rotation: {BadgeBox.Rotation}°");
        Debug.WriteLine($"[RotationBug] Badge Size: W={containerWidth:F2}, H={containerHeight:F2}");
        Debug.WriteLine($"[RotationBug] Screen Width: {screenWidth:F2}");

        // After rotation, the visual width is the container's height
        var visualWidth = containerHeight;
        var offset = (containerWidth - visualWidth) / 2;

        if (BadgeBox.Rotation == -90) // CenterLeft
        {
            // CRITICAL: Set directly on BadgeBox, NOT on ViewModel (like main app)
            BadgeBox.TranslationX = -offset;
            BadgeBox.TranslationY = 0;
            Debug.WriteLine($"[RotationBug] CenterLeft - Offset: {offset:F2}, Setting BadgeBox.TranslationX: {-offset:F2}");
            
            // Force layout update
            BadgeBox.InvalidateMeasure();
        }
        else if (BadgeBox.Rotation == 90) // CenterRight
        {
            // CRITICAL: Set directly on BadgeBox, NOT on ViewModel (like main app)
            BadgeBox.TranslationX = offset;
            BadgeBox.TranslationY = 0;
            Debug.WriteLine($"[RotationBug] CenterRight - Offset: {offset:F2}, Setting BadgeBox.TranslationX: {offset:F2}");
            
            // Force layout update
            BadgeBox.InvalidateMeasure();
        }

        Debug.WriteLine($"[RotationBug] ==========================================");
    }

    private void OnBackdropTapped(object sender, EventArgs e)
    {
        // Ignore taps for now so we can test positions
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync(false);
    }
}
