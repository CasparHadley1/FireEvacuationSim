using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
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

namespace FireEvacuation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private bool isSetUp = false;
        private Simulation thisSim;

        private Dictionary<int, TextBlock> NodesDict;
        

        //instantiate simulation class
        private void MainWindow1_Loaded(object sender, RoutedEventArgs e)
        {
            if (!isSetUp)
            {
                thisSim = new Simulation(this);
                isSetUp = true;
            }
            //dictionary connecting key node IDs to the relevant text box
            NodesDict = new Dictionary<int, TextBlock>
            {
                {1,BastilleTopText },
                {2,BastilleTopText },
                {3,Rooms4and5Text },
                {4,Rooms4and5Text },
                {6,Rooms7and8Text },
                {7,Rooms7and8Text },
                {74,Rooms7and8Text },
                {8,ChurchillTopText },
                {9,ChurchillTopText },
                {11,MathsRoomsLeftText },
                {12,MathsRoomsLeftText },
                {13,MathsRoomsLeftText },
                {14,MathsRoomsLeftText },
                {15,MathsRoomsLeftText },
                {16,MathsRoomsRightText},
                {17,MathsRoomsRightText},
                {18,BusinessArtRoomsText },
                {19,BusinessArtRoomsText },
                {20,BusinessArtRoomsText },
                {21,BusinessArtRoomsText },
                {22,BusinessArtRoomsText },
                {23,BusinessArtRoomsText },
                {24,BusinessArtRoomsText },
                {25,Rooms26and27Text },
                {26,Rooms26and27Text },
                {27,Rooms28and29Text },
                {28,Rooms28and29Text },
                {31,Rooms32to35Text },
                {32,Rooms32to35Text },
                {33,Rooms32to35Text },
                {34,Rooms32to35Text },
                {35,Rooms36and37Text },
                {36,Rooms36and37Text },
                {37,Rooms38to41Text },
                {38,Rooms38to41Text },
                {39,Rooms38to41Text },
                {40,Rooms38to41Text },
                {41,NewtonDownstairsText },
                {42,NewtonDownstairsText },
                {43,NewtonDownstairsText },
                {44,NewtonDownstairsText },
                {45,NewtonDownstairsText },
                {46,NewtonDownstairsText },
                {47,NewtonUpstairsText },
                {48,NewtonUpstairsText },
                {49,NewtonUpstairsText },
                {50,NewtonUpstairsText },
                {51,NewtonUpstairsText },
                {52,NewtonUpstairsText },
                {53,TuringText },
                {54,TuringText },
                {59,GlobeRoomsText },
                {60,GlobeRoomsText },
                {61,GlobeRoomsText },
                {62,GlobeRoomsText },
                {63,GlobeRoomsText },
                {64,GlobeRoomsText },
                {69,MusicText },
                {70,MusicText },
                {71,MusicText },
                {72,MusicText },
                {75,PavillionText },
                {76,GymText },
                {77,SportsHallText },
                {78,LibraryText },
                {79,ReceptionText },
                {81,MainHallText },
                {86,GlobeMidText },
                {90,MathsCenterText },
                {93,ChurchillText },
                {96,GeographyText },
                {99,BastilleText },
                {101,TeeStairsText },
                {106,MusicDoorText },
                {102,StaffRoomText },
                {114,ScienceForkText },
                {128,CafeText },
                {148,CafeCarParkText },
                {133,SFCText },
                {150,PlayGroundRightText },
                {151,PlayGroundMidText },
                {152,PlayGroundLeftText },
                {153,CageRightText },
                {154,CageBackText },
                {155,CageLeftText },
                {145,CageMidText }
            };
            ResetDictionary();
            
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void DayChanged(object sender, RoutedEventArgs e)
        {
            //Updates the day and week when user changes it
            //can only be changed before the simulation has started
            if (!thisSim.isStarted())
            {
                MenuItem M = (MenuItem)sender;
                thisSim.SetDay(Convert.ToInt32(M.Name[3].ToString()));
                thisSim.SetWeek(Convert.ToInt32(M.Name[1].ToString()));
                UpdateDateTimeLabel();
            }
        }

        private void TimeChanged(object sender, RoutedEventArgs e)
        {
            //Updates the time when the user changes it
            //Can only be changed before the simulation has started
            if(!thisSim.isStarted())
            {
                MenuItem M = (MenuItem)sender;
                thisSim.SetTime(Convert.ToInt32(M.Name[1].ToString()));
                UpdateDateTimeLabel();
            }
        }

        private void SimSpeedChanged(object sender, RoutedEventArgs e)
        {
            //Updates the simulation speed when the user changes it
            //this can be done at anytime
            MenuItem M = (MenuItem)sender;
            thisSim.SetSimSpeed(Convert.ToDouble(M.Name.Substring(1)));
        }

        private void BehaviourBtn_Click(object sender, RoutedEventArgs e)
        {
            //allows the user to change the behaviour level if the simulation has not started
            if (!thisSim.isStarted())
            {
                //opens the Behaviour Window to allow the user to change the behaviour level
                bWindow BehaviourWindow = new bWindow(thisSim.GetBehaviourLevel());
                BehaviourWindow.ShowDialog();
                //changes the behaviour level if a value is selected in the behaviour window
                if (Convert.ToBoolean(BehaviourWindow.DialogResult))
                {
                    thisSim.SetBehaviourLevel(BehaviourWindow.getValue());
                }
            }
        }

        private void StartStopBtn_Click(object sender, RoutedEventArgs e)
        {
            //starts/stops the simulation, and toggles the red/green appearance of the behaviour button
            MenuItem thisBtn = (MenuItem)sender;
            if(thisSim.isRunning() && thisBtn != MenuStartBtn)
            {
                //pause simulation
                thisSim.toggleRunning(false);
                thisSim.PauseSimulation();
                StartStopIcon.Source = new BitmapImage(new Uri("greencircle.png", UriKind.RelativeOrAbsolute));
            }
            else if(thisBtn != MenuStopBtn)
            {
                //start simulation
                thisSim.toggleRunning(true);
                thisSim.StartSimulation();
                StartStopIcon.Source = new BitmapImage(new Uri("redcircle.png",UriKind.RelativeOrAbsolute));
            }
        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            //pauses and resets the simulation
            StartStopIcon.Source = new BitmapImage(new Uri("greencircle.png", UriKind.RelativeOrAbsolute));
            thisSim.PauseSimulation();
            thisSim.ResetSimulation();
        }



        private void DateTimeLabel_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateDateTimeLabel();
        }

        public void UpdateDateTimeLabel()
        {
            //gets the relevant day, week and time for the UI
            string period = thisSim.GetPeriod();
            string day = thisSim.GetDayName();
            string week = thisSim.GetWeek().ToString();
            string time = thisSim.GetTime().ToString();
            DateTimeTxt.Text = day + ", Week " + week + ", " + period + "    " + time;
        }


        private void OpenReportBtn_Click(object sender, RoutedEventArgs e)
        {
            //allows the use to select a report file (.evac) and open it in the report window
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Evacuation Report(*.evac)|*.evac";
            fileDialog.Title = "Select File";
            fileDialog.ShowDialog();
            if (fileDialog.FileName != "" && fileDialog.FileName.Contains(".evac"))
            {
                ReportWindow reportWindow = new ReportWindow(thisSim,fileDialog.FileName);
                reportWindow.Show();
            }
        }

        private void SaveReportBtn_Click(object sender, RoutedEventArgs e)
        {
            //the report can only be saved once the simulation has finished
            if (thisSim.isFinished())
            {
                thisSim.SaveReport();
            }
        }

        public void UpdateKeyNode(int ID,int Change)
        {
            //finds the relevant key node from the given node ID
            TextBlock current;
            if(NodesDict.TryGetValue(ID, out current))
            {
                if(current.Text == "")
                {
                    current.Text = Change.ToString();
                }
                else
                {
                    current.Text = (Convert.ToInt32(current.Text) + Change).ToString();
                    //increments the integer displayed by the given value 'change'. Can be positive or negative
                    if (Convert.ToInt32(current.Text) < 0)
                    {
                        current.Text = "0";
                    }
                }
            }            
        }

        public void ResetDictionary()
        {
            TextBlock current;
            foreach(KeyValuePair<int,TextBlock> node in NodesDict)
            {
                current = node.Value;
                current.Text = "0";
            }
        }
    }
}
