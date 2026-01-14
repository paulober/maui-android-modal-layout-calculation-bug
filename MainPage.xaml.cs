namespace MauiApp2;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnShowRotationBugClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new RotationBugPage());
    }
}
