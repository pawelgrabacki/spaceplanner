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
using System.Text.Json;
using System.IO;
using static spaceplanner.MainWindow;


namespace spaceplanner.View.UserControls
{
    /// <summary>
    /// Logika interakcji dla klasy Viewport.xaml
    /// </summary>
    public partial class Viewport : UserControl
    {


        public class FurnitureItemData
        {
            public string Name { get; set; }
            public string ImagePath { get; set; }
            public double X { get; set; }
            public double Y { get; set; }
        }

        private bool isDragging = false;
        private Point clickPosition;
        private UIElement draggedElement;
        public Viewport()
        {


            InitializeComponent();


            //MyCanvas.SizeChanged += MyCanvas_SizeChanged;




        }

        private void MyCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateBlueRectPosition();
        }

        private void UpdateBlueRectPosition()
        {
            double canvasWidth = MyCanvas.ActualWidth;
            double rectWidth = BlueRect.Width;
            Canvas.SetLeft(BlueRect, canvasWidth - rectWidth);
            Canvas.SetTop(BlueRect, 0); // Always top
        }

      
        /// /////////// Drag & Rotate ///////////////////////////
   

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            draggedElement = sender as UIElement;
            clickPosition = e.GetPosition(MyCanvas);
            isDragging = true;
            draggedElement.CaptureMouse();

            if (e.RightButton == MouseButtonState.Pressed)
            {
                // Get current transform or create a new one
                RotateTransform rotateTransform;

                // Check if the element already has a RenderTransform and it's a RotateTransform
                if (draggedElement.RenderTransform is RotateTransform existingTransform)
                {
                    rotateTransform = existingTransform;
                }
                else
                {
                    rotateTransform = new RotateTransform(0);
                    draggedElement.RenderTransform = rotateTransform;

                    // Optional: Set the rotation center to the middle of the element
                    draggedElement.RenderTransformOrigin = new Point(0.5, 0.5);
                }

                // Increase angle by 90 degrees
                rotateTransform.Angle = (rotateTransform.Angle + 90) % 360;
            }



        }




        private void Image_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && draggedElement != null)
            {
                Point currentPosition = e.GetPosition(MyCanvas);

                double offsetX = currentPosition.X - clickPosition.X;
                double offsetY = currentPosition.Y - clickPosition.Y;

                double newLeft = Canvas.GetLeft(draggedElement) + offsetX;
                double newTop = Canvas.GetTop(draggedElement) + offsetY;

                Canvas.SetLeft(draggedElement, newLeft);
                Canvas.SetTop(draggedElement, newTop);

                clickPosition = currentPosition;
            }
        }




        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (isDragging && draggedElement != null)
            {
                isDragging = false;
                draggedElement.ReleaseMouseCapture();
                draggedElement = null;

                
            }
        }


        private void RectangleMouseMove(object sender, MouseEventArgs e) {
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                DragDrop.DoDragDrop(MyRectf, MyRectf, DragDropEffects.Move);
            }

        
        }

public void SaveLayoutToFile(string filePath)
    {
        List<FurnitureItemData> items = new List<FurnitureItemData>();

        foreach (UIElement child in MyCanvas.Children)
        {
            if (child is Image img && img.Tag is Chair chair)
            {
                items.Add(new FurnitureItemData
                {
                    Name = chair.Name,
                    ImagePath = chair.ImagePath,
                    X = Canvas.GetLeft(img),
                    Y = Canvas.GetTop(img)
                });
            }
        }

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(items, options);
        File.WriteAllText(filePath, json);
    }

        private void Canvas_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(UIElement)))
            {
                // Don't add it to the canvas
                e.Handled = true;
            }

            Mouse.OverrideCursor = null;
        }


        /// ////////////////////////////////// Rectangle drop////////////////////////

        private void Rectangle_Drop(object sender, DragEventArgs e)
        {


            if (e.Data.GetDataPresent(typeof(UIElement)))
            {
                var element = e.Data.GetData(typeof(UIElement)) as UIElement;
                if (element != null)
                {
                    // Remove the item from its parent
                    var parent = VisualTreeHelper.GetParent(element) as Panel;
                    if (parent != null)
                    {
                        parent.Children.Remove(element);
                    }

                    // DO NOT add to canvas = item "disappears"
                }
            }

            e.Handled = true;

            if (e.Data.GetDataPresent(typeof(Chair)))
            {
                Chair chair = (Chair)e.Data.GetData(typeof(Chair));
                string sourceName = e.Data.GetData("SourceListBox") as string;
                string timestamp = e.Data.GetData("Timestamp") as string;

                Point pos = e.GetPosition(MyCanvas);

                Label myLabel = new Label
                {
                    Content = chair.Name,  
                    Background = Brushes.LightYellow,
                    Padding = new Thickness(5),
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1)

                };
                Image myImage = new Image
                {
                    Source = new BitmapImage(new Uri(chair.ImagePath, UriKind.RelativeOrAbsolute)),
                    Width = chair.Width,
                    Height = chair.Lenght,
                    Tag = chair.Tag
                };



                // Attach drag events
                myImage.MouseLeftButtonDown += Image_MouseLeftButtonDown;
                myImage.MouseMove += Image_MouseMove;
                myImage.MouseLeftButtonUp += Image_MouseLeftButtonUp;




                //Canvas.SetLeft(myLabel, pos.X);
                //Canvas.SetTop(myLabel, pos.Y);
                Canvas.SetLeft(myImage, pos.X);
                Canvas.SetTop(myImage, pos.Y);

               
                MyCanvas.Children.Add(myImage);
            }
        }

        // Create UI representation...

        public void CenterRectangle()
        {
            double canvasWidth = MyCanvas.ActualWidth;
            double canvasHeight = MyCanvas.ActualHeight;

            double rectWidth = MyRectf.Width;
            double rectHeight = MyRectf.Height;

            double left = (canvasWidth - rectWidth) / 2;
            double top = (canvasHeight - rectHeight) / 2;

            Canvas.SetLeft(MyRectf, left);
            Canvas.SetTop(MyRectf, top);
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
        private bool isMiddleDragging = false;
        private Point dragStartPoint;
        private double startLeft, startTop;


        private void MyRect_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.MiddleButton == MouseButtonState.Pressed)
            {
                isMiddleDragging = true;
                dragStartPoint = e.GetPosition(MyCanvas);

                // Store original rectangle position
                startLeft = Canvas.GetLeft(MyRectf);
                startTop = Canvas.GetTop(MyRectf);

                MyCanvas.CaptureMouse(); // lock mouse to canvas
            }
        }
        private void MyRect_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMiddleDragging)
            {
                Point current = e.GetPosition(MyCanvas);
                double offsetX = current.X - dragStartPoint.X;
                double offsetY = current.Y - dragStartPoint.Y;

                Canvas.SetLeft(MyRectf, startLeft + offsetX);
                Canvas.SetTop(MyRectf, startTop + offsetY);
            }
        }

        private void MyRect_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                isMiddleDragging = false;
                MyCanvas.ReleaseMouseCapture();
            }
        }



        private void Dragtest(object sender, MouseEventArgs e)
        {

            //BlueRect.ToolTip = "Dragging started at " + e.GetPosition(BlueRect);
            BlueRect.Fill = Brushes.Red;
            BlueRect.RenderTransform = new TranslateTransform(30, 0); // Move 30px right
        }
    }

}
