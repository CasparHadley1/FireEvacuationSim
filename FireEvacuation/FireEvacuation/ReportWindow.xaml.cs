using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Interaction logic for ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        //fields
        Simulation Sim;
        const int NodeLine = 7;
        const int EdgeLine = 764;
        const int EvacueeLine = 1419;
        const int LeftBoxLines = 27;
        bool fromFile = false;
        string FilePath = "";
        string week;
        string day;
        string period;
        TimeSpan SimTime;
        string BehaviourLevel;
        int MaxID = 0;

        //methods
        public ReportWindow(object sim)
        {
            InitializeComponent();
            Sim = (Simulation)sim;
            //Get data from current simulation
            FilePath = Sim.GetThisReport();

            StreamReader sr = new StreamReader(FilePath);
            //get week
            week = "Week " + sr.ReadLine();
            //get day
            day = Sim.GetDayName(Convert.ToInt32(sr.ReadLine()));
            //get period
            period = Sim.GetPeriod(Convert.ToInt32(sr.ReadLine()));
            //get simulation time
            SimTime = TimeSpan.FromSeconds(Convert.ToDouble(sr.ReadLine()));
            //get behaviour level
            BehaviourLevel = sr.ReadLine();
            sr.Close();
            SetSimInfoLbl();
        }

        public ReportWindow(object sim,string FileName)
        {
            InitializeComponent();
            fromFile = true;
            Sim = (Simulation)sim;
            //read data from file
            FilePath = FileName;
            StreamReader sr = new StreamReader(FilePath);
            //get week
            week = "Week " + sr.ReadLine();
            //get day
            day = Sim.GetDayName(Convert.ToInt32(sr.ReadLine()));
            //get period
            period = Sim.GetPeriod(Convert.ToInt32(sr.ReadLine()));
            //get simulation time
            SimTime = TimeSpan.FromSeconds(Convert.ToDouble(sr.ReadLine()));
            //get behaviour level
            BehaviourLevel = sr.ReadLine();
            sr.Close();
            SetSimInfoLbl();
        }


        private void ReportWindowCloseBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ShowEvacueesInfo(object sender, RoutedEventArgs e)
        {
            SubHeadingLbl.Text = "Evacuees:";

            //clear previous text
            SpecificInfoLbl.Text = "";
            GeneralInfoLblLeft.Text = "";
            GeneralInfoLblRight.Text = "";

            StreamReader sr = new StreamReader(FilePath);
            string line;
            for (int i = 1;i<EvacueeLine;i++)
            {
                //skips not relevant lines
                sr.ReadLine();
            }

            //fastest student
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "Fastest Students:  " + "\n";
            SpecificInfoLbl.Text += "Student ID:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "  Class:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "   Time Taken:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";

            //2nd fastest student
            sr.ReadLine();
            SpecificInfoLbl.Text += "Student ID:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "  Class:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "   Time Taken:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line)));

            SpecificInfoLbl.Text += "\n";
            SpecificInfoLbl.Text += "\n";

            //slowest student
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "Slowest Students:  " + "\n";
            SpecificInfoLbl.Text += "Student ID:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "  Class:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "   Time Taken:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";

            //2nd slowest student
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "Student ID:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "  Class:  " + line;
            line = sr.ReadLine();
            SpecificInfoLbl.Text += "   Time Taken:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";

            //All evacuees info
            //left text box
            for (int i = 0;i<LeftBoxLines;i++)
            {
                //fills left text box untill full
                //id
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "Evacuee:  " + line;
                //role
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += " (" + line + ")";
                //count
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  Count:  " + line;
                //start node
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  Start Point:  " + line;
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  End Point:  " + line;
                //class
                line = sr.ReadLine();
                if(line != "0")
                {
                    GeneralInfoLblLeft.Text += "  Class:  " + line;
                }
                //time taken
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  Time Taken:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";

                //skips route
                line = sr.ReadLine();
                for(int j = 0;j<Convert.ToInt32(line);j++)
                {
                    sr.ReadLine();
                }
            }

            //right text box
            while(!sr.EndOfStream)
            {
                //fills right text box with the rest of the evacuee data
                //id
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "Evacuee:  " + line;
                MaxID = Convert.ToInt32(line);
                //role
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += " (" + line + ")";
                //count
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  Count:  " + line;
                //start node
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  Start Point:  " + line;
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  End Point:  " + line;
                //class
                line = sr.ReadLine();
                if (line != "0")
                {
                    GeneralInfoLblRight.Text += "  Class:  " + line;
                }
                //time taken
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  Time Taken:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";

                //skips route
                line = sr.ReadLine();
                for (int j = 0; j < Convert.ToInt32(line); j++)
                {
                    sr.ReadLine();
                }
            }
            sr.Close();
        }

        private void ShowEdgesInfo(object sender, RoutedEventArgs e)
        {
            SubHeadingLbl.Text = "Paths: ";

            //clear previous text
            SpecificInfoLbl.Text = "";
            GeneralInfoLblLeft.Text = "";
            GeneralInfoLblRight.Text = "";

            StreamReader sr = new StreamReader(FilePath);
            string line;
            for (int i = 1; i < EdgeLine; i++)
            {
                //skips not relevant lines
                sr.ReadLine();
            }

            //3 edges with biggest delays
            for (int i = 0; i < 3; i++)
            {
                SpecificInfoLbl.Text += "Most disruptive paths:" + "\n";
                line = sr.ReadLine();
                SpecificInfoLbl.Text += line + " ~ ";
                line = sr.ReadLine();
                SpecificInfoLbl.Text += "Delay time caused:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";
            }

            //all edges info

            //left textbox
            for(int i = 0; i<LeftBoxLines;i++)
            {
                //fills left box untill full
                //Node A
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "Path from " + line;
                //Node B
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += " to " + line + " ~ ";
                //delay
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "Delay time caused:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line)));
                //evacuees passed through
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  Evacuees passed through:  " + line + "\n";
            }

            //right text box
            while(sr.Peek() != 'e')
            {
                //fills right text box with remaining edge information
                //Node A
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "Path from " + line;
                //Node B
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += " to " + line + " ~ ";
                //delay
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "Delay time caused:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line)));
                //evacuees passed through
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  Evacuees passed through:  " + line + "\n";
            }
            sr.Close();
        }

        private void ShowNodesInfo(object sender, RoutedEventArgs e)
        {
            SubHeadingLbl.Text = "Nodes: ";

            //clear previous text
            SpecificInfoLbl.Text = "";
            GeneralInfoLblLeft.Text = "";
            GeneralInfoLblRight.Text = "";

            StreamReader sr = new StreamReader(FilePath);
            string line;
            for (int i = 1; i < NodeLine; i++)
            {
                //skips not relevant lines
                sr.ReadLine();
            }

            //3 nodes with biggest delays
            SpecificInfoLbl.Text += "Most disruptive nodes:" + "\n";
            for (int i = 0; i < 3; i++)
            {
                SpecificInfoLbl.Text += "\n";
                line = sr.ReadLine();
                SpecificInfoLbl.Text += line + " ~ ";
                line = sr.ReadLine();
                SpecificInfoLbl.Text += "Delay time caused:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line))) + "\n";
            }

            //all nodes info

            //left text box
            for(int i = 0; i<LeftBoxLines;i++)
            {
                //fills left text box untill full
                //Node Text
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += line;
                //Is room
                line = sr.ReadLine();
                if (GeneralInfoLblLeft.Text.Length >= 30)
                {
                    if (!GeneralInfoLblLeft.Text.Substring(GeneralInfoLblLeft.Text.Length - 30).Contains("Room") && Convert.ToBoolean(Convert.ToInt32(line)))
                    {
                        GeneralInfoLblLeft.Text += " (Room) ~ ";
                    }
                    else
                    {
                        GeneralInfoLblLeft.Text += " ~ ";
                    }
                }
                else if(!GeneralInfoLblLeft.Text.Contains("Room") && Convert.ToBoolean(Convert.ToInt32(line)))
                {
                    GeneralInfoLblLeft.Text += " (Room) ~ ";
                }
                else
                {
                    GeneralInfoLblLeft.Text += " ~ ";
                }
                //Initial population
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "Initial Population:  " + line;
                //Delay
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  Delay time caused:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line)));
                //Evacuees passed
                line = sr.ReadLine();
                GeneralInfoLblLeft.Text += "  Evacuees passed through:  " + line + "\n";
            }

            //right text box
            while(sr.Peek() != 'E')
            {
                //fills right text box with the remaining node info
                //Node Text
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += line;
                //Labels the node as a room if it is not already in the text
                line = sr.ReadLine();
                if (GeneralInfoLblRight.Text.Length >= 30)
                {
                    if (!GeneralInfoLblRight.Text.Substring(GeneralInfoLblRight.Text.Length - 30).Contains("Room") && Convert.ToBoolean(Convert.ToInt32(line)))
                    {
                        GeneralInfoLblRight.Text += " (Room) ~ ";
                    }
                    else
                    {
                        GeneralInfoLblRight.Text += " ~ ";
                    }
                }
                else if (!GeneralInfoLblRight.Text.Contains("Room") && Convert.ToBoolean(Convert.ToInt32(line)))
                {
                    GeneralInfoLblRight.Text += " (Room) ~ ";
                }
                else
                {
                    GeneralInfoLblRight.Text += " ~ ";
                }
                //Initial population
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "Initial Population:  " + line;
                //Delay
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  Delay time caused:  " + GetTimeFromMinutes(TimeSpan.FromSeconds(Convert.ToDouble(line)));
                //Evacuees passed
                line = sr.ReadLine();
                GeneralInfoLblRight.Text += "  Evacuees passed through:  " + line + "\n";
            }
            sr.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowEvacueesInfo(sender, e);
        }

        private string GetTimeFromMinutes(TimeSpan t)
        {
            string[] tSplit = t.TotalMinutes.ToString().Split('.');
            try
            {
                return tSplit[0].PadLeft(2,'0') + ":" + (Convert.ToInt32(tSplit[1]) * 60 / 100).ToString().PadRight(2,'0');
            }
            catch
            {
                return (t.TotalMinutes.ToString().PadLeft(2,'0') + ":").PadRight(5,'0');
            }
            
        }

        private void SetSimInfoLbl()
        {
            SimInfoLbl.Text = day + "  " + week + "  " + period + "    Simulation Time:  " + GetTimeFromMinutes(SimTime) + "    Behaviour Level:  " + BehaviourLevel;
        }

        private void RoutesBtn_Click(object sender, RoutedEventArgs e)
        {
            RoutesWindow RouteDialog = new RoutesWindow(MaxID);
            RouteDialog.ShowDialog();
            if(RouteDialog.DialogResult == true)
            {
                ShowRoute(RouteDialog.ID);
            }
        }

        private void ShowRoute(int ID)
        {
            string line;
            List<string> Route = new List<String>();
            StreamReader sr = new StreamReader(FilePath);
            for (int i = 1; i < EvacueeLine + 12; i++)
            {
                //skips not relevant lines
                sr.ReadLine();
            }
            //iterates to find relevant evacuee information
            while(!sr.EndOfStream)
            {
                line = sr.ReadLine();
                if(line == ID.ToString())
                {
                    //skips to route information
                    for (int i = 0; i < 7; i++)
                    {
                        line = sr.ReadLine();
                    }
                    for (int j = 0; j < Convert.ToInt32(line); j++)
                    {
                        Route.Add(sr.ReadLine());
                    }
                    break;
                }
                else
                {
                    //skips to next ID
                    for(int i = 0;i<7;i++)
                    {
                        line = sr.ReadLine();
                    }
                    for (int j = 0; j < Convert.ToInt32(line); j++)
                    {
                        sr.ReadLine();
                    }
                }
            }
            sr.Close();
            ShowRoutesWindow showRoutesWindow = new ShowRoutesWindow(ID, Route);
            showRoutesWindow.Show();
        }

        private void ReportWindowSaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if(!fromFile)
            {
                Sim.SaveReport();
            }
            else
            {
                MessageBox.Show(this, "File already saved.", "Error saving file");
            }
        }
    }
}
