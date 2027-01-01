using spaceplanner.View.UserControls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using static spaceplanner.MainWindow;

namespace spaceplanner
{
   // 15939 Paweł Grabacki
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        private string _color;
        public string color
        {
            get => _color;
            set
            {
                _color = value;
                OnPropertyChanged(nameof(color));
            }

        }

        private double _Scale = 1;
        public double Scale
        {
            get => _Scale;
            set
            {
                // Clamp between 0.2 and 4.0
                double clamped = Math.Max(0.2, Math.Min(4.0, value));

                if (Math.Abs(_Scale - clamped) > 0.0001)
                {
                    _Scale = clamped;
                    OnPropertyChanged(nameof(Scale));
                }
            }
        }



        private double _MousePosX;
        public double MousePosX
        {
            get => _MousePosX;
            set
            {
                _MousePosX = value;
                OnPropertyChanged(nameof(MousePosX));
            }

        }

        private double _MousePosY;
        public double MousePosY
        {
            get => _MousePosY;
            set
            {
                _MousePosY = value;
                OnPropertyChanged(nameof(MousePosY));
            }

        }

        
        /// //////////////////////////////////////////////////// GLOBAL Variables////////////////////////////////////////////////



        private int _Number;
        public int Number
        {
            get { return _Number; }
            set
            {
                if (_Number != value)
                {
                    _Number = value;
                    OnPropertyChanged();
                }
            }

        }

        /// /////////////////////////////////////////////////////////

        private int _SizeX = 600;
        public int SizeX
        {
            get { return _SizeX; }
            set
            {
                int maxAllowed = 1000; // for example
                int clampedValue = Math.Min(value, maxAllowed);

                if (_SizeX != clampedValue)
                {
                    _SizeX = clampedValue;
                    OnPropertyChanged();
                }
            }
        }

        /// /////////////////////////////////////////////////////////
        private int _SizeY = 600;
        public int SizeY
        {
            get { return _SizeY; }
            set
            {
                int maxAllowed = 1000; // for example
                int clampedValue = Math.Min(value, maxAllowed);

                if (_SizeY != clampedValue)
                {
                    _SizeY = clampedValue;
                    OnPropertyChanged();
                }
            }
        }

      



     

        /// /////////////////////////////////////////////////////////////
        public class Chair
        {
            public string Name { get; set; }
            public int Width { get; set; }

            public int Lenght { get; set; }
            public string Color { get; set; }
            public string ImageIconPath { get; set; }
            public string ImagePath { get; set; }
            public string OriginalImagePath { get; set; }
            public double Rotation { get; set; }
            public double Scale { get; set; }
            public string Tag { get; set; }

        }
        private DispatcherTimer _timer;

        
        public ObservableCollection<Chair> Chairs { get; set; }
        public MainWindow()


