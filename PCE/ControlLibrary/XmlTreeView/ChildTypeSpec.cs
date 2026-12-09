namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    public class ChildTypeSpec
    {
        private readonly string typeName;

        public ChildTypeSpec(string typeName)
        {
            this.typeName = typeName;
        }

        public string TypeName
        {
            get { return typeName; }
        }

        public string Drop { get; set; }

        public string Add { get; set; }

        public string Availability { get; set; }
    }
}