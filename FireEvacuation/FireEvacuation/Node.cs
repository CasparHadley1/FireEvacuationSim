using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace FireEvacuation
{
    class Node
    {
        //Fields
        protected static Random rng = new Random();
        protected Simulation thisSim;
        protected int NodeId;
        protected int Capacity;
        protected string text;
        protected int[] Population;
        protected int evacueeCount = 0;
        protected int EvacueesPassed = 0;
        protected int delay = 0;
        protected bool Outside;
        protected bool Blocked = false;
        protected bool Valid = true;
        protected bool Key = false;


        //methods
        public Node(Simulation sim,ref int NextNodeID,string Text,int capacity,bool isOutside)
        {
            NodeId = NextNodeID;
            NextNodeID++;
            text = Text;
            Capacity = capacity;
            Outside = isOutside;
            thisSim = sim;
            Population = new int[Capacity];

            //sets all items in population to -1s representing empty spaces
            for(int i = 0;i<Capacity;i++)
            {
                Population[i] = -1;
            }
        }

        public virtual void ResetNode()
        {
            //resets population and necessary fields
            for (int i = 0; i < Capacity; i++)
            {
                Population[i] = -1;
            }
            evacueeCount = 0;
            delay = 0;
            Blocked = false;
            Valid = true;
        }


        public virtual bool AddEvacuee(ref Evacuee e)
        {
            if(e == null)
            {
                return false;
            }
            if(Outside)
            {
                e.GoOutside();
            }
            //attempts to add evacuee
            for(int i =0;i<Capacity;i++)
            {
                if (Population[i] == -1)
                {
                    //adds evacuee to empty space
                    Population[i] = e.GetID();
                    e.ChangeLocation(NodeId);
                    evacueeCount += e.GetCount();
                    EvacueesPassed += e.GetCount();
                    if (Outside)
                    {
                        e.GoOutside();
                    }
                    if(Key)
                    {
                        //updates UI
                        thisSim.UpdateKeyNode(NodeId, e.GetCount());
                    }
                    return true;
                }
            }
            delay += thisSim.GetTimeInterval();
            return false;
        }

        public bool AttemptToMoveEvacuee(Evacuee e)
        {
            //attempts to move evacuee to next edge
            Edge nextEdge = e.FindNextEdge();
            if (nextEdge.AddEvacuee(ref e, this))
            {
                MoveEvacuee(ref e);
                return true;
            }
            else
            {
                return false;
            }
        }

        public virtual void MoveEvacuee(ref Evacuee e)
        {
            //removes evacuee from population
            RemoveEvacuee(e);
            evacueeCount -= e.GetCount();
        }


        public void RemoveEvacuee(Evacuee e)
        {
            //finds position of the evacuee in population and replaces it with an empty space
            for(int i =0;i<Capacity;i++)
            {
                if (Population[i] == e.GetID())
                {
                    Population[i] = -1;
                    evacueeCount -= e.GetCount();
                    if (Key)
                    {
                        thisSim.UpdateKeyNode(NodeId, -1 * e.GetCount());
                    }

                }
            }
        }
        //seperate logic for adding evacuee to an evacuation point
        public bool AddEvacueeEPoint(Evacuee e)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (Population[i] == -1)
                {
                    Population[i] = e.GetID();
                    e.ChangeLocation(NodeId);
                    evacueeCount += e.GetCount();
                    thisSim.UpdateKeyNode(NodeId, e.GetCount());
                    return true;
                }
            }
            return false;
        }

        //getters + setters
        public int GetID()
        {
            return NodeId;
        }
        public string GetText()
        {
            return text;
        }

        public int GetCapacity()
        {
            return Capacity;
        }

        public int GetDelay()
        {
            return delay;
        }

        public int GetEvacueeCount()
        {
            return evacueeCount;
        }

        public bool isBlocked()
        {
            return Blocked;
        }

        public bool isOutside()
        {
            return Outside;
        }

        public int GetEvacueesPassed()
        {
            return EvacueesPassed;
        }

        public virtual bool IsRoom()
        {
            return false;
        }

        public virtual int GetInitialPopulation()
        {
            //always returns 0 for standard nodes
            return 0;
        }

        public void MakeKey()
        {
            Key = true;
        }

        public bool IsKey()
        {
            return Key;
        }
    }
}
