using spaceplanner.View.UserControls;
using System;
using System.Diagnostics;
using System.IO;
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
    public partial class MainWindow : Window
    {

        private DispatcherTimer _timer;
       
        
        
        public MainWindow()
        {


            InitializeComponent();
            OnLoad();
            InitializeTimer();

            


           





            string footerX = Footer.XText;
            Footer.YText = "YY";
            Footer.ZText = "ZZ";

            string dimmX = MenuBar.dimmX;
            string dimmY = MenuBar.dimmY;


        }

        /////////////////////////////////////////// Updates every 1 second //////////////////////////////////////////






        private void Timer_Tick(object sender, EventArgs e)
        {
            string[] items = { "a", "b", "c", "d", "e", "f" };
            foreach (var item in items)
            {
                SideBar.MyListbox.Items.Add(item);
                // Sidebar.MyListBox.Items.Add(item);
            }
            tesx.Text = DateTime.Now.ToString();//tests
            tesb.Text = MenuBar.dimmX;//tests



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


        ////////////////////////////////////////////////////////////////////
        //





    }

        
    
}