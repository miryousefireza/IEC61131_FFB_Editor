using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public abstract class ProgrammingToolsElement : IComparable, IParsable
    {
        #region Constructors

        protected ProgrammingToolsElement()
        {
            errors = new List<ErrorElementBase>();
            GlobalID = MaxGlobalId++;
        }

        #endregion

        #region Properties

        private static ulong MaxGlobalId;

        [Browsable(false)]
        public ulong _globalID { get; set; }

        [Browsable(false)]
        public ulong GlobalID
        {
            get { return _globalID; }
            set { _globalID = value; }
        }

        public abstract Body ParentBody
        {
            get; 
        }
        [Browsable(false)]
        public virtual VariableManager VariableManager { get{ return ParentBody != null ? ParentBody.VariableManager : null;} 
            set
            {
                if (ParentBody != null)
                    ParentBody.VariableManager = value;
            }
        }
        [NonSerialized]
        private readonly List<ErrorElementBase> errors = new List<ErrorElementBase>();

      //  [NonSerialized]
     //   private readonly List<ErrorElementBase> warnings = new List<WarningElementBase>();

        [Browsable(false)]
        public List<ErrorElementBase> Errors
        {
            get
            {
                 return errors;
            } 
        }

        public void UpdateErrorStatus()
        {
            var prevErrors = new List<ErrorElementBase>();
            prevErrors.AddRange(errors.ToArray());
            Check();
            if (!Error)
            {
                MainManager.Instance.UpdateErrorUI(prevErrors, errors);
            }
        }

        public virtual void ApplyErrorStatusChangeToUI()
        {
        }
        public void AddError(ErrorElementBase err)
        {
            errors.Add(err);
            Error = true;
            ApplyErrorStatusChangeToUI();
        }
        //public void AddWarning(ErrorElementBase err)
        //{
        //    war.Add(err);
        //    Error = true;
        //    ApplyErrorStatusChangeToUI();
        //}

        public abstract void AddError(string errrorDesc);
        [Browsable(false)]
        public virtual bool Error
        {
            get { return (Errors!=null)?Errors.Count > 0:false; }
            set
            {
                if (!value && Errors!=null)
                {
                    Errors.Clear();
                }
                ApplyErrorStatusChangeToUI();
            }
        }

        #endregion

        #region Methods

        public abstract bool Check();

        #region IComparable Members

        int IComparable.CompareTo(object obj)
        {
            if (!(obj is ProgrammingToolsElement))
                return -1;
            var other = obj as ProgrammingToolsElement;
            return GlobalID.CompareTo(other.GlobalID);
        }

        #endregion

        #region IParsable Members


        #endregion

        public static void resetMaxGlobalId()
        {
            MaxGlobalId = 0;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is ProgrammingToolsElement))
                return false;
            return GlobalID == (obj as ProgrammingToolsElement).GlobalID;
        }

        public abstract void HitActive(FbdFunctionBlock fbInstance);
        public abstract void HitInactive();
        public abstract void RemoveActive_Inacitve();

        public void OpenEditor(FBInstance fbInstance)
        {
            try
            {
                MainManager.MainPage.Invoke(
                    new OpenEditorDelegate(DesktopManagerOpenEditor), fbInstance);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void DesktopManagerOpenEditor(FBInstance fbInstance)
        {
            DesktopManager.Instance.OpenEditor(ParentBody.GetPage(), "", fbInstance);
        }

        public int CompareTo(ProgrammingToolsElement other)
        {
            return other != null ? GlobalID.CompareTo(other.GlobalID) : GlobalID.CompareTo(-1);
        }

        public int CompareTo(object obj)
        {
            return CompareTo(obj as ProgrammingToolsElement);
        }

        public void SynchronizeDependentsHandler()
        {
        }
        #endregion
    }


    public delegate void OpenEditorDelegate(FBInstance fbInstance);
}