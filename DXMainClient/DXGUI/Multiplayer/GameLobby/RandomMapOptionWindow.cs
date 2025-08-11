using ClientCore;
using ClientGUI;
using DTAClient.Domain.Multiplayer.CnCNet;
using DTAClient.DXGUI.Multiplayer.CnCNet;
using Microsoft.Xna.Framework;
using Rampastring.XNAUI;
using Rampastring.XNAUI.XNAControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTAClient.DXGUI.Multiplayer.GameLobby
{
    public class RandomMapOptionWindow : XNAWindow
    {
        public RandomMapOptionWindow(WindowManager windowManager) : base(windowManager)
        {
        }


        public event EventHandler Cancelled;
        public event EventHandler<RandomMapCreationEventArgs> MapCreated;

        private XNALabel lblMaxPlayers;
        private XNAClientDropDown ddMaxPlayers;


        private XNALabel lblType;
        private XNAClientDropDown ddType;

        private XNALabel lblSize;
        private XNAClientDropDown ddSize;


        private XNALabel lblDamage;
        private XNAClientDropDown ddDamage;

        private XNAButton btnCancel;
        private XNAButton btnConfirm;



        public override void Initialize()
        {

            Name = "RandomMapWindow";
            Width = 460 + UIDesignConstants.EMPTY_SPACE_SIDES * 2 +
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN * 2;
            BackgroundTexture = AssetLoader.LoadTexture("gamecreationoptionsbg.png");
        

            ddMaxPlayers = new XNAClientDropDown(WindowManager);
            ddMaxPlayers.Name = nameof(ddMaxPlayers);
            ddMaxPlayers.ClientRectangle = new Rectangle(Width - 150 - UIDesignConstants.EMPTY_SPACE_SIDES -
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN, UIDesignConstants.EMPTY_SPACE_TOP +
                UIDesignConstants.CONTROL_VERTICAL_MARGIN, 150, 21);
            for (int i = 8; i > 1; i--)
                ddMaxPlayers.AddItem(i.ToString());
            ddMaxPlayers.SelectedIndex = 0;

            lblMaxPlayers = new XNALabel(WindowManager);
            lblMaxPlayers.Name = nameof(lblMaxPlayers);
            lblMaxPlayers.ClientRectangle = new Rectangle(UIDesignConstants.EMPTY_SPACE_SIDES +
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN, ddMaxPlayers.Y + 1, 0, 0);
            lblMaxPlayers.Text = "最大玩家数:";



            ddType = new XNAClientDropDown(WindowManager);
            ddType.Name = nameof(ddType);
            ddType.ClientRectangle = new Rectangle(ddMaxPlayers.X, ddMaxPlayers.Bottom + 20,
               ddMaxPlayers.Width, 21);

            ddType.AddItem(new XNADropDownItem() { Text = "温和", Tag = "TEMPERATE" });
            ddType.AddItem(new XNADropDownItem() { Text = "温和岛屿", Tag = "TEMPERATE_Islands" });
            //ddType.AddItem(new XNADropDownItem() { Text = "雪地", Tag = "SNOW" });
            //ddType.AddItem(new XNADropDownItem() { Text = "城区", Tag = "URBAN" });
            ddType.AddItem(new XNADropDownItem() { Text = "沙漠", Tag = "DESERT" });
            ddType.AddItem(new XNADropDownItem() { Text = "新城区", Tag = "NEWURBAN" });
            //ddType.AddItem(new XNADropDownItem() { Text = "月球", Tag = "LUNAR" });
            ddType.SelectedIndex = 0;

            lblType = new XNALabel(WindowManager);
            lblType.Name = nameof(lblType);
            lblType.ClientRectangle = new Rectangle(UIDesignConstants.EMPTY_SPACE_SIDES +
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN, ddType.Y + 1, 0, 0);
            lblType.Text = "地形";



            ddSize = new XNAClientDropDown(WindowManager);
            ddSize.Name = nameof(ddSize);
            ddSize.ClientRectangle = new Rectangle(ddMaxPlayers.X, ddType.Bottom + 20,
               ddMaxPlayers.Width, 21);

            ddSize.AddItem("小"); //60*60
            ddSize.AddItem("中"); //100*100
            ddSize.AddItem("大"); //150*150
            ddSize.AddItem("极大"); //200*200
            ddSize.SelectedIndex = 0;

            lblSize = new XNALabel(WindowManager);
            lblSize.Name = nameof(lblSize);
            lblSize.ClientRectangle = new Rectangle(UIDesignConstants.EMPTY_SPACE_SIDES +
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN, ddSize.Y + 1, 0, 0);
            lblSize.Text = "大小";



            ddDamage = new XNAClientDropDown(WindowManager);
            ddDamage.Name = nameof(ddDamage);
            ddDamage.ClientRectangle = new Rectangle(ddMaxPlayers.X, ddSize.Bottom + 20,
               ddMaxPlayers.Width, 21);

            ddDamage.AddItem("完好"); //60*60
            ddDamage.AddItem("正常"); //100*100  damage 0.01~0.05
            ddDamage.AddItem("严重"); //150*150  0.05 ~ 0.1

            ddDamage.SelectedIndex = 0;

            lblDamage = new XNALabel(WindowManager);
            lblDamage.Name = nameof(lblSize);
            lblDamage.ClientRectangle = new Rectangle(UIDesignConstants.EMPTY_SPACE_SIDES +
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN, ddDamage.Y + 1, 0, 0);
            lblDamage.Text = "战损";


            btnConfirm = new XNAClientButton(WindowManager);
            btnConfirm.Name = nameof(btnConfirm);
            btnConfirm.ClientRectangle = new Rectangle(lblDamage.X, ddDamage.Bottom + 20, UIDesignConstants.BUTTON_WIDTH_133, UIDesignConstants.BUTTON_HEIGHT);
            btnConfirm.Text = "生成";
            btnConfirm.LeftClick += BtnConfirm_LeftClick;

            btnCancel = new XNAClientButton(WindowManager);
            btnCancel.Name = nameof(btnCancel);
            btnCancel.ClientRectangle = new Rectangle(Width - UIDesignConstants.BUTTON_WIDTH_133 - UIDesignConstants.EMPTY_SPACE_SIDES -
                UIDesignConstants.CONTROL_HORIZONTAL_MARGIN, btnConfirm.Y, UIDesignConstants.BUTTON_WIDTH_133, UIDesignConstants.BUTTON_HEIGHT);
            btnCancel.Text = "取消";
            btnCancel.LeftClick += BtnCancel_LeftClick;






            AddChild(ddMaxPlayers);
            AddChild(lblMaxPlayers);

            AddChild(ddType);
            AddChild(lblType);

            AddChild(ddSize);
            AddChild(lblSize);

            AddChild(ddDamage);
            AddChild(lblDamage);

            AddChild(btnConfirm);
            AddChild(btnCancel);


            base.Initialize();

            Height = btnCancel.Bottom + UIDesignConstants.CONTROL_VERTICAL_MARGIN + UIDesignConstants.EMPTY_SPACE_BOTTOM;

            CenterOnParent();
          
        }


        private void BtnCancel_LeftClick(object sender, EventArgs e)
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }

        private void BtnConfirm_LeftClick(object sender, EventArgs e)
        {
            var maxPlayer = int.Parse(ddMaxPlayers.SelectedItem.Text);
            var type = ddType.SelectedItem.Tag.ToString();
            var size = ddSize.SelectedIndex;
            var damage = ddDamage.SelectedIndex;
            MapCreated?.Invoke(this, new RandomMapCreationEventArgs(maxPlayer, type, size, damage));
        }

        public void StartCreate()
        {
            btnConfirm.Disable();
            btnCancel.Disable();
        }

        public void Refresh()
        {
            btnConfirm.Enable();
            btnCancel.Enable();
        }

    }


    public class RandomMapCreationEventArgs : EventArgs
    {
        public RandomMapCreationEventArgs(int maxPlayers,string type,int mapSize,int damage)
        {
            MaxPlayers = maxPlayers;
            MapSize = mapSize;
            Type = type;
            Damage = damage;
        }

        public int MaxPlayers { get; private set; }
        public int MapSize { get; private set; }
        public string Type { get; private set; }

        public int Damage { get;private set; }
    }

}
