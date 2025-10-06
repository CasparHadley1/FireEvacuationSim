using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;
using System.Windows.Threading;

namespace FireEvacuation
{
    class Simulation
    {
        //Fields
        private static Random rng = new Random();
        private static int NextEdgeID = 0;
        private static int NextNodeID = 0;
        private MainWindow MainWindow1;
        private Node[] Nodes = new Node[150];
        private Edge[] Edges = new Edge[162];
        private Node[] EPoints = new Node[6];
        private List<Evacuee> Evacuees = new List<Evacuee>();
        private int day = 1;
        private int week = 1;
        private int time = 0;
        private string[] Lcodes = { "Rg1", "Ls1", "Ls2", "Ls3", "Ls4", "Ls5", "Rg2" };
        private string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
        private TimeSpan[] times = { TimeSpan.FromHours(8.5), TimeSpan.FromHours(8.66), TimeSpan.FromHours(9.66), TimeSpan.FromHours(11), TimeSpan.FromHours(12), TimeSpan.FromHours(2), TimeSpan.FromHours(3) };
        private double SimSpeed = 1;
        private int BehaviourLevel = 10;
        private bool Running = false;
        private bool started = false;
        private bool finished = false;
        private int unassignedYTwelve;
        private int unassignedYThirteen;
        private int TimeElapsed = 0;
        private bool TimeChanged = false;
        private const int UpdateTimeInterval = 20;

        public DispatcherTimer clock = new DispatcherTimer();

        //Methods

        //From Main Window
        public Simulation(MainWindow mainWindow1)
        {
            MainWindow1 = mainWindow1;
            CreateGraph();
            FetchData();

            //configure clock
            clock.Interval = TimeSpan.FromMilliseconds(400);
            clock.IsEnabled = false;
            clock.Tick += new EventHandler(clock_tick);
        }

        private void CreateGraph()
        {
            //rooms:
            //Exceptions: 73 -> Food tech, 74 -> 07A, 75 -> Pavillion, 76 -> Gym, 77 -> Sports hall, 78 -> library
            for (int i = 0; i < 73; i++)
            {
                if(i == 53)
                {
                    Nodes[i] = new Room(this, ref NextNodeID, 100, false,"Room " + (i + 1).ToString());
                }
                else
                {
                    Nodes[i] = new Room(this, ref NextNodeID, 40, false,"Room " + (i + 1).ToString());
                }
            }
            //read nodes and edges data
            //create other nodes:
            StreamReader sr = new StreamReader("NodesAndEdges.csv");
            string[] row;
            row = sr.ReadLine().Split(',');
            bool nodesComplete = false;
            while (!sr.EndOfStream)
            {
                row = sr.ReadLine().Split(',');
                while (row[0] != "Text" && !nodesComplete)
                {
                    if (row[3] == "1")
                    {
                        Nodes[Convert.ToInt32(row[4])] = new Room(this, ref NextNodeID, Convert.ToInt32(row[1]), Convert.ToBoolean(Convert.ToInt32(row[2])), row[0]); 
                    }
                    else if (row[3] == "0")
                    {
                        Nodes[Convert.ToInt32(row[4])] = new Node(this, ref NextNodeID, row[0], Convert.ToInt32(row[1]), Convert.ToBoolean(Convert.ToInt32(row[2])));
                    }
                    row = sr.ReadLine().Split(',');
                }
                nodesComplete = true;
                //create edges:
                if (row[0]!="Text")
                {
                    Edges[Convert.ToInt32(row[6])] = new Edge(this, ref NextEdgeID, Convert.ToInt32(row[3]), Convert.ToInt32(row[4]), Convert.ToBoolean(Convert.ToInt32(row[5])), Convert.ToInt32(row[1]), Convert.ToInt32(row[2]), row[0]);
                }
                
            }
            sr.Close();

            CreateEvacuationPoints();
            SetKeyNodes();
        }

