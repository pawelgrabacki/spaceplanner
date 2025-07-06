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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {


        public MainWindow()
        {
            InitializeComponent();


            string[] items = { "a", "b", "c", "d", "e", "f" };
            foreach (var item in items)
            {
                SideBar.MyListbox.Items.Add(item);
               // Sidebar.MyListBox.Items.Add(item);
            }





            string footerX = Footer.XText;
            Footer.YText = "YY";
            Footer.ZText = "ZZ";
        }

        public class FooterData
        {
            public string XText { get; set; }
            public string YText { get; set; }
            public string ZText { get; set; }
        }

        /// <summary>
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

            MessageBox.Show("Saved to JSON!");
        }

        /// ///////////////////////////////////////////////////////

        private void LoadFromJson_Click(object sender, RoutedEventArgs e)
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

                    MessageBox.Show("Loaded from JSON!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading JSON: {ex.Message}");
            }

           
            ////////////////////////////////////////////////////////////////////
            //

        }
    }
}