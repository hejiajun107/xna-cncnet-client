using ClientCore;
using ClientGUI;
using DTAConfig.Properties;
using Microsoft.Xna.Framework;
using Rampastring.Tools;
using Rampastring.XNAUI;
using Rampastring.XNAUI.XNAControls;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DTAConfig.OptionPanels
{
    class ReshadeOptionPanel : XNAOptionsPanel
    {
        public ReshadeOptionPanel(WindowManager windowManager, UserINISettings iniSettings)
         : base(windowManager, iniSettings)
        {
        }

        private XNALabel lblDesc;
        private XNAClientCheckBox chkDayAndNight;
        private XNAClientCheckBox chkWaterImprovement;
        private XNAClientCheckBox chkCloud;
        private XNAClientCheckBox chkMagicBloom;
        private XNAClientCheckBox chkHDR;
        private XNAClientCheckBox chkClarity;
        private XNAClientCheckBox chkColorful;

        private XNAClientDropDown ddBloom;

        private XNALabel lblHint;

        private string reshadeIniFileName = "DefaultPreset.ini";


        public override void Initialize()
        {
            base.Initialize();

            Name = "ReshadeOptionPanel";

            lblDesc = new XNALabel(WindowManager);
            lblDesc.Name = nameof(lblDesc);
            lblDesc.ClientRectangle = new Rectangle(
                20,
                20, 0, 0);
            lblDesc.Text = "选择需要开启的Reshade效果：（需要在显示->渲染器选择画质增强）";

            var lblBloom = new XNALabel(WindowManager);
            lblBloom.Name = nameof(lblDesc);
            lblBloom.ClientRectangle = new Rectangle(
                lblDesc.X,
                lblDesc.Bottom + 30, 0, 0);
            lblBloom.Text = "辉光强度：";

            //bloom
            ddBloom = new XNAClientDropDown(WindowManager);
            ddBloom.Name = "ddBloom";
            ddBloom.ClientRectangle = new Rectangle(lblBloom.Right + 12, lblBloom.Y - 2, 80, 19);
            ddBloom.AddItem("无");
            ddBloom.AddItem("低");
            ddBloom.AddItem("中");
            ddBloom.AddItem("高(推荐)");
            ddBloom.AddItem("超高");


            chkDayAndNight = new XNAClientCheckBox(WindowManager);
            chkDayAndNight.Name = "chkDayAndNight";
            chkDayAndNight.ClientRectangle = new Rectangle(
                lblBloom.X,
                lblBloom.Bottom + 16, 0, 0);
            chkDayAndNight.Text = "昼夜变化，开启后游戏会进入昼夜循环，不建议在黑夜地图使用该效果";

            chkWaterImprovement = new XNAClientCheckBox(WindowManager);
            chkWaterImprovement.Name = nameof(chkWaterImprovement);
            chkWaterImprovement.ClientRectangle = new Rectangle(
               chkDayAndNight.X,
               chkDayAndNight.Bottom + 30, 0, 0);
            chkWaterImprovement.Text = "水面增强，开启后会替换游戏的水面";

            chkCloud = new XNAClientCheckBox(WindowManager);
            chkCloud.Name = nameof(chkWaterImprovement);
            chkCloud.ClientRectangle = new Rectangle(
               chkWaterImprovement.X,
               chkWaterImprovement.Bottom + 30, 0, 0);
            chkCloud.Text = "云层渲染，开启后会有云层效果，较占显卡资源，建议根据情况开启";

            //magicbloom
            chkMagicBloom = new XNAClientCheckBox(WindowManager);
            chkMagicBloom.Name = nameof(chkMagicBloom);
            chkMagicBloom.ClientRectangle = new Rectangle(
               chkCloud.X,
               chkCloud.Bottom + 30, 0, 0);
            chkMagicBloom.Text = "辉光增强，增强游戏的辉光效果";





            //hdr
            chkHDR = new XNAClientCheckBox(WindowManager);
            chkHDR.Name = nameof(chkHDR);
            chkHDR.ClientRectangle = new Rectangle(
               chkCloud.X,
               chkCloud.Bottom + 30, 0, 0);
            chkHDR.Text = "HDR，高动态范围成像";

            //Clarity
            chkClarity = new XNAClientCheckBox(WindowManager);
            chkClarity.Name = nameof(chkClarity);
            chkClarity.ClientRectangle = new Rectangle(
               chkHDR.X,
               chkHDR.Bottom + 30, 0, 0);
            chkClarity.Text = "清晰化，强化纹理";

            //Colourfulness
            chkColorful = new XNAClientCheckBox(WindowManager);
            chkColorful.Name = nameof(chkColorful);
            chkColorful.ClientRectangle = new Rectangle(
               chkClarity.X,
               chkClarity.Bottom + 30, 0, 0);
            chkColorful.Text = "高对比度，提高游戏的色彩对比度，使颜色更鲜艳";

            lblHint = new XNALabel(WindowManager);
            lblHint.Name = nameof(lblHint);
            lblHint.ClientRectangle = new Rectangle(
             chkColorful.X,
             chkColorful.Bottom + 50, 0, 0);
            lblHint.Text = "*以上效果根据自己喜好和游戏实际内实际效果开启，并非全部开启效果最佳";

            //chkScrollCoasting = new XNAClientCheckBox(WindowManager);
            //chkScrollCoasting.Name = "chkScrollCoasting";
            //chkScrollCoasting.ClientRectangle = new Rectangle(
            //    lblScrollRate.X,
            //    trbScrollRate.Bottom + 20, 0, 0);
            //chkScrollCoasting.Text = "滚动惯性";


            //var lblScrollRate = new XNALabel(WindowManager);
            //lblScrollRate.Name = "lblScrollRate";
            //lblScrollRate.ClientRectangle = new Rectangle(12,
            //    14, 0, 0);
            //lblScrollRate.Text = "滚动速率:";

            //lblScrollRateValue = new XNALabel(WindowManager);
            //lblScrollRateValue.Name = "lblScrollRateValue";
            //lblScrollRateValue.FontIndex = 1;
            //lblScrollRateValue.Text = "3";
            //lblScrollRateValue.ClientRectangle = new Rectangle(
            //    Width - lblScrollRateValue.Width - 12,
            //    lblScrollRate.Y, 0, 0);

            //trbScrollRate = new XNATrackbar(WindowManager);
            //trbScrollRate.Name = "trbClientVolume";
            //trbScrollRate.ClientRectangle = new Rectangle(
            //    lblScrollRate.Right + 32,
            //    lblScrollRate.Y - 2,
            //    lblScrollRateValue.X - lblScrollRate.Right - 47,
            //    22);
            //trbScrollRate.BackgroundTexture = AssetLoader.CreateTexture(new Color(0, 0, 0, 128), 2, 2);
            //trbScrollRate.MinValue = 0;
            //trbScrollRate.MaxValue = MAX_SCROLL_RATE;
            //trbScrollRate.ValueChanged += TrbScrollRate_ValueChanged;

            //chkScrollCoasting = new XNAClientCheckBox(WindowManager);
            //chkScrollCoasting.Name = "chkScrollCoasting";
            //chkScrollCoasting.ClientRectangle = new Rectangle(
            //    lblScrollRate.X,
            //    trbScrollRate.Bottom + 20, 0, 0);
            //chkScrollCoasting.Text = "滚动惯性";

            //chkTargetLines = new XNAClientCheckBox(WindowManager);
            //chkTargetLines.Name = "chkTargetLines";
            //chkTargetLines.ClientRectangle = new Rectangle(
            //    lblScrollRate.X,
            //    chkScrollCoasting.Bottom + 24, 0, 0);
            //chkTargetLines.Text = "目标线";

            //chkTooltips = new XNAClientCheckBox(WindowManager);
            //chkTooltips.Name = "chkTooltips";
            //chkTooltips.Text = "工具提示";

            //var lblPlayerName = new XNALabel(WindowManager);
            //lblPlayerName.Name = "lblPlayerName";
            //lblPlayerName.Text = "玩家名*:";

            //chkShowHiddenObjects = new XNAClientCheckBox(WindowManager);
            //chkShowHiddenObjects.Name = "chkShowHiddenObjects";
            //chkShowHiddenObjects.ClientRectangle = new Rectangle(
            //    lblScrollRate.X,
            //    chkTargetLines.Bottom + 24, 0, 0);
            //chkShowHiddenObjects.Text = "显示隐藏物体";

            //chkTooltips.ClientRectangle = new Rectangle(
            //    lblScrollRate.X,
            //    chkShowHiddenObjects.Bottom + 24, 0, 0);

            //lblPlayerName.ClientRectangle = new Rectangle(
            //    lblScrollRate.X,
            //    chkTooltips.Bottom + 30, 0, 0);

            //AddChild(chkShowHiddenObjects);


            //tbPlayerName = new XNATextBox(WindowManager);
            //tbPlayerName.Name = "tbPlayerName";
            //tbPlayerName.MaximumTextLength = ClientConfiguration.Instance.MaxNameLength;
            //tbPlayerName.ClientRectangle = new Rectangle(trbScrollRate.X,
            //    lblPlayerName.Y - 2, 200, 19);
            //tbPlayerName.Text = ProgramConstants.PLAYERNAME;

            //var lblNotice = new XNALabel(WindowManager);
            //lblNotice.Name = "lblNotice";
            //lblNotice.ClientRectangle = new Rectangle(lblPlayerName.X,
            //    lblPlayerName.Bottom + 30, 0, 0);
            //lblNotice.Text = "* 如果你已经连接至CnCNet, 你需要登出并重新连接" +
            //    Environment.NewLine + "这样你的新游戏会启用这些设置.";

            //hotkeyConfigWindow = new HotkeyConfigurationWindow(WindowManager);
            //DarkeningPanel.AddAndInitializeWithControl(WindowManager, hotkeyConfigWindow);
            //hotkeyConfigWindow.Disable();

            //var btnConfigureHotkeys = new XNAClientButton(WindowManager);
            //btnConfigureHotkeys.Name = "btnConfigureHotkeys";
            //btnConfigureHotkeys.ClientRectangle = new Rectangle(lblPlayerName.X, lblNotice.Bottom + 36, UIDesignConstants.BUTTON_WIDTH_160, UIDesignConstants.BUTTON_HEIGHT);
            //btnConfigureHotkeys.Text = "设置快捷键";
            //btnConfigureHotkeys.LeftClick += BtnConfigureHotkeys_LeftClick;

            //AddChild(lblScrollRate);
            //AddChild(lblScrollRateValue);
            //AddChild(trbScrollRate);
            //AddChild(chkScrollCoasting);
            //AddChild(chkTargetLines);
            //AddChild(chkTooltips);
            //AddChild(lblPlayerName);
            //AddChild(tbPlayerName);
            //AddChild(lblNotice);
            //AddChild(btnConfigureHotkeys);

            AddChild(lblDesc);
            AddChild(lblBloom);
            AddChild(chkDayAndNight);
            AddChild(chkWaterImprovement);
            AddChild(chkCloud);
            AddChild(ddBloom);
            //AddChild(chkMagicBloom);
            AddChild(chkHDR);
            AddChild(chkClarity);
            AddChild(chkColorful);
            AddChild(lblHint);
        }

        public override void Load()
        {
            chkDayAndNight.Checked = IniSettings.ChangeDayAndNightEnable;
            chkWaterImprovement.Checked = IniSettings.WaterImprovementEnable;
            chkCloud.Checked = IniSettings.CloudMapEnable;
            chkMagicBloom.Checked = IniSettings.MagicBloomEnable;
            chkHDR.Checked = IniSettings.HDREnable;
            chkClarity.Checked = IniSettings.ClarityEnable;
            chkColorful.Checked = IniSettings.ColorfulEnable;
            ddBloom.SelectedIndex = IniSettings.BloomLevel;
            base.Load();
        }

        public void WriteReshadeIni()
        {
            Type type = MethodBase.GetCurrentMethod().DeclaringType;
            string @namespace = type.Namespace;
            Assembly @assembly = Assembly.GetExecutingAssembly();
            string resourceName = @namespace + ".ReshadePreset.ini";

            using (StreamReader stream =new StreamReader(@assembly.GetManifestResourceStream(resourceName)))
            {
                var str = stream.ReadToEnd();

                var techniques = new List<string>();
                //if (IniSettings.MagicBloomEnable)
                //{
                //    techniques.Add("MagicBloom");
                //}
                if(IniSettings.BloomLevel >= 4)
                {
                    techniques.Add("MagicBloom");
                }

                if(IniSettings.CloudMapEnable)
                {
                    techniques.Add("CloudMapMag");
                }

                techniques.Add("BlitLaser");
                techniques.Add("IndexedNeoBloom");

                if (IniSettings.ClarityEnable)
                {
                    techniques.Add("Clarity");
                }

                if (IniSettings.ColorfulEnable)
                {
                    techniques.Add("Colourfulness");
                }

                if (IniSettings.HDREnable)
                {
                    techniques.Add("HDREnable");
                }

                if (IniSettings.WaterImprovementEnable)
                {
                    techniques.Add("ShowWaterDepthMap");
                }

                str = str.Replace("<Techniques>", string.Join(",", techniques));

                var waterOption = new ShowWaterDepthIniOptiom(IniSettings.WaterImprovementEnable);
                str = waterOption.Parse(str);

                var daynightOption = new DayAndNightIniOption(IniSettings.ChangeDayAndNightEnable);
                str = daynightOption.Parse(str);

                var bloomOption = new BloomLevelIniOption(IniSettings.BloomLevel);
                str = bloomOption.Parse(str);



                using (StreamWriter sw = new StreamWriter(ProgramConstants.GamePath + reshadeIniFileName, false))
                {
                    sw.Write(str);
                }
            }
           

        }

        public override bool Save()
        {
            IniSettings.ChangeDayAndNightEnable.Value = chkDayAndNight.Checked;
            IniSettings.WaterImprovementEnable.Value = chkWaterImprovement.Checked;
            IniSettings.CloudMapEnable.Value = chkCloud.Checked;
            IniSettings.MagicBloomEnable.Value = chkMagicBloom.Checked;
            IniSettings.HDREnable.Value = chkHDR.Checked;
            IniSettings.ClarityEnable.Value = chkClarity.Checked;
            IniSettings.ColorfulEnable.Value = chkColorful.Checked;
            IniSettings.BloomLevel.Value = ddBloom.SelectedIndex;
            WriteReshadeIni();
            return false;
        }
    }

    public class DayAndNightIniOption
    {
        public DayAndNightIniOption(bool enable)
        {
            enabled = enable;
        }

        private bool enabled = false;

        public string night_coeff => enabled ? "0.709999,0.810000,1.190000,0.750000" : "1.000000,1.000000,1.000000,1.000000";
        public string start_time => enabled ? "0.000000" : "1.000000" ;
        public string time_speed => enabled ? "45000.000000" : "1.000000";

        private string prefix = "NeoBloomIndexedFilter";
        public string Parse(string str)
        {
            str = str.Replace($"<{prefix}:{nameof(night_coeff)}>", night_coeff);
            str = str.Replace($"<{prefix}:{nameof(start_time)}>", start_time);
            str = str.Replace($"<{prefix}:{nameof(time_speed)}>", time_speed);
            return str;
        }


    }

    public class ShowWaterDepthIniOptiom
    {
        public ShowWaterDepthIniOptiom(bool enable)
        {
            enabled = enable;
        }
        private bool enabled = false;

        public string game_obj_cover_judge => enabled ? "0.366999" : "0.000000";

        public string prefix = "show_water_depth";

        public string Parse(string str)
        {
            str = str.Replace($"<{prefix}:{nameof(game_obj_cover_judge)}>", game_obj_cover_judge);
            return str;
        }

    }

    public  class BloomLevelIniOption
    {
        public BloomLevelIniOption(int blevel)
        {
            level = blevel;
        }
        private int level = 3;

        public string prefix = "NeoBloomIndexedFilter";

        decimal intensity = 0.266000M;

        public string Parse(string str)
        {
            //str = str.Replace($"<{prefix}:{nameof(start_time)}>", start_time);
            //str = str.Replace($"<{prefix}:{nameof(time_speed)}>", time_speed);
         
            str =str.Replace($"<{prefix}:normalize_brightness>", level <= 0 ? "1" : "0");
            str = str.Replace($"<{prefix}:intensity>", (intensity * level / 3).ToString().PadRight(8, '0'));
            return str;
        }
    }
}