        private void CreateEvacuationPoints()
        {
            //creates evacuation points seperate to the rest of the graph
            EPoints[0] = new Node(this, ref NextNodeID, "E_PlaygroundRight", 200, true);
            EPoints[1] = new Node(this, ref NextNodeID, "E_PlaygroundMid", 200, true);
            EPoints[2] = new Node(this, ref NextNodeID, "E_PlaygroundLeft", 200, true);
            EPoints[3] = new Node(this, ref NextNodeID, "E_CageRight", 200, true);
            EPoints[4] = new Node(this, ref NextNodeID, "E_CageBack", 200, true);
            EPoints[5] = new Node(this, ref NextNodeID, "E_CageLeft", 200, true);
        }
        //fetch timetable data + populate rooms with initial data
        private void FetchData()
        {
            StreamReader sr = new StreamReader("timetable.csv");
            sr.ReadLine();
            string[] row;
            unassignedYTwelve = 0;
            unassignedYThirteen = 0;
            //lesson timestamp
            string ts;
            Room currentRoom;
            int rowCount = 1;

            //read until data starts to repeat
            while(rowCount < 3633) 
            {
                rowCount++;
                row = sr.ReadLine().Split(',');
                ts = row[1];
                if (ts[2] == Convert.ToChar(week.ToString()) && ts[5] == Convert.ToChar(day.ToString()) && ts.Substring(6,3) == Lcodes[time])
                {
                    //standard rooms
                    if ((row[3].Length == 2 || row[3].Length == 1) && row[3] != "FT" && row[3] != "HL")
                    {
                        currentRoom = (Room)Nodes[Convert.ToInt32(row[3]) - 1];
                        currentRoom.Populate(Convert.ToInt32(row[5]) + 1, Convert.ToInt32(row[5]), 1, row[4]);
                    }
                    //year 12 frees
                    else if (row[3] == "NOT-54")
                    {
                        unassignedYTwelve += Convert.ToInt32(row[5]);
                    }
                    //food tech
                    else if (row[3] == "FT")
                    {
                        currentRoom = (Room)Nodes[73];
                        currentRoom.Populate(Convert.ToInt32(row[5]) + 1, Convert.ToInt32(row[5]), 1, row[4]);
                    }
                    //room 7A
                    else if (row[3] == "07A")
                    {
                        currentRoom = (Room)Nodes[74];
                        currentRoom.Populate(Convert.ToInt32(row[5]) + 1, Convert.ToInt32(row[5]), 1, row[4]);
                    }
                    //main hall (EPQ)
                    else if (row[3] == "HL")
                    {
                        currentRoom = (Room)Nodes[81];
                    }
                    else
                    {
                        //pe
                        if (row[4].Substring(4, 2) == "Pe")
                        {
                            currentRoom = (Room)Nodes[75];
                            currentRoom.Populate(Convert.ToInt32(row[5]) + 1, Convert.ToInt32(row[5]), 1, row[4]);
                        }
                        //year 13 frees
                        else
                        {
                            unassignedYThirteen += Convert.ToInt32(row[5]);
                        }
                    }
                }
            }
            sr.Close();

            //adds untimetabled evacuees
            if (unassignedYThirteen + unassignedYTwelve != 0)
            {
                AssignSixthFormers();
            }
            GenerateSupportStaff();
        }

        private void AssignSixthFormers()
        {
            Room StudyRoom;
            //assigns sixth formers in free periods to the library, bottom of the sixth form center or cafe
            //year thirteens off-site:
            //30 to 60% of year 13 frees off-site
            unassignedYThirteen = rng.Next(3, 6) * unassignedYThirteen / 10;

            //year twelves to sfc:
            int count;
            StudyRoom = (Room)GetNodeFromText("SfcBottom");
            if (unassignedYTwelve > StudyRoom.GetCapacity())
            {
                count = StudyRoom.GetCapacity();
            }
            else
            {
                count = unassignedYTwelve;
            }
            unassignedYTwelve -= count;
            StudyRoom.Populate(count + 1, count, 1, "12/Zz");

            //year 13s to library:
            StudyRoom = (Room)GetNodeFromText("Library");
            if(unassignedYThirteen > StudyRoom.GetCapacity())
            {
                count = StudyRoom.GetCapacity();
                //ensures atleast 10 year 13s are in the cafe
                if (unassignedYThirteen - count < 10)
                {
                    count += (10 - count);
                }
            }
            else
            {
                //ensures atleast 10 year 13s are in the cafe
                count = unassignedYThirteen - 10;
            }
            unassignedYThirteen -= count;
            StudyRoom.Populate(count + 1, count, 1, "13/Zz");

            //left over year 12s to library:
            if (unassignedYTwelve != 0 && unassignedYThirteen == 0)
            {
                if (unassignedYTwelve > StudyRoom.GetCapacity() - count)
                {
                    count = StudyRoom.GetCapacity() - count;
                }
                else
                {
                    count = unassignedYTwelve;
                }
                unassignedYTwelve -= count;
                StudyRoom.Populate(count, count, 0, "12/Zz");
            }

            //year 13s to cafe
            StudyRoom = (Room)GetNodeFromText("Café");
            if(unassignedYThirteen != 0)
            {
                if (unassignedYThirteen > StudyRoom.GetCapacity())
                {
                    count = StudyRoom.GetCapacity();
                }
                else
                {
                    count = unassignedYThirteen;
                }
                unassignedYThirteen -= count;
                StudyRoom.Populate(count + 1, count, 1, "13/Zz");
            }

            //left over year 13s to sfc
            StudyRoom = (Room)GetNodeFromText("SfcBottom");
            if (unassignedYThirteen != 0)
            {
                if(unassignedYThirteen > StudyRoom.GetCapacity() - StudyRoom.GetEvacueeCount())
                {
                    count = StudyRoom.GetCapacity() - StudyRoom.GetEvacueeCount();
                }
                else
                {
                    count = unassignedYThirteen;
                }
                unassignedYThirteen -= count;
                if(count!= 0)
                {
                    StudyRoom.Populate(count, count, 0, "13/Zz");
                }
            }

            if (unassignedYThirteen + unassignedYTwelve != 0)
            {
                unassignedYThirteen = 0;
                unassignedYTwelve = 0;
            }
        }

