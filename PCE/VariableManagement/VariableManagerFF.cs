using System;
using DXS.Components.DataTypes;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ParamDisplayTypes;

namespace DXS.PCE.VariableManagement
{
    [Serializable]
    public class VariableManagerFF : VariableManager
    {
        public VariableManagerFF(IVariableManagerContainer container,VariableManagerType vmType)
            : base(container,vmType)
        {
        }

        public void AddVariable(VariableClass variableClass, string pVarName, string pVarType, string pInitialValue,
                                ParameterModel pParameterModel, ParameterUnitsModifierType pParameterUnitsModifierType,
                                bool pRangeCheck, bool pReadOnly, ParameterStorageType pStorageType, int pSize,
                                string pValidRange, ParamDisplayType pParamDisplayType)
        {
            VarCollection varCollection = getVarCollection(variableClass);
            if (varCollection != null)
                varCollection.AddVariable(uint.MaxValue, /*pRelativeIndex,*/pVarName, pVarType, pInitialValue,
                                                pParameterModel, pParameterUnitsModifierType, pRangeCheck, pReadOnly,
                                                pStorageType, pSize, pValidRange, pParamDisplayType);
              
        }


        public override VariableManager Clone(IVariableManagerContainer container,VariableManagerType vmType)
        {
            VariableManager clone = new VariableManagerFF(container,vmType);
            clone.Import(this);
            return clone;
        }

        public override VariableBase CreateVariable(VarCollection vc)
        {
            if ((vc.VarClass == VariableClass.FunctionBock) ||
                (vc.VarClass == VariableClass.Function))
                return new FBInstance(vc,null);
            else if (vc.VarClass == VariableClass.AccessVar)
                return new AccessVariable(vc);
            return new VariableFF(vc);
        }
    }
}