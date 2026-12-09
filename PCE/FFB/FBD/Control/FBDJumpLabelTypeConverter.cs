using System.Collections;
using System.ComponentModel;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD.Control
{
    public class FBDJumpLabelTypeConverter : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            ArrayList temp = new ArrayList();
            foreach (GoObject elem in ((FBDJump) context.Instance).GoJump.GoFbdEditor.Document)
                if (elem is GoLabel)
                {
                    temp.Add(((GoLabel) elem).RelatedFBDLabel.Label);
                }
            return new StandardValuesCollection
                (temp.ToArray());
        }
    }
}