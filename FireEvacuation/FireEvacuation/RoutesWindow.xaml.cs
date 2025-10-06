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
    /// Interaction logic for RoutesWindow.xaml
    /// </summary>
    public partial class RoutesWindow : Window
    {
        public int ID;
        private int Max;
        public RoutesWindow(int max)
        {
            InitializeComponent();
            Max = max;
        }

        private void ConfirmBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ID = Convert.ToInt32(InputIDBox.Text);
                if(ID >= 0 && ID <= Max)
                {
                    DialogResult = true;
                    this.Close();
                }
                else
                {
                    InputIDBox.Background = Brushes.Red;
                    InputIDBox.Opacity = 0.5;
                }
            }
            catch
            {
                InputIDBox.Background = Brushes.Red;
                InputIDBox.Opacity = 0.5;
            }

        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}
