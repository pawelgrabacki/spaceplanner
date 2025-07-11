using System.Windows;
using System.Windows.Controls;

namespace spaceplanner.View.UserControls
{
    public partial class Footer : UserControl
    {
        public Footer()
        {
            InitializeComponent();
        }

        public double MousePosX
        {
            get => (double)GetValue(MousePosXProperty);
            set => SetValue(MousePosXProperty, value);
        }

        public static readonly DependencyProperty MousePosXProperty =
            DependencyProperty.Register(nameof(MousePosX), typeof(double), typeof(Footer), new PropertyMetadata(0.0));

        public double MousePosY
        {
            get => (double)GetValue(MousePosYProperty);
            set => SetValue(MousePosYProperty, value);
        }

        public static readonly DependencyProperty MousePosYProperty =
            DependencyProperty.Register(nameof(MousePosY), typeof(double), typeof(Footer), new PropertyMetadata(0.0));
    }
}
