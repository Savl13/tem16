using System.Windows;
using pr1_1.ViewModels;

namespace pr1_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new JournalViewModel();
        }
    }
}