using WilliamLemaExamen.Views;

namespace WilliamLemaExamen
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new LoginPage())
            {
                BarBackgroundColor = Colors.DarkRed,
                BarTextColor = Colors.White
            };
        }
    }
}