        private void GenerateSupportStaff()
        {
            //generates cooking staff in servery
            Room CurrentRoom = (Room)Nodes[80];
            CurrentRoom.Populate(12, 0, 0, "servery");

            //generates reception staff in reception
            CurrentRoom = (Room)Nodes[79];
            CurrentRoom.Populate(10, 0, 0, "reception");

            //generates staff in staff room
            CurrentRoom = (Room)Nodes[102];
            CurrentRoom.Populate(20, 0, 0, "staff room");

            //generates staff in learning support if not in use
            CurrentRoom = (Room)Nodes[26];
            if(CurrentRoom.GetEvacueeCount() == 0)
            {
                CurrentRoom.Populate(5, 0, 0, "learning support");
            }
        }

        /// <summary>
        /// Calculates behaviour level using a normal distribution 
        /// + reflects probabilities of numbers < 0 or > 10 back
        /// onto the corresponding number between 1 and 10
        /// </summary>
        private void AssignBehaviourLevels()
        {
            Student S;
            double p;
            int sd = 3;
            double total;
            int j;
            double exp;
            double c = 1.0 / (sd * Math.Sqrt(2.0 * Math.PI));
            bool set = false;
            foreach(Evacuee e in Evacuees)
            {
                if(e.GetRole() == "Student")
                {
                    S = (Student)e;
                    p = rng.NextDouble();
                    total = 0;
                    set = false;
                    for(int i = 1; i<11;i++)
                    {
                        if(BehaviourLevel > 4)
                        {
                            j = 11 + Math.Abs(i - BehaviourLevel);
                        }
                        else
                        {
                            j = 0 - Math.Abs(i - BehaviourLevel);
                        }
                        exp = (-1.0 / 2.0) * Math.Pow(((i - BehaviourLevel) / sd), 2.0);
                        total += c * Math.Pow(Math.E, exp);
                        exp = (-1.0 / 2.0) * Math.Pow(((j - BehaviourLevel) / sd), 2.0);
                        total += c * Math.Pow(Math.E, exp);
                        if(p <= total)
                        {
                            S.SetBehaviourLevel(i);
                            set = true;
                            break;
                        }
                    }
                    if(!set)
                    {
                        S.SetBehaviourLevel(BehaviourLevel);
                    }
                }
            }
        }

        //gets routes for all evacuees
        public List<int> DSP(Evacuee e)
        {
            bool TargetFound = false;
            int current = -1;
            int min;
            int alt;
            int neighbour;

            //get evacuees current and target nodes
            int SourceID = e.GetCurrentLocation();
            int TargetID = e.GetTargetNode();

            //create lists
            int[] Dist = new int[Nodes.Count()];
            int[] Prev = new int[Nodes.Count()];
            List<int> NotVisited = new List<int>();

            for (int i = 0; i < Nodes.Count(); i++)
            {
                Dist[i] = int.MaxValue;
                Prev[i] = 0;
                if (!(e.isOutside() && !Nodes[i].isOutside()) && !Nodes[i].isBlocked())
                {
                    NotVisited.Add(i);
                }
            }
            if(!NotVisited.Contains(SourceID))
            {
                NotVisited.Add(SourceID);
            }
            Dist[SourceID] = 0;
            while (NotVisited.Count != 0 && !TargetFound)
            {
                //get node in NotVisited with lowest distance
                min = int.MaxValue;
                foreach (int n in NotVisited)
                {
                    if (Dist[n] < min)
                    {
                        min = Dist[n];
                        current = n;
                    }
                }
                if(current == TargetID)
                {
                    TargetFound = true;
                }
                NotVisited.Remove(current);

                foreach (Edge CurrentEdge in Edges)
                {
                    //gets all neighbouring nodes
                    if (CurrentEdge.GetNodeA() == Nodes[current])
                    {
                        neighbour = CurrentEdge.GetNodeB().GetID();
                    }
                    else if (CurrentEdge.GetNodeB() == Nodes[current])
                    {
                        neighbour = CurrentEdge.GetNodeA().GetID();
                    }
                    else
                    {
                        neighbour = -1;
                    }
                    if (NotVisited.Contains(neighbour) && neighbour != -1)
                    {
                        //alternative path
                        alt = Dist[current] + Convert.ToInt32(CurrentEdge.GetWeight());
                        if (alt < Dist[neighbour])
                        {
                            Dist[neighbour] = alt;
                            Prev[neighbour] = current;
                        }
                    }
                }
            }
            
            return GetRoute(Prev, SourceID, TargetID);
        }


