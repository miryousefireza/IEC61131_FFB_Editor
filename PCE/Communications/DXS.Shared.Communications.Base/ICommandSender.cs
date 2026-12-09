namespace DXS.Shared.Communications.Base
{
    public interface ICommandSender
    {
        bool OpenReceiver(params string[] args);
        bool Send(string command);
        bool CloseReceiver();

        string GetApplicationPathReceiver();
        string GetWindowNameReceiver();

        bool IsReceiverRunning { get; }
    }
}
