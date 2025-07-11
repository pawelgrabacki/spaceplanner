using spaceplanner.View.UserControls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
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
                _Scale = value;
                OnPropertyChanged(nameof(Scale));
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
        
        private int _SizeX = 1000;
        public int SizeX
        {
            get { return _SizeX; }
            set
            {
                if (_SizeX != value)
                {
                    _SizeX = value;
                    OnPropertyChanged();
                }
            }

        }

        /// /////////////////////////////////////////////////////////
        private int _SizeY = 1000;
        public int SizeY
        {
            get { return _SizeY; }
            set
            {
                if (_SizeY != value)
                {
                    _SizeY = value;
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
            public string ImagePath { get; set; }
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
            OnLoad();
            InitializeTimer();


           

            Chairs = new ObservableCollection<Chair>
    {
        new Chair { Name = "Office Chair", Width = 200, Lenght=200, Color = "Red", ImagePath = "/View/Assets/sample.png", Tag="chair" },
        new Chair { Name = "Desk", Width = 200, Lenght=400, Color = "Blue", ImagePath = "/View/Assets/sample.png", Tag="chair2"},
        new Chair { Name = "Table", Width = 50, Lenght=50, Color = "Blue", ImagePath = "/View/Assets/sample.png", Tag="chair3"},
        new Chair { Name = "Bookstand", Width = 50, Lenght=50, Color = "Blue", ImagePath = "/View/Assets/sample.png", Tag="chair4" },
    };
        
            DataContext = this; // Bind DataContext to this window





            Furniture asd = new Furniture("Chair");
            Furniture Table = new Furniture("Table");
            Furniture Sofa = new Furniture("Sofa");

            //tesb.Text = Chair.getName();




            Furniture[] items = { asd, Table, Sofa };



            foreach (Furniture item in items)
            {


                //SideBar.MyListbox.Items.Add(item.getName());
              //  SideBar.MyListbox.Items.Add(item.getImagePath());
               // SideBar.MyListbox.Items.Add(item.getRectangle());


                // Sidebar.MyListBox.Items.Add(item);
            }



           // double a = double.Parse(MenuBar.dimmX);
           // double b = double.Parse(MenuBar.dimmX);




            //string footerX = Footer.XText;
           // Footer.YText = "YY";
           // Footer.ZText = "ZZ";

            //string dimmX = MenuBar.dimmX;
            //string dimmY = MenuBar.dimmY;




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

        /////////////////////////////////////////// Updates every 1 second //////////////////////////////////////////

        private void MyCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point pos = e.GetPosition(Viewport.MyCanvas);
            MousePosX = pos.X;
            MousePosY = pos.Y;
            Debug.WriteLine($"Mouse: X={MousePosX}, Y={MousePosY}");
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.W)
            {
                // Move object up
                Debug.WriteLine("Pressed W");
            }
            else if (e.Key == Key.S)
            {
                Debug.WriteLine("Pressed S");
            }
        }
/*
        private void MWheel_KeyDown(object sender, MouseEventArgs e)
        {

            int delta = e.Delta;
            if (e.Delta > 0)
                ZoomTransform.ScaleX += 0.1;
            else
                ZoomTransform.ScaleX -= 0.1;

            ZoomTransform.ScaleY = ZoomTransform.ScaleX; // uniform scaling
        }
*/

      

        private void Timer_Tick(object sender, EventArgs e)
        {

            //tesx.Text = DateTime.Now.ToString();//tests
            // tesb.Text = MenuBar.dimmX;//tests

            





        }


        /////////////////////////////////////////// Run on startup///////////////////////////////////////////

        private void OnLoad()
        {
            string folder = System.IO.Path.Combine(
             Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
             "spaceplanner", "State");

            string filePath = System.IO.Path.Combine(folder, "footer_state.json");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("JSON file not found.");
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var data = JsonSerializer.Deserialize<FooterData>(json);

                if (data != null)
                {
                    //Footer.XText = data.XText;
                   // Footer.YText = data.YText;
                   // Footer.ZText = data.ZText;

                    //MessageBox.Show("Loaded from JSON!"); for debug only
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading JSON: {ex.Message}");
            }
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

       




        public class FooterData
        {
            public string XText { get; set; }
            public string YText { get; set; }
            public string ZText { get; set; }
        }
      




    
        /// ///////////////////////////////////////////////////////////////////////

        private void SaveToJson_Click(object sender, RoutedEventArgs e)
        {
            var data = new FooterData
            {
               // XText = Footer.XText,
               // YText = Footer.YText,
               // ZText = Footer.ZText
            };

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

            // Save to AppData or project folder
            string folder = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "spaceplanner", "State");

            Directory.CreateDirectory(folder);

            string filePath = System.IO.Path.Combine(folder, "footer_state.json");

            File.WriteAllText(filePath, json);

            ///MessageBox.Show("Saved to JSON!");
        }

        /// ///////////////////////////////////////////////////////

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