        public List<int> GetRoute(int[] Prev,int Source,int target)
        {
            //using backtracking to obtain route of each evacuee from the DSP method
            List<int> Route = new List<int>();
            int current = target;
            while(current != Source)
            {
                Route.Add(current);
                current = Prev[current];
            }
            Route.Add(Source);
            return Route;
        }

        public void StartSimulation()
        {
            //starts or resumes simulation
            //re assigns evacuees and routes if the time, day or week of the simulation has been changed
            if(TimeChanged)
            {
                ResetSimulation();
                TimeChanged = false;
            }
            if (!clock.IsEnabled)
            {
                clock.Start();
                //only runs if the simulation is being started not resumed
                if(!started)
                {
                    AssignBehaviourLevels();
                    //set initial values for visual nodes
                    foreach(Node n in Nodes)
                    {
                        if(n.IsKey())
                        {
                            UpdateKeyNode(n.GetID(), n.GetEvacueeCount());
                        }
                    }
                    foreach (Node n in EPoints)
                    {
                        UpdateKeyNode(n.GetID(), 0);
                    }
                }
                started = true;
            }
        }

        public void PauseSimulation()
        {
            if(clock.IsEnabled)
            {
                clock.Stop();
            }
        }

        public void ResetSimulation()
        {
            //reset simulation class
            started = false;
            Running = false;
            finished = false;
            unassignedYTwelve = 0;
            unassignedYThirteen = 0;
            TimeElapsed = 0;
            //reset nodes
            foreach(Node n in Nodes)
            {
                n.ResetNode();
            }
            //reset edges
            foreach(Edge e in Edges)
            {
                e.ResetEdge();
            }
            //reset evacuees
            Evacuees.Clear();
            Evacuee.NextID = 0;
            Student.NextFinishPosition = 1;

            //resets gui
            MainWindow1.UpdateDateTimeLabel();
            MainWindow1.StartStopBtn.IsEnabled = true;
            MainWindow1.ResetDictionary();
            FetchData();
        }

        public bool isEdge(int A, int B)
        {
            //returns true if there is an edge between the two specified nodes A and B
            int a;
            int b;
            foreach(Edge e in Edges)
            {
                a = e.GetNodeA().GetID();
                b = e.GetNodeB().GetID();
                if ((a == A && b == B) || (a == B && b == A))
                {
                    return true;
                }
            }
            return false;
        }


        public void clock_tick(object sender, EventArgs e)
        {
            bool empty = true;
            TimeElapsed++;
            //tries to move each evacuee
            foreach (Evacuee ev in Evacuees)
            {
                //if the evacuee is already finished or 'misbehaves' it is skipped
                if(!ev.isFinished() && !ev.Misbehave())
                {
                    empty = false;
                    //checks if the evacuee is in a node or an edge
                    if (ev.isInNode())
                    {
                        Nodes[ev.GetCurrentLocation()].AttemptToMoveEvacuee(ev);
                    }
                    else
                    {
                        Edges[ev.GetCurrentLocation()].AttemptToMoveEvacuee(ev);
                    }
                }
            }
            //if all evacuees have been moved to evacuation points, the simulation finishes
            if(empty)
            {
                FinishSim();
            }
            //updates the time label once each simulation minute has passed
            if (TimeElapsed % UpdateTimeInterval == 0)
            {
                MainWindow1.UpdateDateTimeLabel();
            }
        }
        
        public void MoveToEPoint(Evacuee e)
        {
            Node ePoint;
            int current = e.GetCurrentLocation();
            //finds releveant evcuation point
            if(current == 144)
            {
                ePoint = EPoints[0];
            }
            else if(current == 143)
            {
                ePoint = EPoints[1];
            }
            else if (current == 84)
            {
                ePoint = EPoints[2];
            }
            else if (current == 146)
            {
                ePoint = EPoints[3];
            }
            else if (current == 88)
            {
                ePoint = EPoints[4];
            }
            else
            {
                ePoint = EPoints[5];
            }

            //removes evacuee from current node and adds to evacuation point
            Nodes[current].RemoveEvacuee(e);
            ePoint.AddEvacueeEPoint(e);
        }

