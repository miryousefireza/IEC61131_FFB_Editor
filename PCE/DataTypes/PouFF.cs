using System;
using System.ComponentModel;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Naming;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    internal class PouFF : PouBase
    {
        public PouFF(string pPouName, PouType pType, BlockPouTypeEnum pBlockPouTypeEnum) : base(pPouName, pType, pBlockPouTypeEnum)
        {
        }

        public PouFF(string name, string pouTypeName, BlockPouTypeEnum pBlockPouTypeEnum) : base(name, pouTypeName, pBlockPouTypeEnum)
        {
        }

        protected override VariableManager CreateVariableManager(IVariableManagerContainer vmContainer)
        {
            try
            {
                VariableManager vm = new VariableManagerFF(this,VariableManagerType.Pou);

                if (BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
                {
                    vm.AddManualParameters(this);
                }
                return vm;
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return null;

        }

        [Browsable(false)]
        public override NameManagerBase NameManager
        {
            get { return BlockDepository.Instance.NameManager; }
        }

    }
}