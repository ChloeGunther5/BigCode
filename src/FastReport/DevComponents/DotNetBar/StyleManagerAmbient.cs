namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(StyleManagerAmbient), "StyleManager.ico"), ToolboxItem(true), ProvideProperty("EnableAmbientSettings", typeof(Control))]
    public class StyleManagerAmbient : Component, IExtenderProvider
    {
        private Dictionary<Control, eAmbientSettings> _Settings;

        public StyleManagerAmbient()
        {
            this._Settings = new Dictionary<Control, eAmbientSettings>();
            StyleManager.RegisterAmbientManager(this);
        }

        public StyleManagerAmbient(IContainer container) : this()
        {
            container.Add(this);
        }

        public bool CanExtend(object extendee) => 
            extendee is Control;

        internal bool Contains(Control c) => 
            this._Settings.ContainsKey(c);

        protected override void Dispose(bool disposing)
        {
            StyleManager.UnregisterAmbientManager(this);
            base.Dispose(disposing);
        }

        [DefaultValue(7), Editor("FastReport.DevComponents.DotNetBar.Design.FlagEnumUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates ambient settings StyleManager is allowed to change on the control.")]
        public eAmbientSettings GetEnableAmbientSettings(Control c)
        {
            eAmbientSettings all = eAmbientSettings.All;
            return (!this._Settings.TryGetValue(c, out all) ? eAmbientSettings.All : all);
        }

        public void SetEnableAmbientSettings(Control c, eAmbientSettings ambientSettings)
        {
            if (!this._Settings.ContainsKey(c))
            {
                if (ambientSettings != eAmbientSettings.All)
                {
                    this._Settings.Add(c, ambientSettings);
                }
            }
            else if (ambientSettings == eAmbientSettings.All)
            {
                this._Settings.Remove(c);
            }
            else
            {
                this._Settings[c] = ambientSettings;
            }
        }
    }
}

