using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace spaceplanner.View.UserControls
{
    public partial class MenuBar : UserControl
    {
        public event Action CenterRectangleRequested;
        public event Action ClearCanvasRequested;
        public event Action JsonRequested;
        public event Action LoadJsonRequested;
        public event Action ResetScaleRequested;
        public MenuBar()
        {
            InitializeComponent();
        }


       

        private void SaveFile(object sender, RoutedEventArgs e)
        {
            SaveTextToFile();
        }

        private void SaveTextToFile()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Title = "Save your file",
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = "default_name.txt",
                DefaultExt = ".txt"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;

                // You can customize this text or get it from a TextBox etc.
                string content = "test";



                File.WriteAllText(filePath, content);

                MessageBox.Show($"File saved to:\n{filePath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OpenLink_Click(object sender, RoutedEventArgs e)
        {
            string url = "https://github.com/pawelgrabacki";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void OpenMessageBox(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Alpha 0.1");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CenterRectangleRequested.Invoke();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ClearCanvasRequested?.Invoke();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            JsonRequested?.Invoke();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            LoadJsonRequested?.Invoke();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            ResetScaleRequested?.Invoke();
        }
    }
}


