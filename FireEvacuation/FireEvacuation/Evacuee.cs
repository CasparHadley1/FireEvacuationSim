using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FireEvacuation
{
    class Evacuee
    {
        //fields
        protected Simulation thisSim;
        protected static Random rng = new Random();
        public static int NextID = 0;
        protected int ParticleID;
        protected int startNode;
        protected int currentLoc;
        protected int targetNode;
        protected int timeTaken = 0;
        protected int Speed;
        protected bool Outside = false;
        protected int NextNode;
        protected bool inRoom;
        protected bool finished = false;
        protected List<int> Route;
        protected List<int> FullRoute = new List<int>();
        protected bool inNode = true;
        protected int routeIndex;

        //methods
        public Evacuee(int startLocation,Simulation sim)
        {
            ParticleID = NextID;
            NextID++;
            startNode = startLocation;
            currentLoc = startLocation;
            Speed = 2;
            thisSim = sim;
            //full route is calculated by adding each node as the student enters it
            //this is necessary so the full route is recorded when the route being followed is changed, such as with form tutors
            FullRoute.Add(startLocation);
        }


        public virtual void CalculateTargetNode(int age = -1)
        {
            //sets the target node to the assigned evacuation point for each year group
            if (age == 7)
            {
                targetNode = thisSim.GetNodeFromText("PlaygroundRight").GetID();
            }
            else if(age == 8)
            {
                targetNode = thisSim.GetNodeFromText("PlaygroundMid").GetID();
            }
            else if(age == 9)
            {
                targetNode = thisSim.GetNodeFromText("PlaygroundLeft").GetID();
            }
            else if (age == 10)
            {
                targetNode = thisSim.GetNodeFromText("CageRight").GetID();
            }
            else if (age == 11)
            {
                targetNode = thisSim.GetNodeFromText("CageBack").GetID();
            }
            else if (age == 12 || age == 13)
            {
                targetNode = thisSim.GetNodeFromText("CageLeft").GetID();
            }
            else
            {
                targetNode = -1;
            }
        }

        public virtual void Finish()
        {
            finished = true;
            //removes evacuee from the main graph
            thisSim.MoveToEPoint(this);
            timeTaken = thisSim.GetTimeElapsed();
        }

        public void FindNextNode()
        {
            //finds the next node in the route
            routeIndex -= 1;
            NextNode = Route[routeIndex];
        }

        public Edge FindNextEdge()
        {
            //finds the next edge in the route
            if (thisSim.isEdge(currentLoc,NextNode))
            {
                return thisSim.GetEdge(currentLoc, NextNode);
            }
            else if(currentLoc == NextNode)
            {
                FindNextNode();
                return thisSim.GetEdge(currentLoc, NextNode);
            }
            else
            {
                //never reached
                return null;
            }
        }

        public void ChangeLocation(int newLoc)
        {
            //changes the evacuees location field to its new location, and decides whether the evacuee has finished
            currentLoc = newLoc;
            inNode = !inNode;
            if (inNode)
            {
                FullRoute.Add(newLoc);
                if (newLoc == targetNode)
                {
                    Finish();
                }
                else
                {
                    FindNextNode();
                }
            }
        }

        public virtual bool Misbehave()
        {
            //only students can misbehave
            return false;
        }
        //getters + setters

        public void ChangeRoute(List<int> newRoute)
        {
            //changes the current route of the evacuee
            //route in reverse order
            Route = newRoute.Distinct().ToList();
            routeIndex = Route.Count() - 2;
            NextNode = Route[routeIndex];
        }

        public List<int> GetFullRoute()
        {
            return FullRoute;
        }

        public int GetStartNode()
        {
            return startNode;
        }

        public int GetCurrentLocation()
        {
            return currentLoc;
        }

        public int GetTargetNode()
        {
            return targetNode;
        }


        public virtual int GetSpeed()
        {
            return Speed;
        }
        

        public void EnterRoom()
        {
            inRoom = true;
        }

        public void LeaveRoom()
        {
            inRoom = false;
        }

        public void GoOutside()
        {
            Outside = true;
        }

        public int GetID()
        {
            return ParticleID;
        }

        public bool isOutside()
        {
            return Outside;
        }

        public bool isFinished()
        {
            return finished;
        }

        public virtual int GetCount()
        {
            return 1;
        }

        public bool isInNode()
        {
            return inNode;
        }

        public virtual string GetRole()
        {
            return "Student";
        }

        public int GetTimeTaken()
        {
            return timeTaken;
        }

        
    }
}
