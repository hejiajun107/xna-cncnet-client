using Microsoft.Xna.Framework;
using Rampastring.Tools;
using Rampastring.XNAUI;
using Rampastring.XNAUI.XNAControls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientGUI
{
    public class XNADynamicLabel : XNALabel
    {
        public XNADynamicLabel(WindowManager windowManager) : base(windowManager)
        {
        }

    
        public override void Initialize()
        {
            base.Initialize();
        }

        public int Interval { get; set; } = 1000;

        public List<string> Texts { get; set; } = new List<string>();//new List<string>();

        public override void ParseAttributeFromINI(IniFile iniFile, string key, string value)
        {
            switch (key)
            {
                case "TextList":
                    {
                        Texts = value.Split('@').ToList();
                        Text = GetRandomText();
                        break;
                    }
                case "Interval":
                    {
                        Interval = Convert.ToInt32(value);
                        break;
                    }
                default:
                    {
                        base.ParseAttributeFromINI(iniFile, key, value);
                        break;
                    }
            }
        }

        Stopwatch sw = Stopwatch.StartNew();
        Random random = new Random();

        private string GetRandomText()
        {
            if (Texts == null)
                return "";

            if (Texts.Count() <= 0)
                return "";

            return Texts[random.Next(0, Texts.Count())];
        }

        public override void Update(GameTime gameTime)
        {
            if (sw.ElapsedMilliseconds >= Interval)
            {
                sw.Restart();
                Text = GetRandomText();
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);
        }

   
    }
}
