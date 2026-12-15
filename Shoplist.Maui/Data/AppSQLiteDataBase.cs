using Microsoft.Data.Sqlite;
using Shoplist.Maui.Data.Configuration;
using Shoplist.Maui.Models;
namespace Shoplist.Maui.Data
{
    public static  class AppSQLiteDataBase
    {
        public static async Task InitializeDataBaseAsync()
        {

            //Creamos la base de datos si no existe
            using var connection = new SqliteConnection($"Data Source={Constants.DataBasePath}");
            await connection.OpenAsync();
            //Creamos la tabla si no existe
            using var command = connection.CreateCommand();
            command.CommandText =
                @"CREATE TABLE IF NOT EXISTS ShopListItems(
             Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
             Nombre NVARCHAR(64) NOT NULL,
             Cantidad INTEGER NOT NULL DEFAULT 1,
             Comprado INTEGER NOT NULL DEFAULT 0)";
            await command.ExecuteNonQueryAsync();
        }
        public static async Task<IEnumerable<ShopListItem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DataBasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT * FROM ShopListItems";
            var reader = await query.ExecuteReaderAsync();

            //Recuperamos los datos de la base de datos y los agregamos a la lista

            var Items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };
                Items.Add(item);
            }
            return Items;
        }
        public static async Task AddAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DataBasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText =
                @"INSERT INTO ShopListItems
                   (Nombre, Cantidad, Comprado)
                   VALUES ($Nombre, $Cantidad, $Comprado)";
            query.Parameters.AddWithValue("$Nombre", item.Nombre);
            query.Parameters.AddWithValue("$Cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$Comprado", item.Comprado ? 1 : 0);
            await query.ExecuteNonQueryAsync();
        }
        
        
    }
}
