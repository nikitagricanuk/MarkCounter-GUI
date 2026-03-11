namespace MarkCounter_GUI;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CountBtn.Text = $"Clicked {count} time";
        else
            CountBtn.Text = $"Clicked {count} times";

    }
}