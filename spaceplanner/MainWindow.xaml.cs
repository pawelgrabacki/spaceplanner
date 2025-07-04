using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace spaceplanner
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //  105 Prosty program do projektowania wnętrz może być w 2D 15939
            // Sample array
            string[] furniture = { "couch", "chair", "bed", "armchair", "armchair", "armchair", "armchair" };

            // Populate the ListBox
            MyListBox.ItemsSource = furniture;
        }

       
       
    }
}