using Microsoft.UI.Xaml;

namespace PracticeWork_8
{
    public partial class App : Application
    {
        // Це те саме статичне поле, яке усуне решту помилок
        public static MainViewModel ViewModel { get; } = new MainViewModel();

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            m_window.Activate();
        }

        private Window m_window;
    }
}