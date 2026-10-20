using SQLite;

namespace Gherman_Andreea_Lab7.Data;

public static class Constants
{
    public const string DatabaseFilename = "ShoppingList.db3";

    public const SQLiteOpenFlags Flags =
        // deschide baza de date pentru citire și scriere
        SQLiteOpenFlags.ReadWrite |
        // creează baza de date dacă nu există
        SQLiteOpenFlags.Create |
        // permite accesul din mai multe fire de execuție
        SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
