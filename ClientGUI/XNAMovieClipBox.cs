/**
 * Author: hejiajun107
 * GitHub: https://github.com/hejiajun107
 * Description: This is a componennt display spritesheet anim in cncnet client used in mod 世纪之战
 */



using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using Rampastring.Tools;
using Rampastring.XNAUI;
using Rampastring.XNAUI.XNAControls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ClientGUI
{
    public class XNAMovieClipBox : XNAControl
    {
        public XNAMovieClipBox(WindowManager windowManager,string spritePath) : base(windowManager)
        {
            SpritePath = Path.Combine("./Resources", spritePath);
        }

        private string SpritePath;
        List<Texture2D> _textures = new List<Texture2D>();
        private int _offest = 0;

        public override void Initialize()
        {
            if (!string.IsNullOrEmpty(SpritePath))
            {
                if (File.Exists(SpritePath))
                {
                    using (StreamReader sr = new StreamReader(SpritePath + ".json"))
                    {
                        var json = sr.ReadToEnd();
                        var data = JsonConvert.DeserializeObject<List<ResourceMetaData>>(json);
                        using (FileStream fs = new FileStream(SpritePath, FileMode.Open))
                        {
                            var b = new byte[fs.Length];
                            fs.Read(b, 0, b.Length);
                            foreach (var meta in data)
                            {
                                using (var ms = new MemoryStream())
                                {
                                    ms.Write(b, (int)meta.offset, meta.length);
                                    _textures.Add(Texture2D.FromStream(Game.GraphicsDevice, ms));
                                }
                            }
                        }
                    }
                }
            }
            base.Initialize();
        }

        public event EventHandler Ended;

        public override void Update(GameTime gameTime)
        {
            if(Visible)
            {
                if (_textures.Count() > 0)
                {
                    _offest++;
                    if (_offest > _textures.Count() - 1)
                    {
                        _offest = 0;
                        Ended?.Invoke(this, new EventArgs());
                    }
                }
            }
      
            base.Update(gameTime);
        }

        public override void ParseAttributeFromINI(IniFile iniFile, string key, string value)
        {
            base.ParseAttributeFromINI(iniFile, key, value);
        }


        public override void Draw(GameTime gameTime)
        {
            if(Visible)
            {
                if (_textures.Count() > 0)
                {
                    Color remapColor = base.RemapColor;
                    DrawTexture(_textures[_offest], new Rectangle(0, 0, this.Width, this.Height), remapColor);
                }
                base.Draw(gameTime);
            }
        }
        
    }

    public class BinaryResource
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// src
        /// </summary>
        public byte[] src { get; set; }
    }

    public class ResourceMetaData
    {
        public string name { get; set; }
        public long offset { get; set; }
        public int length { get; set; }
    }
}
