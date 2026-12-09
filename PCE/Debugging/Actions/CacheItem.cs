using System;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.Debugging.Actions
{
    #region [ Internal Class ]
    public class CacheItem
    {
        #region [ Variables ]
        private bool isActived;
        private int lineNumber;
        private readonly FbdFunctionBlock fbdInstance;
        private ProgrammingLocation toolsElement;
        #endregion

        #region [ Properties ]
        public FbdFunctionBlock FBDInstance
        {
            get { return fbdInstance; }
        }
        public ProgrammingLocation ToolsElement
        {
            get { return toolsElement; }
            set { toolsElement = value; }
        }
        public int LineNumber
        {
            get { return lineNumber; }
            set { lineNumber = value; }
        }

        public bool IsActived
        {
            get { return isActived; }
            set
            {
                if (isActived != value)
                {
                    if (value) { ToolsElement.HitActive(fbdInstance); }

                    else {ToolsElement.HitInactive(); }

                }
                isActived = value;
            }
        }
        #endregion

        #region [ Constructor ]
        public CacheItem(int lineNumber, FbdFunctionBlock fbdInstance, ProgrammingLocation toolsElement)
        {
            if (fbdInstance == null) throw new ArgumentNullException("fbdInstance");
            if (toolsElement == null) throw new ArgumentNullException("toolsElement");
            if (lineNumber == -1) throw new ArgumentException("lineNumber of fbdInstance can not be -1",
                "lineNumber");

            this.lineNumber = lineNumber;
            this.fbdInstance = fbdInstance;
            this.toolsElement = toolsElement;

        }
        #endregion
    }
    #endregion
}
