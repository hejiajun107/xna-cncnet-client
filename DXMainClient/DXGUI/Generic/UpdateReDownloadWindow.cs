using ClientGUI;
using Microsoft.Xna.Framework;
using Rampastring.XNAUI;
using Rampastring.XNAUI.XNAControls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DTAClient.DXGUI.Generic.UpdateQueryWindow;

namespace DTAClient.DXGUI.Generic
{
    public class UpdateReDownloadWindow : XNAWindow
    {
        public UpdateReDownloadWindow(WindowManager windowManager) : base(windowManager)
        {

        }

        XNALabel lblTitle;
        XNALabel lblDesc;
        XNALabel download1;
        XNALabel download2;

        public delegate void UpdateReDownloadDeclinedEventHandler(object sender, EventArgs e);
        public event UpdateReDownloadDeclinedEventHandler UpdateReDownloadDeclined;
        public override void Initialize()
        {
            Name = nameof(UpdateReDownloadWindow);

            Name = "UpdateQueryWindow";
            ClientRectangle = new Rectangle(0, 0, 580, 200);

     

            BackgroundTexture = AssetLoader.CreateTexture(AssetLoader.GetColorFromString("0,0,0,127"), Width, Height);
            //BackgroundTexture = AssetLoader.LoadTexture("updatequerybg.png");


            lblTitle = new XNALabel(WindowManager);
            lblTitle.Text = "检测到新的版本";
            lblTitle.ClientRectangle = new Rectangle(12, 9, 0, 20);
            lblTitle.Name = nameof(lblTitle);

            lblDesc = new XNALabel(WindowManager);
            lblDesc.Text = "";
            lblDesc.ClientRectangle = new Rectangle(12, lblTitle.Height + lblTitle.Y + 9, 0, 0);
            lblDesc.Name = nameof(lblTitle);

            download1 = new XNALabel(WindowManager);
            download1.Text = "下载地址1:";
            download1.ClientRectangle = new Rectangle(12, 20 + lblDesc.Y + 9, 0, 20);
            download1.Name = nameof(download1);
            download1.LeftClick += (s, e) =>
            {
                if(!string.IsNullOrEmpty(downloadUrl1))
                {
                    Process.Start(downloadUrl1);
                }
            };

            download2 = new XNALabel(WindowManager);
            download2.Text = "下载地址2:";
            download2.ClientRectangle = new Rectangle(12, 40 + download1.Y + 9, 0, 20);
            download2.Name = nameof(download2);
            download2.LeftClick += (s, e) =>
            {
                if (!string.IsNullOrEmpty(downloadUrl2))
                {
                    Process.Start(downloadUrl2);
                }
            };

            var btnCancel = new XNAClientButton(WindowManager);
            btnCancel.ClientRectangle = new Rectangle(420, 50 + download2.Y, UIDesignConstants.BUTTON_WIDTH_133, UIDesignConstants.BUTTON_HEIGHT);
            btnCancel.Text = "返回";
            btnCancel.LeftClick += (s, e) =>
            {
                UpdateReDownloadDeclined?.Invoke(this, e);
            }; 

            AddChild(lblTitle);
            AddChild(lblDesc);
            AddChild(download1);
            AddChild(download2);
            AddChild(btnCancel);

            //base.Initialize();

            Width = 580;
            Height = 200;

            CenterOnParent();

        }

        private string downloadUrl1;
        private string downloadUrl2;

        public void SetDescription(VersionCheckDownloadResult versionInfo)
        {
            lblTitle.Text = $"检测到新的版本{versionInfo.NextVersion}";
            lblDesc.Text = $"当前版本无法在线更新到最新版本，请点击以下地址手动下载。";
            downloadUrl1 = versionInfo.DownloadUrl1;
            downloadUrl2 = versionInfo.DownloadUrl2;
            download1.Text = $"下载地址1：{Environment.NewLine}{downloadUrl1}";
            download2.Text = $"下载地址2：{Environment.NewLine}{downloadUrl2}";

        }
    }

    public class VersionCheckDownloadResult
    {
        public string NextVersion { get; set; }
        public bool NeedDownload { get; set; } = false;
        public string DownloadUrl1 { get; set; }
        public string DownloadUrl2 { get; set; }
    }
}
