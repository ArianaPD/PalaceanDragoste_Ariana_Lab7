using SQLite;

namespace PalaceanDragoste_Ariana_Lab7.Data;

public static class Constants
{
    public const string DatabaseFilename = "ShoppingList.db3";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}