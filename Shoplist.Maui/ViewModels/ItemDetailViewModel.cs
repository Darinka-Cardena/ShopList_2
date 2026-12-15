using CommunityToolkit.Mvvm.ComponentModel;
using Shoplist.Maui.Models;

namespace Shoplist.Maui.ViewModels
{
    public partial class ItemDetailViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem)item;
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
}