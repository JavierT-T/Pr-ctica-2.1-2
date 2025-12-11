using MVVM_JATT.MVVM.Views;

namespace MVVM_JATT
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new CommandsView();
        }
    }
}
