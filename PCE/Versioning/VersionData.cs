
namespace DXS.PCE.Versioning
{
    public class VersionData
    {
        private readonly FullVersion version;

        public FullVersion Version
        {
            get { return version; }
        }

        public VersionData(FullVersion version)
        {
            this.version = version;
        }


    }
}
