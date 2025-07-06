using spaceplanner.View.UserControls;
using System;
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
using static spaceplanner.MainWindow;

namespace spaceplanner
{
   // 15939 Paweł Grabacki
    public partial class MainWindow : Window, INotifyPropertyChanged
    {


    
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
        
        private int _SizeX = 300;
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
        private int _SizeY = 300;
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
     
        private DispatcherTimer _timer;



        public MainWindow()
        {


            
            this.DataContext = this;



            InitializeComponent();
            OnLoad();
            InitializeTimer();

            Furniture Chair = new Furniture("Chair");
            Furniture Table = new Furniture("Table");
            Furniture Sofa = new Furniture("Sofa");

            tesb.Text = Chair.getName();




            Furniture[] items = { Chair, Table, Sofa };



            foreach (Furniture item in items)
            {


                SideBar.MyListbox.Items.Add(item.getName());
                SideBar.MyListbox.Items.Add(item.getImagePath());
                SideBar.MyListbox.Items.Add(item.getName());


                // Sidebar.MyListBox.Items.Add(item);
            }



           // double a = double.Parse(MenuBar.dimmX);
           // double b = double.Parse(MenuBar.dimmX);




            string footerX = Footer.XText;
            Footer.YText = "YY";
            Footer.ZText = "ZZ";

            //string dimmX = MenuBar.dimmX;
            //string dimmY = MenuBar.dimmY;




        }
       
       


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /////////////////////////////////////////// Updates every 1 second //////////////////////////////////////////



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
                    Footer.XText = data.XText;
                    Footer.YText = data.YText;
                    Footer.ZText = data.ZText;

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
                XText = Footer.XText,
                YText = Footer.YText,
                ZText = Footer.ZText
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