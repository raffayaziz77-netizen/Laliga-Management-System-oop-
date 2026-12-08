using System;

namespace LaLigaSystem.Common
{
    public static class Constants
    {
        // ".\SQLEXPRESS" connects to your local SQL Server Express instance automatically.
        // Change Server=... if your SQL Server instance has a different name.
        public const string DbConnection = @"Server=.\SQLEXPRESS;Database=LaligaDB;Trusted_Connection=True;";
    }
}
