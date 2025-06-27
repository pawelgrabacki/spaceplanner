using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace spaceplanner.View.UserControls
{
    /// <summary>
    /// Logika interakcji dla klasy Viewport.xaml
    /// </summary>
    public partial class Viewport : UserControl
    {
        public Viewport()
        {
            InitializeComponent();
        }


        private void Cell_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border cell)
            {
                var currentColor = ((SolidColorBrush)cell.Background).Color;
                cell.Background = new SolidColorBrush(currentColor == Colors.LightGreen ? Colors.White : Colors.LightGreen);

            }
        }
        private void MyRectangle_Click(object sender, MouseButtonEventArgs e)
        {
            MyRectangle.Visibility = Visibility.Collapsed;
            //MyTextBox.Visibility = Visibility.Visible;
        }


    }
}
