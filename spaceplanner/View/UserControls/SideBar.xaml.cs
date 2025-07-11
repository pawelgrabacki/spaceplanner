using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Claims;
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
using static System.Net.Mime.MediaTypeNames;

namespace spaceplanner.View.UserControls
{
    /// <summary>
    /// Logika interakcji dla klasy SideBar.xaml
    /// </summary>
    public partial class SideBar : UserControl
    {
    
        public SideBar()
        {
            InitializeComponent();

           
        }
        private Point _dragStartPoint;

        private void FurnitureList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
        }

        private object GetItemUnderMouse(ListBox listBox, Point point)
        {
            var element = listBox.InputHitTest(point) as DependencyObject;
            while (element != null && !(element is ListBoxItem))
                element = VisualTreeHelper.GetParent(element);

            return (element as ListBoxItem)?.DataContext;
        }


        private void FurnitureList_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Point currentPos = e.GetPosition(null);
                if (Math.Abs(currentPos.X - _dragStartPoint.X) > SystemParameters.MinimumHorizontalDragDistance ||
                    Math.Abs(currentPos.Y - _dragStartPoint.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    var listBox = sender as ListBox;
                    var item = GetItemUnderMouse(listBox, e.GetPosition(listBox));
                    if (item != null)
                    {
                        DragDrop.DoDragDrop(listBox, item, DragDropEffects.Copy);
                    }
                }
            }
        }

        
        private void ADD_Click(object sender, RoutedEventArgs e)
        {

            var popup = new PopupWindow();
            popup.Show();
        }
    }
}
