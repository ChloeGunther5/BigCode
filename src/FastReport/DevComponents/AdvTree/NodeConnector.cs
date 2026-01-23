namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;

    [DesignTimeVisible(false), ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class NodeConnector : Component
    {
        private int m_LineWidth;
        private Color m_LineColor;
        private eNodeConnectorType m_ConnectorType;
        private EventHandler AppearanceChanged;
        private System.Drawing.Drawing2D.DashStyle _DashStyle;

        public event EventHandler AppearanceChanged
        {
            add
            {
                EventHandler appearanceChanged = this.AppearanceChanged;
                while (true)
                {
                    EventHandler comparand = appearanceChanged;
                    EventHandler handler3 = comparand + value;
                    appearanceChanged = Interlocked.CompareExchange<EventHandler>(ref this.AppearanceChanged, handler3, comparand);
                    if (ReferenceEquals(appearanceChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler appearanceChanged = this.AppearanceChanged;
                while (true)
                {
                    EventHandler comparand = appearanceChanged;
                    EventHandler handler3 = comparand - value;
                    appearanceChanged = Interlocked.CompareExchange<EventHandler>(ref this.AppearanceChanged, handler3, comparand);
                    if (ReferenceEquals(appearanceChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public NodeConnector()
        {
            this.m_LineWidth = 1;
            this.m_LineColor = SystemColors.Highlight;
            this._DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
        }

        public NodeConnector(int lineWidth, eNodeConnectorType type)
        {
            this.m_LineWidth = 1;
            this.m_LineColor = SystemColors.Highlight;
            this._DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            this.LineWidth = lineWidth;
            this.ConnectorType = type;
        }

        private void OnAppearanceChanged()
        {
            if (this.AppearanceChanged != null)
            {
                this.AppearanceChanged(this, new EventArgs());
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLineColor() => 
            this.m_LineColor != SystemColors.Highlight;

        [Browsable(true), DefaultValue(1), Category("Appearance"), Description("Indicates connector line width.")]
        public int LineWidth
        {
            get => 
                this.m_LineWidth;
            set
            {
                this.m_LineWidth = value;
                this.OnAppearanceChanged();
            }
        }

        [Browsable(true), Description("Indicates color of the connector line."), Category("Appearance")]
        public Color LineColor
        {
            get => 
                this.m_LineColor;
            set
            {
                this.m_LineColor = value;
                this.OnAppearanceChanged();
            }
        }

        [Browsable(false), DefaultValue(0), Category("Appearance"), Description("Indicates visual type of the connector.")]
        public eNodeConnectorType ConnectorType
        {
            get => 
                this.m_ConnectorType;
            set
            {
                this.m_ConnectorType = value;
                this.OnAppearanceChanged();
            }
        }

        [DefaultValue(2), Description("Indicates DashStyle for the connector line"), Category("Appearance")]
        public System.Drawing.Drawing2D.DashStyle DashStyle
        {
            get => 
                this._DashStyle;
            set => 
                this._DashStyle = value;
        }
    }
}

