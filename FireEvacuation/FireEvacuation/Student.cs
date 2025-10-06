using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FireEvacuation
{
    class Student: Evacuee
    {
        //fields
        public static int NextFinishPosition = 1;
        private int FinishPosition;
        private int yearGroup;
        private int behaviour;
        private string Class;
        private int count;
        //methods
        public Student(Simulation sim,int startLocation,int totalBehaviour,string Class, int Count)
            :base(startLocation,sim)
        {
            this.count = Count;
            this.Class = Class;
            //gets student year group from the class code
            yearGroup = Convert.ToInt32(Class.Substring(0, 2));
            CalculateTargetNode();
        }

        public override void CalculateTargetNode(int age = -1)
        {
            //returns the target node for the students year group
            base.CalculateTargetNode(yearGroup);
        }

        public override int GetCount()
        {
            return count;
        }

        public override void Finish()
        {
            //records the order of students finishing
            FinishPosition = NextFinishPosition;
            NextFinishPosition++;
            base.Finish();
        }

        public override int GetSpeed()
        {
            //evacuee may be slower based on behaviour level
            int pMultiplier = 10 - behaviour;
            double x = rng.NextDouble();
            if(x < pMultiplier * 1/10)
            {
                return Speed - 1;
            }
            else
            {
                return Speed;
            }
        }

        public override bool Misbehave()
        {
            //if a student 'misbehaves' they won't move this clock tick
            //probability of misbehaving is affected by the students behaviour level
            int pMultiplier = 10 - behaviour;
            double x = rng.NextDouble();
            if(x<pMultiplier * 1/100)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public int GetFinishPosition() 
        {
            return FinishPosition;
        }

        public int GetNextFinishPosition()
        {
            return NextFinishPosition;
        }

        public string GetClass()
        {
            return Class;
        }

        public void SetBehaviourLevel(int bLevel)
        {
            behaviour = bLevel;
        }
    }
}
