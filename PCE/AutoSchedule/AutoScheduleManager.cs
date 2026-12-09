using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProgressBarForm;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.AutoSchedule
{
    public abstract class SorterManager
    {
        private static TwoProgressBarManager _progressManager;
        public static TwoProgressBarManager ProgressManager
        {
            get
            {
                if (_progressManager == null)
                {
                    _progressManager = new TwoProgressBarManager();
                    _progressManager.GetProgressInstanceAndShowIt("Sorting Function Blocks...", false);
                }
                return _progressManager;
            }
        }


        protected static void SetProgressManagerToNull()
        {
            if (_progressManager != null)
                _progressManager.Close();
            _progressManager = null;
        }

    }

    public class AutoScheduleManager : SorterManager
    {


        private static AutoScheduleManager _instance;

        public static AutoScheduleManager Instance
        {
            get
            {
                if(_instance == null)
                    _instance = new AutoScheduleManager();
                return _instance;
            }
        }


        public List<GraphNode> GetNodesLevel(DeviceFarinehType deviceFarinehType)
        {
                                 return null;

            }
        public List<GraphNode> GetNodesCluster(DeviceFarinehType deviceFarinehType)
        {
            return null;


        }

        public List<GraphNode> GetNodesClusterLevel(DeviceFarinehType deviceFarinehType)
        {
            return null;

        }



        public void DoAutoScheduleForDevices(List<DeviceFarinehType> deviceFarinehTypes)
        {
            foreach (var deviceFarinehType in deviceFarinehTypes)
            {
                Main.Migrate.MainManager.WriteInfo("GetBlocksLevel(deviceFarinehType)");
                var a1 = GetNodesLevel(deviceFarinehType);
                Main.Migrate.MainManager.WriteInfo("GetBlocksCluster(deviceFarinehType)");
                var a2 = GetNodesCluster(deviceFarinehType);
                Main.Migrate.MainManager.WriteInfo("GetBlocksClusterLevel(deviceFarinehType)");
                var a3 = GetNodesClusterLevel(deviceFarinehType);
            }
        }

        

        public void ClearOnClose()
        {
            _instance = null;
        }
    }

    public class ExecutionOrderSorter : SorterManager
    {


        private static ExecutionOrderSorter _instance;

        public static ExecutionOrderSorter Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ExecutionOrderSorter();
                return _instance;
            }
        }


        public List<GraphNode> GetNodesLevel(IEnumerable<FbdFunctionFunctionBlockBase> fbdFunctionFunctionBlockBases)
        {
            return null;

        }

        public List<GraphNode> GetNodesClusterLevel(IEnumerable<FbdFunctionFunctionBlockBase> fbdFunctionFunctionBlockBases)
        {
            return null;

        }


        public List<List<GraphNode>> GetNodesClusterSeperateClusters(IEnumerable<FbdFunctionFunctionBlockBase> fbdFunctionFunctionBlockBases)
        {
            return null;
        }



        public void ClearOnClose()
        {
            _instance = null;
        }
    }
}
