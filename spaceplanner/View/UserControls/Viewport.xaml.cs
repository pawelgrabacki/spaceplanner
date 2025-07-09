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


            

            Rectangle rect = new Rectangle


            {
                Width = 500,
                Height = 500
                

            };


            MyCanvas.Children.Add(rect);
            MyCanvas.Loaded += (s, e) =>
            {
                double centerX = (MyCanvas.ActualWidth - rect.Width) / 2;
                double centerY = (MyCanvas.ActualHeight - rect.Height) / 2;

                Canvas.SetLeft(rect, centerX);
                Canvas.SetTop(rect, centerY);
            };
        }

        private bool isDragging = false;
        private Point clickPosition;

        private void MyRect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDragging = true;
            clickPosition = e.GetPosition(MyCanvas);
            MyRect.CaptureMouse(); // Lock input to the rectangle
        }

        private void MyRect_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point currentPosition = e.GetPosition(MyCanvas);

                double offsetX = currentPosition.X - clickPosition.X;
                double offsetY = currentPosition.Y - clickPosition.Y;

                double newLeft = Canvas.GetLeft(MyRect) + offsetX;
                double newTop = Canvas.GetTop(MyRect) + offsetY;

                Canvas.SetLeft(MyRect, newLeft);
                Canvas.SetTop(MyRect, newTop);

                clickPosition = currentPosition;
            }
        }

        private void MyRect_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDragging = false;
            MyRect.ReleaseMouseCapture(); // Release mouse control
        }

        public double MyRectPosX
        {
            get => Canvas.GetLeft(MyRect);
            set => Canvas.SetLeft(MyRect, value);
        }

        public double MyRectPosY
        {
            get => Canvas.GetTop(MyRect);
            set => Canvas.SetTop(MyRect, value);
        }
    }

}
