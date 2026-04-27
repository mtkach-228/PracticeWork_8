using Microsoft.UI.Xaml;

namespace PracticeWork_8
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            App.ViewModel.SaveNewPlant();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            App.ViewModel.ClearNewPlant();
        }

        private void Sort_Click(object sender, RoutedEventArgs e)
        {
            App.ViewModel.SortBySpecies();
        }
    }
}