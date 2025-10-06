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
    /// Interaction logic for bWindow.xaml
    /// </summary>
    public partial class bWindow : Window
    {
        private int bLevel;
        public bWindow(int BLevel)
        {
            InitializeComponent();
            bLevel = BLevel;
        }


        private void bSlider_Loaded(object sender, RoutedEventArgs e)
        {
            //sets slider value to current behaviour level
            Slider thisSlider = (Slider)sender;
            thisSlider.Value = bLevel;
        }

        private void bLevelTxt_Loaded(object sender, RoutedEventArgs e)
        {
            //sets text box text to current behaviour level
            bLevelTxt.Content = bLevel.ToString();
        }

        private void bSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            //sets new behaviour level to the new slider value
            bLevel = Convert.ToInt32(bSlider.Value);
            bLevelTxt.Content = bLevel.ToString();
        }

        public int getValue()
        {
            //returns new behaviour level
            return bLevel;
        }

        private void ConfirmBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
