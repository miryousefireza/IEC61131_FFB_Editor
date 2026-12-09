using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.VariableManagement
{
    public interface IVariableManagerContainer
    {
        PouBase PouBase { get; }
    }
}
