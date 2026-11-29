using System.Configuration;

namespace MicroZaimApp
{
    public static class AppSession
    {
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["MicroZaimDb"];
                return cs != null ? cs.ConnectionString : "Server=localhost;Database=MicroZaim;Uid=root;Pwd=Tinkoff1;CharSet=utf8mb4;";
            }
        }

        public static int UserId { get; set; }
        public static string Login { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static int? ClientId { get; set; }

        public static void Clear()
        {
            UserId = 0;
            Login = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
            ClientId = null;
        }
    }
}
