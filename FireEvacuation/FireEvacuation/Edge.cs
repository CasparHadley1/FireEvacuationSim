using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace FireEvacuation
{
    class Edge
    {
        //Fields
        private static Random rng = new Random();
        private Simulation thisSim;
        private Node NodeA;
        private Node NodeB;
        private int EdgeID;
        private int Weight;
        private int Capacity;
        private int[,] Forward;
        private int[,] Backward;
        private bool outside;
        private int delay = 0;
        private int evacueeCount = 0;
        private int EvacueesPassed = 0;
        private string Text;

        public Edge(Simulation sim, ref int NextEdgeID, int Cost, int capacity, bool isOutside, int Nodea, int Nodeb,string text)
        {
            thisSim = sim;
            EdgeID = NextEdgeID;
            NextEdgeID++;
            Weight = Cost;
            Capacity = capacity;
            outside = isOutside;
            NodeA = thisSim.GetNode(Nodea);
            NodeB = thisSim.GetNode(Nodeb);
            Text = text;

            Forward = new int[Weight,Capacity/2];
            Backward = new int[Weight, Capacity / 2];
            //populates both direction arrays with -1s representing empty spaces.
            for(int i = 0; i<Weight;i++)
            {
                for (int j = 0; j < Capacity / 2;j++)
                {
                    Forward[i,j] = -1;
                    Backward[i, j] = -1;
                }
            }
        }

        public void ResetEdge()
        {
            //resets both direction arrays and necessary fields
            for (int i = 0; i < Weight; i++)
            {
                for (int j = 0; j < Capacity / 2; j++)
                {
                    Forward[i, j] = -1;
                    Backward[i, j] = -1;
                }
            }
            delay = 0;
            evacueeCount = 0;
        }

       
        public bool MoveToNode(ref Evacuee e,ref Node n)
        {   
            //attempts to move evacuees to the next node
            if(n.AddEvacuee(ref e))
            {
                evacueeCount -= e.GetCount();
                return true;
            }
            else
            {
                return false;
            }
        }


        public bool AddEvacuee(ref Evacuee e, Node n)
        {
            int max = e.GetSpeed();
            if (max>Weight-1)
            {
                max = Weight-1;
            }
            if(n == NodeA)
            {
                //attempts to add evacuee to the forward array
                for (int i = max;i>=0;i--)
                {
                    for (int j = 0; j < Capacity / 2; j++)
                    {
                        if (Forward[i, j] == -1)
                        {
                            Forward[i, j] = e.GetID();
                            evacueeCount += e.GetCount();
                            EvacueesPassed += e.GetCount();
                            e.ChangeLocation(EdgeID);
                            if (outside)
                            {
                                e.GoOutside();
                            }
                            return true;
                        }
                    }
                }
            }
            else
            {
                //attempts to add evacuee to the backward array
                for (int i = max; i >= 0; i--)
                {
                    for (int j = 0; j < Capacity / 2; j++)
                    {
                        if (Backward[i,j] == -1)
                        {
                            Backward[i,j] = e.GetID();
                            evacueeCount += e.GetCount();
                            e.ChangeLocation(EdgeID);
                            if (outside)
                            {
                                e.GoOutside();
                            }
                            return true;
                        }
                    }
                }
            }
            //increments the delay field if evacuee cannot be added
            delay += thisSim.GetTimeInterval();
            return false;
        }

        public bool AttemptToMoveEvacuee(Evacuee e)
        {
            //checks which direction array contains the evacuee and attempts to move it
            if(Contains(Forward,e.GetID()))
            {
                return MoveEvacuee(ref Forward,ref e,ref NodeB);
            }
            else if(Contains(Backward,e.GetID()))
            {
                return MoveEvacuee(ref Backward,ref e,ref NodeA);
            }
            else
            {
                return false;
            }
        }

        public bool MoveEvacuee(ref int[,] population,ref Evacuee e,ref Node n)
        {
            int x = -1;
            int y = -1;
            //gets the 2d index of the evacuee
            for(int i = Weight -1; i >= 0;i--)
            {
                for (int j = 0; j < Capacity / 2; j++)
                {
                    if (population[i, j] == e.GetID())
                    {
                        x = i;
                        y = j;
                    }
                }
            }
            if (x + e.GetSpeed() >= Weight)
            {
                //move to node
                if (MoveToNode(ref e, ref n))
                {
                    population[x,y] = -1;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                //move up edge
                for (int j = e.GetSpeed()-1; j >= 0; j--)
                {
                    for (int k = 0; k < Capacity / 2; k++)
                    {
                        if (population[x + j,k] == -1)
                        {
                            population[x,y] = -1;
                            population[x+j,k] = e.GetID();
                            return true;
                        }
                    }
                }
            }
            delay += thisSim.GetTimeInterval();
            return false;
        }

        public bool Contains(int[,] population, int id)
        {
            //checks if the evacuee is contained in the given direction array
            for (int i = 0; i < population.GetLength(0); i++)
            {
                for (int j = 0; j < population.GetLength(1); j++)
                {
                    if (population[i, j] == id)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        //getters & setters
        public Node GetNodeA()
        {
            return NodeA;
        }

        public Node GetNodeB()
        {
            return NodeB;
        }

        public int GetID()
        {
            return EdgeID;
        }

        public double GetWeight()
        {
            return Weight;
        }


        public string GetText()
        {
            return Text;
        }


        public int GetDelay()
        {
            return delay;
        }

        public int GetEvacueesPassed()
        {
            //returns the total number of evacuees that have passed through the edge
            return EvacueesPassed;
        }
    }
}
