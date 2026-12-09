using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.Main.Migrate;
using EnvDTE;

namespace DXS.PCE.Main.StatusBar
{
    public class StatusBarManager
    {
        private static StatusBarManager instance = new StatusBarManager();

        public static StatusBarManager Instance
        {
            get { return instance; }
            set { instance = value; }
        }

        private const string currentUserLable = "Current User: ";
        private const string projectNameLable = "Project Name: ";
        private string currentUser;
        private string projectName;
        private string programStatus;
        private string programSubStatus;
       

       

        private StatusBarManager()
        { }

        public string CurrentUser
        {
            get { return currentUser; }
            set
            {
                currentUser = value;
                if (!String.IsNullOrEmpty(value))
                    MainManager.StsCurrentUser.Text = currentUserLable + currentUser;
                else
                    MainManager.StsCurrentUser.Text = "No User Logged In";
            }
        }

        public string ProjectName
        {
            get { return projectName; }
            set
            {
                projectName = value;
            }
        }

        public string ProgramStatus
        {
            get { return programStatus; }
            set
            {
                programStatus = value;
                MainManager.StsProgramStatus.Text = programStatus;
            }
        }

        public string ProgramSubStatus
        {
            get { return programSubStatus; }
            set
            {
                programSubStatus = value;
                MainManager.StsProgramSubStatus.Text = programSubStatus;
            }
        }


        public void Refresh()
        {
            CurrentUser = currentUser;
            ProjectName = projectName;
            ProgramStatus = programStatus;
            ProgramSubStatus = programSubStatus;
        }
    }
}
