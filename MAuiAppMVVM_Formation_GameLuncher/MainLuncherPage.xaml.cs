using MAuiAppMVVM_Formation_GameLuncher.ViewModels;

namespace MAuiAppMVVM_Formation_GameLuncher
{
    public partial class MainLuncherPage : ContentPage
    {
        public MainLuncherPage()
        {
            InitializeComponent();
            BindingContext = new MainLuncherViewModel();
        }

    }
}
