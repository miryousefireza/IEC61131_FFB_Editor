using System.Windows.Forms;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.Property
{
    public class PropertyManager
    {
        protected MainFormNew MainPage { get; set; }
        protected ImageList ToolBarImages { get; set; }

        private static PropertyManager instance;
        public static PropertyManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new PropertyManager(MainFormNew.Instance, MainManager.PropertyGrid, Instance.ToolBarImages);
                return instance;
            }
        }
        public PropertyManager(MainFormNew mainPage, PropertyGrid mainToolbox, ImageList ToolBarImages)
        {
            MainPage = mainPage;
            pceToolBox = mainToolbox;
            this.ToolBarImages = ToolBarImages;
        }

        private readonly PropertyGrid pceToolBox;

        public PropertyGrid PropertyGrid
        {
            get { return pceToolBox; }
        }
    }
}