using Microsoft.Xna.Framework;
using Rampastring.XNAUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientGUI
{
    public class IMEWindowManager : WindowManager
    {
        public IMEWindowManager(Game game, GraphicsDeviceManager graphics) : base(game,graphics)
        {
          
        }

        public override void Initialize()
        {
            base.Initialize();

            _nativeWnd = new IMENativeWindow(this.GetWindowHandle());
            _nativeWnd.CandidatesReceived += (s, e) => { if (CandidatesReceived != null) CandidatesReceived(s, e); };

            _nativeWnd.CompositionReceived += (s, e) => { if (CompositionReceived != null) CompositionReceived(s, e); };

            _nativeWnd.ResultReceived += (s, e) => { if (ResultReceived != null) ResultReceived(s, e); };

            _nativeWnd.EnableIME();
        }

        private IMENativeWindow _nativeWnd;

        /// <summary>
        /// Called when the candidates updated
        /// </summary>

        public event EventHandler CandidatesReceived;



        /// <summary>
        /// Called when the composition updated
        /// </summary>

        public event EventHandler CompositionReceived;



        /// <summary>
        /// Called when a new result character is coming
        /// </summary>

        public event EventHandler<IMEResultEventArgs> ResultReceived; 
    }
}
