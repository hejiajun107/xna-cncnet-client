using Microsoft.Xna.Framework.Graphics;
using Rampastring.Tools;
using Rampastring.XNAUI;
using Rampastring.XNAUI.XNAControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientGUI
{
    public class XNACustomTrackerBar : XNATrackbar
    {
        public XNACustomTrackerBar(WindowManager windowManager) : base(windowManager)
        {
        }

        public override void ParseAttributeFromINI(IniFile iniFile, string key, string value)
        {
            switch (key)
            {
                case "ButtonTexture":
                    var str = iniFile.GetStringValue(base.Name, "ButtonTexture", "");
                    if(!string.IsNullOrEmpty(str))
                    ButtonTexture = AssetLoader.LoadTexture(str) ;
                    break;
                default:
                    base.ParseAttributeFromINI(iniFile, key, value);
                    break;
            }
        }

    }
}



