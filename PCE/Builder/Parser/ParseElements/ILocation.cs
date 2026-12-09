namespace DXS.PCE.Builder.Parser.ParseElements
{
    public interface ILocation
    {
        bool IsInside(ILocation location);
    }
}