        {
            

            InitializeComponent();

            MenuBar.CenterRectangleRequested += () =>
            {
                Viewport.CenterRectangle(); // Viewport method
            };


            MenuBar.ClearCanvasRequested += () =>
            {
                Viewport.ClearCanvas(); // Viewport method
            };

            MenuBar.JsonRequested += () =>
            {
                Viewport.Json(); // Viewport method
            };


            MenuBar.LoadJsonRequested += () =>
            {
                Viewport.LoadJson(); // Viewport method
            };

            MenuBar.ResetScaleRequested += () =>
             {
                 ResetScale();
                 
             };
            OnLoad();
            InitializeTimer();


           

            Chairs = new ObservableCollection<Chair>
    {
        new Chair { Name = "Office Chair", Width = 100, Lenght=100, Color = "Red", ImageIconPath  = "/View/Assets/Office_Chair_01.png", Scale = 1, ImagePath = "/View/Assets/Officechair_TopView.png", OriginalImagePath = "/View/Assets/Officechair_TopView.png", Tag="chair" },
        new Chair { Name = "Desk", Width = 150, Lenght=150, Color = "Blue", ImageIconPath  = "/View/Assets/Office_Desk.png", Scale = 1, ImagePath = "/View/Assets/Desk_TopView.png",Tag="chair2"},
        new Chair { Name = "Table", Width = 150, Lenght=150, Color = "Blue", ImageIconPath  = "/View/Assets/Table_01.png", Scale = 1, ImagePath = "/View/Assets/Table_TopView.png",Tag="chair3"},
        new Chair { Name = "Bed", Width = 200, Lenght=200, Color = "Blue", ImageIconPath  = "/View/Assets/Bed_01.png",  Scale = 1, ImagePath = "/View/Assets/Bed_TopView.png",Tag="chair4" },
        new Chair { Name = "Couch", Width = 200, Lenght=200, Color = "Blue", ImageIconPath  = "/View/Assets/Couch_01.png",  Scale = 1, ImagePath = "/View/Assets/Couch_TopView.png", Tag="chair4" },
        new Chair { Name = "Armchair", Width = 100, Lenght=100, Color = "Blue", ImageIconPath  = "/View/Assets/ArmChair_01.png", Scale = 1, ImagePath = "/View/Assets/Armchair_TopView.png", Tag="chair4" },
        
            };
        
            DataContext = this; // Bind DataContext to this window





        

          
        }
        private void CenterRectangle_Click(object sender, RoutedEventArgs e)
        {
            Viewport.CenterRectangle(); // Your method
        }


        private void FitScreen_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("aa");
        }






        private void ClearCanvas(object sender, RoutedEventArgs e)
        {
            Viewport.ClearCanvas();
        }



        private void MyCanvas_MouseEnter(object sender, MouseWheelEventArgs e)
        {
            double zoomStep = 0.1;
            if (e.Delta > 0)
                Scale += zoomStep;
            else
                Scale = Math.Max(0.1, Scale - zoomStep); // Prevent zooming out too far
        }




        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void CenterRectangle_Click(object sender, RoutedEventArgs e)
        {
            Viewport.CenterRectangle(); // Your method
            
        }


        private void ClearCanvas(object sender, RoutedEventArgs e)
        {
            Viewport.ClearCanvas(); // Your method
            Scale = 3;
        }

        private void SaveJSON(object sender, RoutedEventArgs e)
        {
            Viewport.Json(); // Your method
        }

        private void LoadJson(object sender, RoutedEventArgs e)
        {
            Viewport.LoadJson(); // Your method
        }

        private void ResetScale()
            {

            Scale = 1.0;

        }
        




        /////////////////////////////////////////// Updates every 1 second //////////////////////////////////////////

        private void MyCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point pos = e.GetPosition(Viewport.MyCanvas);
            MousePosX = pos.X;
            MousePosY = pos.Y;
            Debug.WriteLine($"Mouse: X={MousePosX}, Y={MousePosY}");
        }

    
      

        private void Timer_Tick(object sender, EventArgs e)
        {

            //tesx.Text = DateTime.Now.ToString();//tests
            // tesb.Text = MenuBar.dimmX;//tests

            





        }




        /////////////////////////////////////////// Run on startup///////////////////////////////////////////

        private void OnLoad()
        {
           // MessageBox.Show("Hi");
        }

        /////////////////////////////////////////// Timer///////////////////////////////////////////

        private void InitializeTimer() 
        {
            if (_timer == null)
            {
                _timer = new DispatcherTimer();
                _timer.Interval = TimeSpan.FromSeconds(1); // run every 1 second
                _timer.Tick += Timer_Tick;
            }

            _timer.Start(); // start the timer


        }

       




 


    
        /// ///////////////////////////////////////////////////////////////////////

      

        private void LoadFromJson_Click(object sender, RoutedEventArgs e)
        {
        }

        private void SideBar_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void Viewport_Loaded(object sender, RoutedEventArgs e)
        {

        }

       



        ////////////////////////////////////////////////////////////////////
        //






    }

        
    
}