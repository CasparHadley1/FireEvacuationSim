using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FireEvacuation
{
    class Room: Node
    {
        //fields
        private static int TutorCount = 0;
        private int initialPopulation;
        private string Class;
        //methods
        public Room(Simulation sim,ref int NextNodeID,int capacity,bool isOutside, string Text)
            :base(sim,ref NextNodeID,Text,capacity,isOutside)
        {
            //no need for extra code 
        }

        public override void ResetNode()
        {
            //resets the necessary extra fields for the rooms
            base.ResetNode();
            initialPopulation = 0;
            TutorCount = 0;
            Class = "";
        }

        //populates room + gets initial routes for evacuees
        public void Populate(int population, int students, int teachers, string newClass)
        {
            List<int> CurrentRoute = new List<int>();
            List<List<int>> CalculatedRoutes = new List<List<int>>();
            List<int> CalculatedIDs = new List<int>();
            int x = 4;
            Evacuee e;
            initialPopulation += population;
            EvacueesPassed = initialPopulation;
            evacueeCount = initialPopulation;
            this.Class = newClass;

            //1 in 40 classes have a support staff present
            if(rng.Next(0,41)==0)
            {
                population++;
            }

            //create students in groups size x
            for (int i = 0; i < students/x; i++)
            {
                e = CreateStudents(x);
                CalculateRoute(e, ref CurrentRoute, ref CalculatedRoutes, ref CalculatedIDs);
            }
            e = CreateStudents(students % x);
            CalculateRoute(e, ref CurrentRoute, ref CalculatedRoutes, ref CalculatedIDs);
            //create teachers and support staff
            for (int i = 0; i < teachers; i++)
            {
                e = CreateStaff('T');
                CalculateRoute(e, ref CurrentRoute, ref CalculatedRoutes, ref CalculatedIDs);
            }
            for (int i = 0; i < (population - students - teachers); i++)
            {
                e = CreateStaff('S');
                CalculateRoute(e, ref CurrentRoute, ref CalculatedRoutes, ref CalculatedIDs);
            }
        }

        public void CalculateRoute(Evacuee e,ref List<int> CurrentRoute,ref List<List<int>> CalculatedRoutes, ref List<int> CalculatedIDs)
        {
            if(e != null)
            {
                //stores the route + target node to reduce the number of times the DSP algorithm is ran
                if (!CalculatedIDs.Contains(e.GetTargetNode()))
                {
                    CalculatedIDs.Add(e.GetTargetNode());
                    CurrentRoute = thisSim.DSP(e);
                    CalculatedRoutes.Add(CurrentRoute);
                    e.ChangeRoute(CurrentRoute);
                }
                else
                {
                    //takes the already calculated route where possible
                    CurrentRoute = CalculatedRoutes[CalculatedIDs.IndexOf(e.GetTargetNode())];
                    CurrentRoute.Add(this.NodeId);
                    e.ChangeRoute(CurrentRoute);
                }
            }
        }
        //creates a student
        public Evacuee CreateStudents(int count)
        {
            Evacuee e;
            if(count != 0)
            {
                for(int i = 0;i<Capacity;i++)
                {
                    if (Population[i] == -1)
                    {
                        //creates student and adds it to the empty space in the population
                        e = new Student(thisSim, NodeId, thisSim.GetBehaviourLevel(), Class, count);
                        Population[i] = thisSim.AddEvacuee(e);
                        return e;
                    }
                }
            }
            //no need to check if evacuee has been added as the rooms can all fit their timetabled students
            return null;
        }

        //creates staff
        public Evacuee CreateStaff(char type)
        {
            Staff e;
            bool added = false;
            int i = 0;
            while (!added)
            {
                if (Population[i] == -1)
                {
                    e = new Staff(thisSim, NodeId, type == 'T', Class.Substring(0, 2));
                    //sets the first 46 teachers as a tutor
                    if(type == 'T' && TutorCount != 46)
                    {
                        e.MakeTutor(Convert.ToInt32(Class.Substring(0,2)));
                        TutorCount++;
                    }
                    Population[i] = thisSim.AddEvacuee(e);
                    added = true;
                    return e;
                }
                i++;
            }
            //never reached
            return null;
        }

        public override bool AddEvacuee(ref Evacuee e)
        {
            e.EnterRoom();
            return base.AddEvacuee(ref e);
        }

        public override void MoveEvacuee(ref Evacuee e)
        {
            e.LeaveRoom();
            base.MoveEvacuee(ref e);
        }

        public override bool IsRoom()
        {
            return true;
        }

        public override int GetInitialPopulation()
        {
            return initialPopulation;
        }
    }
}
