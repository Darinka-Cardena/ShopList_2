using System;
using System.Collections.Generic;
using System.Text;

namespace Shoplist.Maui.Data.Configuration
{
    public static class Constants
    {
        public const string DatabaseFileName = "ShopList.db3";
        public static string DataBasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
    }
}
