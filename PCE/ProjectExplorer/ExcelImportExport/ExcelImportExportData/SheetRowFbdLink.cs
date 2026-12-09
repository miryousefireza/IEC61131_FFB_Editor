using System.Collections.Generic;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public class SheetRowFbdLink : ExcelSheetRow
    {
        #region Fields

        private int _sourceID;
        private int _destinationID;
        private string _sourceBlockTag="";
        private string _destinationBlockTag="";
        private string _sourcePinName="";
        private string _destinationPinName="";
        private string _sourceLinkType="" ;

        #endregion

        #region Properties

        public FbdInputPin FbdLinkPin { get; private set; }

        [ExcelImportExport("1")]
        public int SourceID
        {
            get
            {
                if (FbdLinkPin != null)
                    _sourceID = FbdLinkPin.InputLink.SourceConnection.Container.LocalId;
                return _sourceID;
            }
            set { _sourceID = value; }
        }

        [ExcelImportExport("2")]
        public int DestinationID
        {
            get
            {
                if (FbdLinkPin != null)
                    _destinationID = FbdLinkPin.InputLink.DestinationConnection.Container.LocalId;
                return _destinationID;
            }
            set { _destinationID = value; }
        }

        [ExcelImportExport("3")]
        public string SourceBlockTag
        {
            get
            {
                if (FbdLinkPin != null)
                    _sourceBlockTag = FbdLinkPin.InputLink.SourceFunctionBlock != null
                                          ? FbdLinkPin.InputLink.SourceFunctionBlock.BlockTag
                                          : "";
                return _sourceBlockTag;
            }
            set { _sourceBlockTag = value; }
        }

        [ExcelImportExport("4")]
        public string DestinationBlockTag
        {
            get
            {
                if (FbdLinkPin != null)
                    _destinationBlockTag = FbdLinkPin.InputLink.DestinationFunctionBlock != null
                                               ? FbdLinkPin.InputLink.DestinationFunctionBlock.BlockTag
                                               : "";
                return _destinationBlockTag;
            }
            set { _destinationBlockTag = value; }
        }

        [ExcelImportExport("5")]
        public string SourcePinName
        {
            get
            {
                if (FbdLinkPin != null)
                {
                    _sourcePinName = FbdLinkPin.InputLink.SourceConnection.Name;
                    if (SourceLinkType == SourceBlockType.Expression.ToString() && _sourcePinName.StartsWith(SourceBlockTag+"."))
                    {
                        _sourcePinName = _sourcePinName.Replace(SourceBlockTag + ".", "");
                    }
                }
                return _sourcePinName;
            }
            set { _sourcePinName = value; }
        }

        [ExcelImportExport("6")]
        public string DestinationPinName
        {
            get
            {
                if (FbdLinkPin != null)
                    _destinationPinName = FbdLinkPin.Name;
                return _destinationPinName;
            }
            set { _destinationPinName = value; }

        }

        [ExcelImportExport("7")]
        public string SourceLinkType
        {
            get
            {
                if (FbdLinkPin != null)
                {
                    if (FbdLinkPin.InputLink.SourceConnection.Container is FBDInputExpression)
                        _sourceLinkType = SourceBlockType.Expression.ToString();
                    else
                        _sourceLinkType = SourceBlockType.Block.ToString();
                }                
                return _sourceLinkType;
            }
            set { _sourceLinkType = value; }

        }

        #endregion

        public SheetRowFbdLink()
        {
        }

        public SheetRowFbdLink(FbdInputPin fbdLinkPin)
        {
            FbdLinkPin = fbdLinkPin;
        }

        public void AddLink()
        {
            FbdLink link;
            FbdInputPin destinationPin = null;
            FbdOutputPin sourcePin = null;

          

            //if (sourceBlock != null && destBlock != null)
            //{
            //    if (SourceLinkType == SourceBlockType.Block.ToString())
            //    {
            //        foreach (FbdOutputPin outputPin in sourceBlock.OutputPins)
            //            if (outputPin.Name == SourcePinName)
            //            {
            //                sourcePin = outputPin;
            //                break;
            //            }
            //    }
            //    else
            //    {
            //        //Finding Experssion in destination Body
            //        var body = destBlock.ParentBody as FFB.FBD.BodyFbd;
            //        if (body != null)
            //        {
            //            var experssion = body.FindFbdElementByLocalId(SourceID);
            //            if (experssion == null || !(experssion is FBDInputExpression))
            //                experssion = body.FindFbdExpressionByCaption(SourceBlockTag + "." + SourcePinName);
            //            if (experssion == null)
            //                experssion = body.FindFbdExpressionByCaption(SourcePinName);                                           
            //            var fbdInputExperssion = experssion as FBDInputExpression;
            //            if (fbdInputExperssion != null)
            //                sourcePin = fbdInputExperssion.OutputPin;
            //        }
            //    }
            //    foreach (FbdInputPin inputPin in destBlock.InputPins)
            //        if (inputPin.Name == DestinationPinName)
            //        {
            //            destinationPin = inputPin;
            //            break;
            //        }
            //}

            //adding the link
            if (sourcePin != null && destinationPin != null)
            {
                link = new FbdLink();
                link.SourceConnection = sourcePin;
                link.DestinationConnection = destinationPin;
                ((FbdInputPin) destinationPin).InputLink = link;
            }
        }

        public bool IsValidRow(out string errorMessage, int sheetRowIndex, List<int> experssionsLocalIds)
        {
            var res = base.IsValidRow(out errorMessage, sheetRowIndex);
            if (string.IsNullOrEmpty(SourceBlockTag) && !experssionsLocalIds.Contains(SourceID))
            {
                errorMessage = string.Format("SourceBlockTag is null in row '{0}' in Link sheet", sheetRowIndex);
                return false;
            }
            if (string.IsNullOrEmpty(DestinationBlockTag) && !experssionsLocalIds.Contains(DestinationID))
            {
                errorMessage = string.Format("DestinationBlockTag is null in row '{0}' in Link sheet", sheetRowIndex);
                return false;
            }
            if (string.IsNullOrEmpty(SourcePinName))
            {
                errorMessage = string.Format("SourcePinName is null in row '{0}' in Link sheet", sheetRowIndex);
                return false;
            }
            if (string.IsNullOrEmpty(DestinationPinName))
            {
                errorMessage = string.Format("DestinationPinName is null in row '{0}' in Link sheet", sheetRowIndex);
                return false;
            }

         

            return res;
        }

        public override string ToString()
        {
            return SourceBlockTag + ":" + SourcePinName + "==>" + DestinationBlockTag + ":" + DestinationPinName;
        }
    }

    public enum SourceBlockType
    {
        Block, Expression
    }
}
