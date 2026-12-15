using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shoplist.Maui.Data;
using Shoplist.Maui.Models;

namespace Shoplist.Maui.ViewModels
{
    public partial class EditShopListItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;
        protected Func<ShopListItem, Task> ParentRefreshAction { get; set; }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem) item;
            }
            if (query.TryGetValue("ParentRefreshAction", out var refreshAction))
            {
                ParentRefreshAction = (Func<ShopListItem, Task>)refreshAction;
            }
           
        }
        [RelayCommand]
        public async Task SaveAsync()
        {
            //Aqui vamos a guardar el nuevo elemento en la base de datos
            await AppSQLiteDataBase.AddAsync(Item);
            //Actualizamos el Observablecollection en la pagina principal para que se vea reflejado el nuevo elemento
            await ParentRefreshAction(Item);
            //Aqui vamos a navegar de regreso a la pagina principal
            await Shell.Current.GoToAsync("..");
        }
    }
}
