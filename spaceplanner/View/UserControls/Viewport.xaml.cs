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
using static spaceplanner.MainWindow;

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
        Rectangle rect = new Rectangle
        {
            Width = 100,
            Height = 50,
            Fill = Brushes.LightBlue,
            Stroke = Brushes.DarkBlue,
            StrokeThickness = 2
        };

     

        private void Canvas_Drop(object sender, DragEventArgs e)
        {
           
                //Point dropPosition = e.GetPosition(MyCanvas);
                
                


                //Canvas.SetLeft(test, dropPosition.X);
               // Canvas.SetTop(test, dropPosition.Y);

            if (e.Data.GetDataPresent(typeof(Chair)))
            {
                Chair chair = (Chair)e.Data.GetData(typeof(Chair));
                string sourceName = e.Data.GetData("SourceListBox") as string;
                string timestamp = e.Data.GetData("Timestamp") as string;
                //string image = e.Data.GetData("") as string;

                // Use this data however you want
               MessageBox.Show($"Dropped: {chair.Name} from {sourceName} at {timestamp}");



                Point pos = e.GetPosition(MyCanvas);


                Label myLabel = new Label
                {
                    Content = sourceName,
                    Background = Brushes.LightYellow,
                    Padding = new Thickness(5),
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1)
                 
                };
                // Position it on the canvas
                Canvas.SetLeft(myLabel, pos.X);
                Canvas.SetTop(myLabel, pos.Y);
                myLabel.Content = sourceName;
                // Add to canvas
                MyCanvas.Children.Add(myLabel);
            }
            // Create UI representation...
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
