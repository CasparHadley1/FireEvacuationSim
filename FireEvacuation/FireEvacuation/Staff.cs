using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FireEvacuation
{
    class Staff: Evacuee
    {
        //fields
        private bool tutor;
        private bool Teacher;
        private int ClassAge;

        //teachers have a second target node, after students have been escorted to their evacuation point
        private int finalNode;
        //methods
        public Staff(Simulation sim,int startLocation,bool teacher,string classAge)
            :base(startLocation,sim)
        {
            tutor = false;
            Teacher = teacher;
            if (Teacher)
            {
                ClassAge = Convert.ToInt32(classAge);
            }
            else
            {
                ClassAge = -1;
            }
            CalculateTargetNode();
            finalNode = thisSim.GetNodeFromText("PlaygroundRight").GetID();
        }

        public override void CalculateTargetNode(int age = -1)
        {
            if(Teacher)
            {
                base.CalculateTargetNode(ClassAge);
            }
            //all support staff go straight to playground
            else
            {
                targetNode = thisSim.GetNodeFromText("PlaygroundRight").GetID();
            }
        }

        public override void Finish()
        {
            if(currentLoc == finalNode)
            {
                base.Finish();
            }
            else
            {
                targetNode = finalNode;
                ChangeRoute(thisSim.DSP(this));
            }
        }

        public int CalculateTutorFinalNode(int FormAge)
        {
            //sets the target node to the assigned evacuation point for each year group
            if (FormAge == 7)
            {
                return thisSim.GetNodeFromText("PlaygroundRight").GetID();
            }
            else if (FormAge == 8)
            {
                return targetNode = thisSim.GetNodeFromText("PlaygroundMid").GetID();
            }
            else if (FormAge == 9)
            {
                return targetNode = thisSim.GetNodeFromText("PlaygroundLeft").GetID();
            }
            else if (FormAge == 10)
            {
                return targetNode = thisSim.GetNodeFromText("CageRight").GetID();
            }
            else if (FormAge == 11)
            {
                return targetNode = thisSim.GetNodeFromText("CageBack").GetID();
            }
            else if (FormAge == 12 || FormAge == 13)
            {
                return targetNode = thisSim.GetNodeFromText("CageLeft").GetID();
            }
            return -1;
        }

        public void MakeTutor(int FormAge)
        {
            tutor = true;
            finalNode = CalculateTutorFinalNode(FormAge);
        }

        public override string GetRole()
        {
            if (Teacher)
            {
                return "Teacher";
            }
            else
            {
                return "Support Staff";
            }
        }

    }
}
