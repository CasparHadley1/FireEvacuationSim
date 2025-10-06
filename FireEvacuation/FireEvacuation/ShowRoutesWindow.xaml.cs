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
using System.Windows.Shapes;

namespace FireEvacuation
{
    /// <summary>
    /// Interaction logic for ShowRoutesWindow.xaml
    /// </summary>
    public partial class ShowRoutesWindow : Window
    {
        List<String> Route;
        public ShowRoutesWindow(int ID,List<string> route)
        {
            InitializeComponent();
            Title = "Route for evacuee: " + ID.ToString();
            Route = route;
        }

        private void SRW_Loaded(object sender, RoutedEventArgs e)
        {
            //outputs each node of the route
            for (int i = 0; i < Route.Count - 1; i++)
            {
                RouteBox.Text += Route[i] + " -> ";
            }
            RouteBox.Text += Route[Route.Count - 1];
        }
    }
}
