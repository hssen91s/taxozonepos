using RestaurantPOS.Data;
using RestaurantPOS.Forms;

namespace RestaurantPOS;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Db.Init();
        Application.Run(new RestaurantPOS.Forms.SplashForm());
    }
}
