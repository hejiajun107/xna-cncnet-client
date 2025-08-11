using System;

namespace DTAClient.Online.EventArguments
{
    /// <summary>
    /// Event arguments for a 
    /// connection attempt.
    /// </summary>
    public class AttemptedServerEventArgs : EventArgs
    {
        public AttemptedServerEventArgs(string serverName)
        {
            ServerName = serverName;
        }

        public string ServerName { get; private set; }
    }
}
