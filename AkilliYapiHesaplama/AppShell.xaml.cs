using AkilliYapiHesaplama.Views;

namespace AkilliYapiHesaplama
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(YeniHesaplamaPage), typeof(YeniHesaplamaPage));
        }
    }
}