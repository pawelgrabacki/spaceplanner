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
    /// Logika interakcji dla klasy Footer.xaml
    /// </summary>
    public partial class Footer : UserControl
    {
        public Footer()
        {
            InitializeComponent();
        }
        public string XText
        {
            get => TextBoxX.Text;
            set => TextBoxX.Text = value;
        }

        public string YText
        {
            get => TextBoxY.Text;
            set => TextBoxY.Text = value;
        }

        public string ZText
        {
            get => TextBoxZ.Text;
            set => TextBoxZ.Text = value;
        }
    }
}

