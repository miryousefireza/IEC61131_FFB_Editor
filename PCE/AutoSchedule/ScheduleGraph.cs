using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.AutoSchedule
{
    public class ScheduleGraph
    {
        private readonly List<GraphNode> _graphNodes = new List<GraphNode>();

        private readonly Dictionary<FbdElement, GraphNode> _blocksNodes = new Dictionary<FbdElement, GraphNode>();

        public DeviceFarinehType DeviceFarinehType { get; set; }

        public List<GraphNode> GraphNodes { get { return _graphNodes; } }

        public Dictionary<FbdElement, GraphNode> BlocksNodes { get { return _blocksNodes; } }

        private List<FbdElement> _deviceFunctionBlocks = new List<FbdElement>();

        public List<FbdElement> DeviceFunctionBlocks { get { return _deviceFunctionBlocks; } }

        public ScheduleGraph(DeviceFarinehType deviceFarinehType)
        {
            DeviceFarinehType = deviceFarinehType;
            _deviceFunctionBlocks.AddRange(deviceFarinehType.RecursiveFunctionBlocks);        
        }

        public ScheduleGraph(IEnumerable<FbdElement> fbdElemets)
        {
            _deviceFunctionBlocks.AddRange(fbdElemets);        
        }
        
        public void FillGraphNodes()
        {
            try
            {
                Main.Migrate.MainManager.WriteInfo("ScheduleGraph: Fill Graphnodes enter");
                BlocksNodes.Clear();
                SorterManager.ProgressManager.SetMainProgress(7);
                var deviceTag = DeviceFarinehType != null ? DeviceFarinehType.DeviceTag : "";
                SorterManager.ProgressManager.MainTaskName = string.Format("Create Graph for Device '{0}'", deviceTag);
                foreach (var fbdFunctionBlock in _deviceFunctionBlocks)
                {
                    var graphNode = GraphNode.CreateGraphNode(fbdFunctionBlock);
                    //if (fbdFunctionBlock is FBDInputVariable || fbdFunctionBlock is FBDInputExpression /*||
                      //  (fbdFunctionBlock is FbdFunctionBlock && ((FbdFunctionBlock)fbdFunctionBlock).IOBlockType == IOBlockType.InputBlock ||
                        //fbdFunctionBlock.ConnectedLHSBlocks.Count == 0)*/)
                        BlocksNodes.Add(fbdFunctionBlock, graphNode);
                }
                SorterManager.ProgressManager.MainValue++;


                SorterManager.ProgressManager.SetSubProgress(BlocksNodes.Count);
                foreach (var blocksNode in BlocksNodes)
                //   if (blocksNode.Key is FbdFunctionBlock)
                {
                    var currentBlock = blocksNode.Key ;
                    var blName = "";
                    if (blocksNode.Key is FbdFunctionBlock)
                        blName = (blocksNode.Key as FbdFunctionBlock).BlockTag;
                    else
                        if(blocksNode.Key is FBDFunction)
                            blName = ((FBDFunction)blocksNode.Key).ResultVariableName;
                    else    
                            blName = blocksNode.Key.Name;

                    SorterManager.ProgressManager.SubTaskName = string.Format("Add Block {0} to Graph.", blName);

                    Main.Migrate.MainManager.WriteInfo("ScheduleGraph: currentBlock = "+ currentBlock.Name);
                    var rightBlocks = GetRightBlocks(currentBlock);
                    var leftBlocks = GetLeftBlocks(currentBlock);
                    var rightBlockNames = "";
                    foreach (FbdElement rightBlock in rightBlocks)
                    {                        
                        rightBlockNames+=((FbdElement)rightBlock).DisplayTitle+"\r\n";                        
                    }

                    var leftBlockNames = "";
                    foreach (FbdElement leftBlock in leftBlocks)
                    {
                        leftBlockNames += ((FbdElement)leftBlock).DisplayTitle + "\r\n";                        

                    }
                    var blockPos = "\r\nBlock =\"" + blName + "\":\r\n Left: \r\n" + leftBlockNames.ToString() + "\n\n\r\n Right:\r\n" + rightBlockNames.ToString();
                    Main.Migrate.MainManager.WriteInfo(blockPos);
                    foreach (var rightBlock in rightBlocks)
                    {
                        if (BlocksNodes.ContainsKey(rightBlock))
                        {
                            blocksNode.Value.AddRightNode(BlocksNodes[rightBlock]);
                        }
                    }

                    foreach (var leftBlock in leftBlocks)
                    {
                        if (BlocksNodes.ContainsKey(leftBlock))
                        {
                            blocksNode.Value.AddLeftNode(BlocksNodes[leftBlock]);
                        }
                    }
                    SorterManager.ProgressManager.SubTaskValue++;
                }
                SorterManager.ProgressManager.MainValue++;

                GraphNodes.Clear();
               foreach(KeyValuePair<FbdElement, GraphNode> keyVal in _blocksNodes)
                   GraphNodes.Add(keyVal.Value);
               //   GraphNodes.AddRange(BlocksNodes.Values.ToList());


                SorterManager.ProgressManager.MainValue++;

                BlocksNodes.Clear();

                SorterManager.ProgressManager.SetSubProgress(GraphNodes.Count);
                SorterManager.ProgressManager.SubTaskName = "Updating Right Blocks in Graph";
                foreach (var graphNode in GraphNodes)
                {
                    graphNode.UpdateRightBlocks();
                    SorterManager.ProgressManager.SubTaskValue++;
                }
                SorterManager.ProgressManager.MainValue++;
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
   //         Main.Migrate.MainManager.WriteError("Fill graph nodes exist");
        }

        private List<FbdElement> GetRightBlocks(FbdElement fbdFunctionBlock)
        {
            //if(fbdFunctionBlock.BlockTag == "CONS")
            {
                
            }
            var res = new List<FbdElement>();
            foreach (var block in fbdFunctionBlock.ConnectedRHSBlocks)
            {
                var fbBlockBase = block as FbdFunctionFunctionBlockBase;
               
                if (fbBlockBase != null && !res.Contains(fbBlockBase) && _deviceFunctionBlocks.Contains(fbBlockBase))
                {
                    res.Add(fbBlockBase);
                }
            }
            {
                foreach (FbdElement rhsElem in fbdFunctionBlock.ConnectedRHSBlocks)
                {
                    //if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                      //  inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                    {
                        var functionBlock = rhsElem;//inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                        if (!res.Contains(functionBlock) && _deviceFunctionBlocks.Contains(functionBlock))
                            res.Add(functionBlock);
                    }
                }
            }
            if (res.Contains(fbdFunctionBlock))
                res.Remove(fbdFunctionBlock);
            return res;
        }

        private List<FbdElement> GetLeftBlocks(FbdElement fbdFunctionBlock)
        {
            var res = new List<FbdElement>();           
            foreach (FbdElement block in fbdFunctionBlock.ConnectedLHSBlocks)
            {
                var fbBlockBase = block ;//as FbdFunctionFunctionBlockBase;
                if (fbBlockBase == null && block is FBDInputExpression)
                {
                    fbBlockBase = (block as FBDInputExpression).ReferredBlock;
                }
                if (fbBlockBase != null && !res.Contains(fbBlockBase) && _deviceFunctionBlocks.Contains(fbBlockBase))
                {
                    res.Add(fbBlockBase);
                }
            }
            //foreach (FbdInputPin inputPin in fbdFunctionBlock.InputPins)
            foreach (FbdElement lhsElem in fbdFunctionBlock.ConnectedLHSBlocks)
            {
                //if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                  //  inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                {
                    var functionBlock = lhsElem;//.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                    if (!res.Contains(functionBlock) && _deviceFunctionBlocks.Contains(fbdFunctionBlock))
                        res.Add(functionBlock);                    
                }
            }
            if (res.Contains(fbdFunctionBlock))
                res.Remove(fbdFunctionBlock);
            return res;
        }

        public List<GraphNode> GetStartNodes()
        {
            var res = new List<GraphNode>();
            foreach (var graphNode in GraphNodes)
            {
                if(graphNode.LeftNodes.Count == 0)
                    res.Add(graphNode);
            }
            if(res.Count == 0 && GraphNodes.Count > 0)
                foreach (var graphNode in GraphNodes)
                {
                    if(graphNode.RightNodes.Count > 0 )
                    {
                        res.Add(graphNode);
                        break;
                    }
                }
            if (res.Count == 0 && GraphNodes.Count > 0)
                res.Add(GraphNodes[0]);

            return res;

        }

        public List<ScheduleGraph> GetSubGraphClusters()
        {
            var res = new List<ScheduleGraph>();
            var visitedNodes = new HashSet<GraphNode>();
            foreach (var node in GraphNodes)
            {
                if (!visitedNodes.Contains(node))
                {
                    var allConnectedNodes = GetAllConnectedNodes(node);
                    ScheduleGraph subGraph;
                    if (DeviceFarinehType != null)
                        subGraph = new ScheduleGraph(DeviceFarinehType);
                    else
                        subGraph = new ScheduleGraph(_deviceFunctionBlocks);
                    subGraph.GraphNodes.AddRange(allConnectedNodes);
                    res.Add(subGraph);
                    visitedNodes.UnionWith(allConnectedNodes);
                }
            }            
            return res;
        }

        private List<GraphNode> GetAllConnectedNodes(GraphNode startNode)
        {
            var stack = new Stack<GraphNode>();
            var visitedNodes = new List<GraphNode>();
            stack.Push(startNode);
            while (stack.Count > 0)
            {
                var curr = stack.Pop();
                if (!visitedNodes.Contains(curr))
                {
                    visitedNodes.Add(curr);
                    foreach (var next in curr.LeftRightNodes)
                    {
                        if (!visitedNodes.Contains(next))
                            stack.Push(next);
                    }
                }
            }
            return visitedNodes;
        }

        public void ChangeRightNodesOrder(bool reverseOrder = false)
        {
            var startNodes = GetStartNodes();
            foreach (var graphNode in startNodes)//???? empty list
            {
                GraphNodes.Remove(graphNode);
            }
            GraphNodes.InsertRange(0, startNodes);
            foreach (var graphNode in GraphNodes)
            {
                graphNode.ChengeRightNodesOrder(reverseOrder);
            }
        }

        public void ClearOnClose()
        {
            _graphNodes.Clear();
            _deviceFunctionBlocks.Clear();
            _blocksNodes.Clear();
            DeviceFarinehType = null;
        }
    }
}