        public void FinishSim()
        {
            clock.Stop();
            finished = true;
            //stops user from attempting to resume the simulation once it has finished
            MainWindow1.StartStopBtn.IsEnabled = false;
            MainWindow1.StartStopIcon.Source = new BitmapImage(new Uri("greencircle.png", UriKind.RelativeOrAbsolute));

            //opens report for the current simulation
            ReportWindow thisReport = new ReportWindow(this);
            thisReport.Show();
        }

        //report
        //returns 3 nodes with the biggest delays
        public int[] FindBiggestDelayNodes()
        {
            int[] BiggestDelays = new int[3];
            int[] BiggestIDs = new int[3];
            int currentDelay;
            foreach (Node n in Nodes)
            {
                currentDelay = n.GetDelay();
                if(currentDelay > BiggestDelays.Min())
                {
                    for(int i = 0;i<3;i++)
                    {
                        if (BiggestDelays[i] == BiggestDelays.Min())
                        {
                            BiggestDelays[i] = currentDelay;
                            BiggestIDs[i] = n.GetID();
                            break;
                        }
                    }
                }
            }
            //sorts the three nodes from largest delay to smallest delay
            Array.Sort(BiggestDelays, BiggestIDs);
            return BiggestIDs;
        }

        //returns 3 edges with biggest delays
        public int[] FindBiggestDelayEdges()
        {
            int[] BiggestDelays = new int[3];
            int[] BiggestIDs = new int[3];
            int currentDelay;
            foreach (Edge e in Edges)
            {
                currentDelay = e.GetDelay();
                if (currentDelay > BiggestDelays.Min())
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (BiggestDelays[i] == BiggestDelays.Min())
                        {
                            BiggestDelays[i] = currentDelay;
                            BiggestIDs[i] = e.GetID();
                            break;
                        }
                    }
                }
            }
            //sorts the three edges from largest delay to smallest delay
            Array.Sort(BiggestDelays, BiggestIDs);
            return BiggestIDs;
        }

        //returns the two quickest evacuees
        public int[] GetQuickestEvacuees()
        {
            Student Quickest = null;
            Student S;
            int max = Evacuees.Count;
            int maxIndex = -1;
            foreach(Evacuee e in Evacuees)
            {
                if(e.GetRole() == "Student")
                {
                    S = (Student)e;
                    if(S.GetFinishPosition() == 1)
                    {
                        Quickest = S;
                        break;
                    }
                }
            }
            foreach(Evacuee e in Evacuees)
            {
                if(e.GetRole() == "Student")
                {
                    S = (Student)e;
                    if(S.GetFinishPosition() < max && S.GetClass() != Quickest.GetClass())
                    {
                        max = S.GetFinishPosition();
                        maxIndex = S.GetID();
                    }
                }
            }
            return new int[] { Quickest.GetID(), maxIndex };
        }

        //returns the two slowest evacuees
        public int[] GetSlowestEvacuees()
        {
            Student Slowest = null;
            Student S;
            int min = 0;
            int minIndex = -1;
            foreach (Evacuee e in Evacuees)
            {
                if (e.GetRole() == "Student")
                {
                    S = (Student)e;
                    if (S.GetFinishPosition() == S.GetNextFinishPosition()-1)
                    {
                        Slowest = S;
                        break;
                    }
                }
            }
            foreach (Evacuee e in Evacuees)
            {
                if (e.GetRole() == "Student")
                {
                    S = (Student)e;
                    if (S.GetFinishPosition() > min && S.GetClass() != Slowest.GetClass())
                    {
                        min = S.GetFinishPosition();
                        minIndex = S.GetID();
                    }
                }
            }
            return new int[] { Slowest.GetID(), minIndex };
        }


        /// <File Format>
        /// File Format:
        /// Line 1: Week
        /// Line 2: Day
        /// Line 3: Time
        /// Line 4: Simulation time
        /// Line 5: Behaviour Level
        /// 
        /// Node information:
        /// Line 1: Biggest delay node (text)
        /// Line 2: Biggest delay time
        /// Line 3: 2nd Biggest delay node (text)
        /// Line 4: 2nd Biggest delay time
        /// Line 5: 3rd Biggest delay node (text)
        /// Line 6: 3rd Biggest Delay time
        /// 
        /// For all 151 Nodes:
        /// Line 1: Text
        /// Line 2: IsRoom (1 or 0)
        /// Line 3: Initial Population
        /// Line 4: Delay
        /// Line 5: Number of evacuees passed through
        /// 
        /// Edge Information
        /// Line 1: Biggest delay edge (text)
        /// Line 2: Biggest delay time
        /// Line 3: 2nd Biggest delay edge (text)
        /// Line 4: 2nd Biggest delay time
        /// Line 5: 3rd Biggest delay edge (text)
        /// Line 6: 3rd Biggest delay time
        /// 
        /// For all 163 Edges:
        /// //uses Node A and Node B to identify the edge as opposed to the edges text, as it looks better in the report
        /// Line 1: Node A (text)
        /// Line 2: Node B (text)
        /// Line 3: Delay
        /// Line 4: Number of evacuees passed through
        /// 
        /// Evacuee Information:
        /// Line 1: Quickest student
        /// Line 2: Quickest student's class
        /// Line 3: Quickest students time
        /// Line 4: 2nd Quickest student (not in same class)
        /// Line 5: 2nd Quickest student's class
        /// Line 6: 2nd Quickest student's time
        /// Line 7: Slowest student
        /// Line 8: Slowest student's class
        /// Line 9: Slowest student's time
        /// Line 10: 2nd Slowest student (not in same class)
        /// Line 11: 2nd Slowest student's class
        /// Line 12: 2nd Slowest student's time
        /// 
        /// For all Evacuees
        /// Line 1: ID
        /// Line 2: Role
        /// Line 3: Count
        /// Line 4: Start Node (text)
        /// Line 5: Evacuation Point (text)
        /// Line 6: Class (if student)
        /// Line 7: Time taken
        /// Line 8: Length of route (x)
        /// for next x lines: next node in route (text)
        /// 
        /// End of file.
        /// </summary>
        public void SaveReport()
        {
            SaveFileDialog fileDialog = new SaveFileDialog();
            fileDialog.Filter = "Evacuation Report (*.evac)|*.evac";
            fileDialog.Title = "Save Report";
            fileDialog.ShowDialog();
            if (fileDialog.FileName != "")
            {
                StreamWriter sw = new StreamWriter(fileDialog.FileName);
                //week + day + time
                sw.WriteLine(week.ToString());
                sw.WriteLine(day.ToString());
                sw.WriteLine(time.ToString());
                //simulation time
                sw.WriteLine((TimeElapsed * (60 / UpdateTimeInterval)).ToString());
                //behaviour level
                sw.WriteLine(BehaviourLevel.ToString());

                //node information
                sw.WriteLine("N");
                //nodes with biggest delays
                foreach(int n in FindBiggestDelayNodes())
                {
                    sw.WriteLine(Nodes[n].GetText());
                    sw.WriteLine(Nodes[n].GetDelay().ToString());
                }

                //specific node information
                foreach(Node n in Nodes)
                {
                    sw.WriteLine(n.GetText());
                    sw.WriteLine(Convert.ToInt32(n.IsRoom()).ToString());
                    sw.WriteLine(n.GetInitialPopulation().ToString());
                    sw.WriteLine(n.GetDelay().ToString());
                    sw.WriteLine(n.GetEvacueesPassed());
                }

                //edge information
                sw.WriteLine("E");
                //edges with biggest delays
                foreach(int e in FindBiggestDelayEdges())
                {
                    sw.WriteLine(Edges[e].GetText());
                    sw.WriteLine(Edges[e].GetDelay().ToString());
                }

                //specific edge information
                foreach(Edge e in Edges)
                {
                    sw.WriteLine(e.GetNodeA().GetText());
                    sw.WriteLine(e.GetNodeB().GetText());
                    sw.WriteLine(e.GetDelay());
                    sw.WriteLine(e.GetEvacueesPassed());
                }

                //evacuee information
                sw.WriteLine("e");
                //evacuees with shortest time
                Student S;
                foreach(int i in GetQuickestEvacuees())
                {
                    S = (Student)Evacuees[i];
                    sw.WriteLine(i.ToString());
                    sw.WriteLine(S.GetClass());
                    sw.WriteLine(S.GetTimeTaken().ToString());
                }
                //evacuees with longest time
                foreach (int i in GetSlowestEvacuees())
                {
                    S = (Student)Evacuees[i];
                    sw.WriteLine(i.ToString());
                    sw.WriteLine(S.GetClass());
                    sw.WriteLine(S.GetTimeTaken().ToString());
                }

                //specific evacuee information
                foreach(Evacuee e in Evacuees)
                {
                    sw.WriteLine(e.GetID().ToString());
                    sw.WriteLine(e.GetRole());
                    sw.WriteLine(e.GetCount().ToString());
                    sw.WriteLine(Nodes[e.GetStartNode()].GetText());
                    sw.WriteLine(Nodes[e.GetTargetNode()].GetText());
                    //Gets class if evacuee is a student
                    if(e.GetRole() == "Student")
                    {
                        S = (Student)e;
                        sw.WriteLine(S.GetClass());
                    }
                    else
                    {
                        sw.WriteLine('0');
                    }
                    sw.WriteLine(e.GetTimeTaken().ToString());
                    sw.WriteLine(e.GetFullRoute().Count.ToString());
                    foreach(int i in e.GetFullRoute())
                    {
                        sw.WriteLine(Nodes[i].GetText());
                    }
                }
                sw.Close();
            }
        }

        public string GetThisReport()
        {
            string Filename = "ThisReport.evac";
            StreamWriter sw = new StreamWriter(File.Create(Filename));
            //week + day + time
            sw.WriteLine(week.ToString());
            sw.WriteLine(day.ToString());
            sw.WriteLine(time.ToString());
            //simulation time
            sw.WriteLine((TimeElapsed * (60 / UpdateTimeInterval)).ToString());
            //behaviour level
            sw.WriteLine(BehaviourLevel.ToString());

            //node information
            sw.WriteLine("N");
            //nodes with biggest delays
            foreach (int n in FindBiggestDelayNodes())
            {
                sw.WriteLine(Nodes[n].GetText());
                sw.WriteLine(Nodes[n].GetDelay().ToString());
            }

            //specific node information
            foreach (Node n in Nodes)
            {
                sw.WriteLine(n.GetText());
                sw.WriteLine(Convert.ToInt32(n.IsRoom()).ToString());
                sw.WriteLine(n.GetInitialPopulation().ToString());
                sw.WriteLine(n.GetDelay().ToString());
                sw.WriteLine(n.GetEvacueesPassed());
            }

            //edge information
            sw.WriteLine("E");
            //edges with biggest delays
            foreach (int e in FindBiggestDelayEdges())
            {
                sw.WriteLine(Edges[e].GetText());
                sw.WriteLine(Edges[e].GetDelay().ToString());
            }

            //specific edge information
            foreach (Edge e in Edges)
            {
                sw.WriteLine(e.GetNodeA().GetText());
                sw.WriteLine(e.GetNodeB().GetText());
                sw.WriteLine(e.GetDelay());
                sw.WriteLine(e.GetEvacueesPassed());
            }

            //evacuee information
            sw.WriteLine("e");
            //evacuees with shortest time
            Student S;
            foreach (int i in GetQuickestEvacuees())
            {
                S = (Student)Evacuees[i];
                sw.WriteLine(i.ToString());
                sw.WriteLine(S.GetClass());
                sw.WriteLine(S.GetTimeTaken().ToString());
            }
            //evacuees with longest time
            foreach (int i in GetSlowestEvacuees())
            {
                S = (Student)Evacuees[i];
                sw.WriteLine(i.ToString());
                sw.WriteLine(S.GetClass());
                sw.WriteLine(S.GetTimeTaken().ToString());
            }

            //specific evacuee information
            foreach (Evacuee e in Evacuees)
            {
                sw.WriteLine(e.GetID().ToString());
                sw.WriteLine(e.GetRole());
                sw.WriteLine(e.GetCount().ToString());
                sw.WriteLine(Nodes[e.GetStartNode()].GetText());
                sw.WriteLine(Nodes[e.GetTargetNode()].GetText());
                //Gets class if evacuee is a student
                if (e.GetRole() == "Student")
                {
                    S = (Student)e;
                    sw.WriteLine(S.GetClass());
                }
                else
                {
                    sw.WriteLine('0');
                }
                sw.WriteLine(e.GetTimeTaken().ToString());
                sw.WriteLine(e.GetFullRoute().Count.ToString());
                foreach (int i in e.GetFullRoute())
                {
                    sw.WriteLine(Nodes[i].GetText());
                }
            }
            sw.Close();
            return Filename;
        }

        //visuals

        //sets the nodes that will be displayed in the GUI
        private void SetKeyNodes()
        {
            //all class rooms except:
            //Room 1
            //Room 6
            //Room 11
            //Room 30
            //Room 31
            //Room 56
            //Room 57
            //Room 58
            //Room 59
            //Room 66
            //Room 67
            //Room 68
            //Room 69
            for(int i = 0; i < 73;i++)
            {
                if(i!= 0 && i != 5 && i !=10 && i !=29 && i != 30 && i!= 55 && i!= 56 && i!= 57 && i != 58 && i!= 65 && i != 66 && i != 67 && i!= 68)
                {
                    Nodes[i].MakeKey();
                }
            }
            //Room 7a
            Nodes[74].MakeKey();
            //Pavillion
            Nodes[75].MakeKey();
            //Gym
            Nodes[76].MakeKey();
            //Sports Hall
            Nodes[77].MakeKey();
            //Library
            Nodes[78].MakeKey();
            //Reception
            Nodes[79].MakeKey();
            //Main Hall
            Nodes[81].MakeKey();
            //Globe Middle
            Nodes[86].MakeKey();
            //Maths Center
            Nodes[90].MakeKey();
            //Churchill Midlle
            Nodes[93].MakeKey();
            //Geography Middle
            Nodes[96].MakeKey();
            //Bastille Middle
            Nodes[99].MakeKey();
            //Tee corridor stairs
            Nodes[101].MakeKey();
            //Music Junction
            Nodes[105].MakeKey();
            //Music Door
            Nodes[106].MakeKey();
            //Staff Room
            Nodes[102].MakeKey();
            //Science fork
            Nodes[114].MakeKey();
            //Cafe
            Nodes[128].MakeKey();
            //Cafe CarPark
            Nodes[148].MakeKey();
            //Sixth form center bottom
            Nodes[133].MakeKey();
            //CageMid
            Nodes[145].MakeKey();

            //all evacuation points
            foreach(Node n in EPoints)
            {
                n.MakeKey();
            }
        }

        //updates evacuee count of a key node
        public void UpdateKeyNode(int NodeID,int Change)
        {
            MainWindow1.UpdateKeyNode(NodeID, Change);
        }

        // getters and setters

        public Edge GetEdge(Node A, Node B)
        {
            //returns edge between given nodes A and B
            Node a;
            Node b;
            foreach(Edge e in Edges)
            {
                a = e.GetNodeA();
                b = e.GetNodeB();
                if ((a == A && b == B) || (a == B && b == A))
                {
                    return e;
                }
            }
            return null;
        }

        public Edge GetEdge(int A, int B)
        {
            //returns edge between given nodes A and B
            Node nodeA = GetNode(A);
            Node nodeB = GetNode(B);
            return GetEdge(nodeA, nodeB);
        }
        public Node GetNode(int nodeID)
        {
            return Nodes[nodeID];
        }

        public Node GetNodeFromText(string text)
        {
            foreach(Node node in Nodes)
            {
                if(node.GetText() == text)
                {
                    return node;
                }
            }
            return null;
        }

        public int GetBehaviourLevel()
        {
            return BehaviourLevel;
        }


        public string GetDayName()
        {
            return days[day-1];
        }

        public string GetDayName(int inputDay)
        {
            return days[inputDay - 1];
        }

        public string GetTime()
        {
            int mins = Convert.ToInt32(times[time].TotalMinutes);
            int displayMins = mins % 60 + TimeElapsed / UpdateTimeInterval;
            string hours;
            //gets hour
            if(mins/60 > 12)
            {
                hours = (mins / 60 - 12).ToString();
            }
            else
            {
                hours = (mins / 60).ToString();
            }
            //sets minutes to 0 if greater than 59
            if(displayMins > 59)
            {
                displayMins = displayMins % 60;
                hours = (Convert.ToInt32(hours) + 1).ToString();
            }
            hours = hours.PadLeft(2, '0');
            return ((hours.ToString() +":"+ displayMins.ToString().PadLeft (2,'0'))).PadRight(5,'0');
        }

        public string GetPeriod()
        {
            if(time == 0)
            {
                return "AM Reg";
            }
            else if(time == 6)
            {
                return "PM Reg";
            }
            else
            {
                return "Period " + time.ToString();
            }
        }

        public string GetPeriod(int inputTime)
        {
            if (inputTime == 0)
            {
                return "AM Reg";
            }
            else if (inputTime == 6)
            {
                return "PM Reg";
            }
            else
            {
                return "Period " + inputTime.ToString();
            }
        }

        public int GetWeek()
        {
            return week;
        }

        public void SetSimSpeed(double newSpeed)
        {
            SimSpeed = newSpeed;
            clock.Interval = TimeSpan.FromMilliseconds(400 * (100/SimSpeed));
        }

        public void SetBehaviourLevel(int newLevel)
        {
            BehaviourLevel = newLevel;
        }

        public void SetWeek(int newWeek)
        {
            week = newWeek;
            TimeChanged = true;
        }

        public void SetDay(int newDay)
        {
            day = newDay;
            TimeChanged = true;
        }

        public void SetTime(int newTime)
        {
            time = newTime;
            TimeChanged = true;
        }

        public bool isRunning()
        {
            return Running;
        }

        public void toggleRunning(bool isRunning)
        {
            Running = isRunning;
        }

        public bool isStarted()
        {
            return started;
        }

        public int GetTimeElapsed()
        {
            return TimeElapsed * (60/UpdateTimeInterval);
        }

        public int GetTimeInterval()
        {
            return 60 / UpdateTimeInterval;
        }

        public int AddEvacuee(Evacuee e)
        {
            Evacuees.Add(e);
            return e.GetID();
        }

        public bool isFinished()
        {
            return finished;
        }


    }
}
