namespace DXS.Shared.Communications.Base
{
    public delegate void CommandReceiveHandler(object sender,string command);
    public interface ICommandReceiver
    {
        event CommandReceiveHandler CommandReceived;
        bool SetApplicationPath();
        bool SetWindowName(string name);
    }
}
