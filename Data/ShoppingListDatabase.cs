using SQLite;
using PalaceanDragoste_Ariana_Lab7.Models;

namespace PalaceanDragoste_Ariana_Lab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;

    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await database.CreateTableAsync<ShopList>();
        return database;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();

        if (string.IsNullOrWhiteSpace(text))
        {
            return await db.Table<ShopList>()
                .OrderByDescending(s => s.Date)
                .ToListAsync();
        }

        return await db.Table<ShopList>()
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
            .Where(s => s.ID == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return slist.ID != 0
            ? await db.UpdateAsync(slist)
            : await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(slist);
    }
}