using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace spaceplanner
{
    internal class Furniture
    {
       
        private string Name = "";
        private string ImagePath = "";
        private double x;
        private double y;


        public Furniture(string a)

        {
            this.Name = a;
            this.ImagePath = "Assets/Favicon.ico";
            this.x = 100;
            this.y = 100;

        }

        public string getName()
        {

            return this.Name;
        }

        public string getImagePath()
        {

            return this.ImagePath;
        }
        public double getX()
        {

            return this.x;
        }
        public double getY()
        {

            return this.y;
        }

    

    }
}
