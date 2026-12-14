using Gherman_Andreea_Lab7.Models;

namespace Gherman_Andreea_Lab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task<List<ShopList>> SearchShopListsAsync(string text);
    Task SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
}