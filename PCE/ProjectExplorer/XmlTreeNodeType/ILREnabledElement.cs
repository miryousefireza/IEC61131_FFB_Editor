using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    interface ILREnabledElement
    {
    //    bool LanRedundancyEnabled { get; set; }
        uint LRSettingDiagMsgInterval { get; set; }
        uint LRSettingIp { get; set; }
        uint LRSetting_AgingTime { get; set; }
    }
}
