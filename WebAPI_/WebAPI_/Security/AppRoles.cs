namespace WebAPI_.Security
{
    // Nombres estándar de roles para toda la app
    public static class AppRoles
    {
        public const string Admin = "Admin";                     // Todo poderoso
        public const string SalesExecutive = "SalesExecutive";   // Ejecutivo de ventas
        public const string Client = "Client";                   // Cliente final

        public static readonly string[] All = { Admin, SalesExecutive, Client };
    }
}
