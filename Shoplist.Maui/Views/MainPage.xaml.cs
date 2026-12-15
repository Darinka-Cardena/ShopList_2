//using Shoplist.Maui.ViewsModels;

namespace Shoplist.Maui.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
        //BindingContext = new MainViewModel();
    }
    private async void BtnMenu_Pressed(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            var colorOriginal = button.BackgroundColor;

            // Naranja más brillante
            button.BackgroundColor = Color.FromArgb("#FFB74D");

            // Compresión ligera + elevación
            await Task.WhenAll(
                button.ScaleToAsync(0.95, 60, Easing.CubicOut),
                button.FadeToAsync(0.9, 60),
                button.TranslateToAsync(0, -3, 60, Easing.CubicOut)
            );

            // Expansión al abrir menú
            await button.ScaleToAsync(1.06, 80, Easing.CubicOut);

            button.BackgroundColor = colorOriginal;

            // Regreso suave
            await Task.WhenAll(
                button.ScaleToAsync(1.0, 100, Easing.SpringOut),
                button.TranslateToAsync(0, 0, 100, Easing.SpringOut),
                button.FadeToAsync(1.0, 100)
            );
        }
    }
    private async void Button_Pressed(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            await button.ScaleToAsync(0.92, 40, Easing.CubicOut);
            await button.ScaleToAsync(1.0, 90, Easing.BounceOut);
        }
    }
}