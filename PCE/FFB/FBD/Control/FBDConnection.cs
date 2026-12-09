using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// This class is similar to PlcOpen "Connection" class
    /// </summary>
    [Serializable]
    public class FBDConnection
    {
        private int startTime = 0;

        public int StartTime
        {
            get { return startTime; }
            set { startTime = value; }
        }

        public FBDConnection(FbdLink pParent)
        {
            parent = pParent;
            sourcePath = new List<PointF>();
        }

        public FbdLink Parent
        {
            get { return parent; }
            set { parent = value; }
        }

        private FbdLink parent;

        public int RefLocal_Id
        {
            get { return refLocal_Id; }
            set { refLocal_Id = value; }
        }

        public string FormalParameter
        {
            get { return formalParameter; }
            set { formalParameter = value; }
        }

        public List<PointF> SourcePath
        {
            get { return sourcePath; }
            set { sourcePath = value; }
        }

        private List<PointF> sourcePath;

        public List<PointF> ImportSourcePath(GoFbdLink pLink)
        {
            sourcePath = new List<PointF>();
            if (pLink != null)
            {
                //	Link.Points

                for (int i = 0; i <= pLink.PointsCount - 1; i++)
                {
                    if (sourcePath.IndexOf(pLink.GetPoint(i)) < 0)
                        sourcePath.Add(pLink.GetPoint(i));
                }
            }
            return sourcePath;
        }

        public List<PointF> ImportSourcePath(FbdLink conn)
        {
            sourcePath = new List<PointF>();
            if (conn != null)
            {
                //	Link.Points

                List<PointF> points = conn.RelativeLinkPoints;
                for (int i = 0; i <= points.Count - 1; i++)
                {
                    if (sourcePath.IndexOf(points[i]) < 0)
                        sourcePath.Add(points[i]);
                }
            }
            return sourcePath;
        }

        private int refLocal_Id = -1;
        private string formalParameter;

        public FBDConnection Clone(FbdLink conectionParent)
        {
            FBDConnection res = new FBDConnection(conectionParent);
            res.FormalParameter = FormalParameter;
            res.refLocal_Id = RefLocal_Id;
            return res;
        }

        //Save the object to xml document
        public void StoreTo(XmlDocument doc, XmlElement newNode)
        {
            XmlHandler.AddAttribute(doc, newNode, "StartTime", StartTime.ToString());
            XmlHandler.AddAttribute(doc, newNode, "refLocalId", RefLocal_Id.ToString());
            if (FormalParameter != "" && FormalParameter != null)
                XmlHandler.AddAttribute(doc, newNode, "formalParameter", FormalParameter);

            if (Parent == null /*|| Parent.Link == null*/)
                return;
            if (Parent.GoFbdLink != null)
                ImportSourcePath(Parent.GoFbdLink);
                    // the links should be taken from GoFBDLink because there is no evenet(I could'nt find any) that updates Link control when link points change
            foreach (PointF position in SourcePath)
            {
                newNode = doc.CreateElement("Position");
                XmlHandler.AddAttribute(doc, newNode, "x", position.X.ToString());
                XmlHandler.AddAttribute(doc, newNode, "y", position.Y.ToString());
            }
        }

        //creating new object from xml
        public static FBDConnection LoadInstanceFrom(XmlElement Node)
        {
            FBDConnection fbdConnection = new FBDConnection(null);
            fbdConnection.LoadFrom(Node);
            return fbdConnection;
        }

        //set the object's variables from xml
        private void LoadFrom(XmlNode Node)
        {
            if (Node.Attributes.GetNamedItem("StartTime") != null &&
                Node.Attributes.GetNamedItem("StartTime").Value != null)
            {
                StartTime = int.Parse(Node.Attributes.GetNamedItem("StartTime").Value);
            }
            if (Node.Attributes.GetNamedItem("refLocalId") != null &&
                Node.Attributes.GetNamedItem("refLocalId").Value != null)
            {
                RefLocal_Id = int.Parse(Node.Attributes.GetNamedItem("refLocalId").Value);
            }
            if (Node.Attributes.GetNamedItem("formalParameter") != null &&
                Node.Attributes.GetNamedItem("formalParameter").Value != null)
            {
                FormalParameter = Node.Attributes.GetNamedItem("formalParameter").Value;
            }


            foreach (XmlNode child in Node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element && child.Name.ToUpper() == "POSITION")
                {
                    PointF result = new PointF();
                    try
                    {
                        result =
                            new PointF(float.Parse(Node.Attributes.GetNamedItem("x").Value),
                                       float.Parse(Node.Attributes.GetNamedItem("y").Value));
                        SourcePath.Add(result);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
        }
    }
}