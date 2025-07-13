using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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
using static System.Formats.Asn1.AsnWriter;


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
            public double Width { get; set; }    // 👈 NEW
            public double Height { get; set; }   // 👈 NEW
            public double Rotation { get; set; }
            public double Scale { get; set; }    // 👈 NEW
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


        private void RectangleMouseMove(object sender, MouseEventArgs e)
        {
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

            if (draggedElement is UIElement elementToRemove)
            {
                MyCanvas.Children.Remove(elementToRemove);
            }
        }










        public List<FurnitureItemData> ExtractFurnitureItems(Canvas canvas)
        {
            var items = new List<FurnitureItemData>();

            foreach (UIElement element in canvas.Children)
            {
                if (element is Image image)
                {
                    double x = Canvas.GetLeft(image);
                    double y = Canvas.GetTop(image);
                    double rotation = 0;
                    double scale = 1;

                    if (image.RenderTransform is RotateTransform rt)
                        rotation = rt.Angle;
                    else if (image.RenderTransform is TransformGroup tg)
                    {
                        var rotate = tg.Children.OfType<RotateTransform>().FirstOrDefault();
                        var scaleTf = tg.Children.OfType<ScaleTransform>().FirstOrDefault();
                        if (rotate != null) rotation = rotate.Angle;
                        if (scaleTf != null) scale = scaleTf.ScaleX;
                    }

                    string name = image.Tag?.ToString() ?? "Unnamed";
                    string path = image.Source is BitmapImage bmp ? bmp.UriSource?.ToString() : "";

                    items.Add(new FurnitureItemData
                    {
                        Name = name,
                        ImagePath = path,
                        X = x,
                        Y = y,
                        Width = image.Width,
                        Height = image.Height,
                        Rotation = rotation,
                        Scale = scale
                    });
                }
            }

            return items;
        }

        public void SaveFurnitureLayout(List<FurnitureItemData> items, string filePath)
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }








        /// ////////////////////////////////// Rectangle drop////////////////////////

        private void Rectangle_Drop(object sender, DragEventArgs e)
        {
            // Remove old item if it's being redragged
            if (e.Data.GetDataPresent(typeof(UIElement)))
            {
                var element = e.Data.GetData(typeof(UIElement)) as UIElement;
                if (element != null)
                {
                    var parent = VisualTreeHelper.GetParent(element) as Panel;
                    parent?.Children.Remove(element);
                }
            }

            e.Handled = true;

            // Handle Chair drop
            if (e.Data.GetDataPresent(typeof(Chair)))
            {
                Chair chair = (Chair)e.Data.GetData(typeof(Chair));
                string sourceName = e.Data.GetData("SourceListBox") as string;
                string timestamp = e.Data.GetData("Timestamp") as string;

                // Position relative to MyRectf (white canvas)
                Point pos = e.GetPosition(MyRectf);

                Image myImage = new Image
                {
                    Source = new BitmapImage(new Uri(chair.ImagePath, UriKind.RelativeOrAbsolute)),
                    Width = chair.Width,
                    Height = chair.Lenght,
                    Tag = chair.Name, // Save Name for JSON
                    RenderTransformOrigin = new Point(0.5, 0.5)
                };

                // Attach drag handlers
                myImage.MouseLeftButtonDown += Image_MouseLeftButtonDown;
                myImage.MouseMove += Image_MouseMove;
                myImage.MouseLeftButtonUp += Image_MouseLeftButtonUp;

                // Position
                Canvas.SetLeft(myImage, pos.X);
                Canvas.SetTop(myImage, pos.Y);

                // ✅ Add to MyRectf (not MyCanvas!)
                MyRectf.Children.Add(myImage);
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

        public void FitScreen()
        {
            if (MyRectf.RenderTransform is TransformGroup group)
            {
                var scale = group.Children.OfType<ScaleTransform>().FirstOrDefault();
                var translate = group.Children.OfType<TranslateTransform>().FirstOrDefault();

                if (scale != null)
                {
                    scale.ScaleX = 1;
                    scale.ScaleY = 1;
                }

                if (translate != null)
                {
                    translate.X = 0;
                    translate.Y = 0;
                }
            }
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

















        private void Json(object sender, RoutedEventArgs e)
        {
            string appDataFolder = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SpacePlanner2D");
            var items = ExtractFurnitureItems(MyRectf);
            Directory.CreateDirectory(appDataFolder);

            string filePath = System.IO.Path.Combine(appDataFolder, "layout.json");

            string json = JsonSerializer.Serialize(items, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }





        private bool isDragginga = false;
        private Point lastMousePos;

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                isDragginga = true;
                lastMousePos = e.GetPosition(this);
                MyRectf.CaptureMouse();
                e.Handled = true;
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragginga && Mouse.MiddleButton == MouseButtonState.Pressed)
            {
                Point currentPos = e.GetPosition(this);
                Vector delta = currentPos - lastMousePos;

                CanvasTranslate.X += delta.X;
                CanvasTranslate.Y += delta.Y;

                lastMousePos = currentPos;
            }
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                isDragginga = false;
                MyRectf.ReleaseMouseCapture();
                e.Handled = true;
            }
        }




















        private void LoadJson(object sender, RoutedEventArgs e)
        {
            string appDataFolder = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SpacePlanner2D");

            string filePath = System.IO.Path.Combine(appDataFolder, "layout.json");

            LoadFurnitureLayoutFromJson(filePath);
        }






        public void LoadFurnitureLayoutFromJson(string filePath)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Layout file not found.");
                return;
            }

            string json = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<FurnitureItemData>>(json);

            if (items == null || items.Count == 0)
            {
                MessageBox.Show("No items in layout.");
                return;
            }

            MyRectf.Children.Clear();

            foreach (var item in items)
            {


                string fullImagePath = System.IO.Path.Combine(
       AppDomain.CurrentDomain.BaseDirectory,
       item.ImagePath.TrimStart('/').Replace("/", System.IO.Path.DirectorySeparatorChar.ToString())
   );

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(fullImagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                var image = new Image
                {
                    Source = bitmap,
                    Width = item.Width,
                    Height = item.Height,
                    Tag = item.Name,
                    RenderTransformOrigin = new Point(0.5, 0.5)
                };

                // Apply rotation and scale
                var transformGroup = new TransformGroup();
                transformGroup.Children.Add(new RotateTransform(item.Rotation));
                transformGroup.Children.Add(new ScaleTransform(item.Scale, item.Scale));
                image.RenderTransform = transformGroup;

                // Enable dragging
                image.MouseLeftButtonDown += Image_MouseLeftButtonDown;
                image.MouseMove += Image_MouseMove;
                image.MouseLeftButtonUp += Image_MouseLeftButtonUp;

                // Place the image on canvas
                Canvas.SetLeft(image, item.X);
                Canvas.SetTop(image, item.Y);
                MyRectf.Children.Add(image);
            }
        }


    }
}
