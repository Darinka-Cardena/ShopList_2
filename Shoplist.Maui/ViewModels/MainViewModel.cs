using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shoplist.Maui.Data;
using Shoplist.Maui.Models;
using Shoplist.Maui.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Shoplist.Maui.ViewsModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;
        public MainViewModel()
        {
          LoadItems();
        }

        public  async Task LoadItems()
        {
            /*
            Items.Add(new ShopListItem { Nombre = "Leche", Cantidad = 2, Comprado = false });
            Items.Add(new ShopListItem { Nombre = "Pan", Cantidad = 1, Comprado = true });
            Items.Add(new ShopListItem { Nombre = "Harina", Cantidad = 3, Comprado = false });*/
            var allitems =  await AppSQLiteDataBase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allitems);
        }
        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(nameof(ItemDetailPage), new Dictionary<string, object>
            {
                { "Item", item }
            });
        }
        [RelayCommand]
        private async Task ShowNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage),
                new Dictionary<string, object>
                {
                    { "Item", new ShopListItem() },
                    {"ParentRefreshAction", RefreshAddedAsync }
                });
        }
        public async Task RefreshAddedAsync(ShopListItem addedItem)
        {
            if (addedItem != null)
            {
                Items.Add(addedItem);
            }
        }
    }
}
