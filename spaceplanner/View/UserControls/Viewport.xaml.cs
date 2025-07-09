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

        private void RectangleMouseMove(object sender, MouseEventArgs e) {
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                DragDrop.DoDragDrop(MyRectf, MyRectf, DragDropEffects.Move);
            }

        
        }
        private void Canvas_Drop(object sender, DragEventArgs e)
        {
           
                Point dropPosition = e.GetPosition(MyCanvas);

                Canvas.SetLeft(MyRectf, dropPosition.X);
                Canvas.SetTop(MyRectf, dropPosition.Y);
            


        }

       

     
        
        public double MyRectPosX
        {
            get => Canvas.GetLeft(MyRectf);
            set => Canvas.SetLeft(MyRectf, value);
        }

        public double MyRectPosY
        {
            get => Canvas.GetTop(MyRectf);
            set => Canvas.SetTop(MyRectf, value);
        }
    }

}
