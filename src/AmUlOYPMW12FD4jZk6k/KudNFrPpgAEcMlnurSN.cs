namespace AmUlOYPMW12FD4jZk6k
{
    using FastReport.Controls;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;

    internal static class KudNFrPpgAEcMlnurSN
    {
        private static Control FZW2T9eVqXA;
        private static Series I7q2TGgWYfy;
        private static EventHandler tB62T3jWFEw;
        private static int ah22TWsTxqK;
        private static float iOQ2TeoTTna;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static KudNFrPpgAEcMlnurSN()
        {
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    iOQ2TeoTTna = graphics.DpiX / 96f;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void a2W2TEjEIkJ(object  , EventArgs  )
        {
            ColorComboBox box =   as ColorComboBox;
            string name = box.Tag.ToString();
            if (box.Color == Color.Transparent)
            {
                I7q2TGgWYfy.DeleteCustomProperty(name);
            }
            else
            {
                I7q2TGgWYfy[name] = new ColorConverter().ConvertToString(null, CultureInfo.InvariantCulture, box.Color);
            }
            if (tB62T3jWFEw != null)
            {
                tB62T3jWFEw( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void CZe2TL47cc2(string  , bool  , string  )
        {
            ComboBox box = new ComboBox {
                Parent = FZW2T9eVqXA,
                Location = new Point(0x80, ah22TWsTxqK),
                Size = new Size(0xac, 20)
            };
            box.Items.AddRange( .Split(new char[] { ';' }));
            box.Items.Insert(0, Res.Get("Forms,ChartEditor,SeriesEditorControl,Appearance,Default"));
            box.DropDownStyle =   ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
            box.Tag =  ;
            string str = I7q2TGgWYfy[ ];
            if (string.IsNullOrEmpty(str))
            {
                box.SelectedIndex = 0;
            }
            else if ( )
            {
                box.SelectedIndex = box.Items.IndexOf(str);
            }
            else
            {
                box.Text = str;
            }
            if ( )
            {
                box.SelectedIndexChanged += new EventHandler(KudNFrPpgAEcMlnurSN.WNZ2TR8BtPq);
            }
            else
            {
                box.TextChanged += new EventHandler(KudNFrPpgAEcMlnurSN.WNZ2TR8BtPq);
            }
            ah22TWsTxqK += 0x1c;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void eAm2TiLhg1d(Grid  , Grid  )
        {
             .LineColor =  .LineColor;
             .LineDashStyle =  .LineDashStyle;
             .LineWidth =  .LineWidth;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void EdN2TSSC8Bw(TickMark  , TickMark  )
        {
             .LineColor =  .LineColor;
             .LineDashStyle =  .LineDashStyle;
             .LineWidth =  .LineWidth;
             .Size =  .Size;
             .TickMarkStyle =  .TickMarkStyle;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void FJJ2TCLVEas(object  , EventArgs  )
        {
            CheckBox box =   as CheckBox;
            string str = box.Tag.ToString();
            I7q2TGgWYfy[str] = box.Checked ? "true" : "false";
            if (tB62T3jWFEw != null)
            {
                tB62T3jWFEw( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void irp2T1crKZd(Legend  , Legend  )
        {
             .BackColor =  .BackColor;
             .BackSecondaryColor =  .BackSecondaryColor;
             .BackGradientStyle =  .BackGradientStyle;
             .BackHatchStyle =  .BackHatchStyle;
             .BorderColor =  .BorderColor;
             .BorderDashStyle =  .BorderDashStyle;
             .BorderWidth =  .BorderWidth;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void jUc2TURQk0h(Control  , Series  , EventHandler  )
        {
            FZW2T9eVqXA =  ;
            I7q2TGgWYfy =  ;
            tB62T3jWFEw =  ;
            ah22TWsTxqK = 0x10;
            while ( .Controls.Count > 0)
            {
                 .Controls[0].Dispose();
            }
            MyRes res = new MyRes("Forms,ChartEditor,SeriesEditorControl,Appearance");
            switch ( .ChartType)
            {
                case SeriesChartType.Spline:
                case SeriesChartType.SplineArea:
                case SeriesChartType.SplineRange:
                    uut2TNTfCYu(res.Get("LineTension"));
                    CZe2TL47cc2("LineTension", false, "0.2;0.4;0.8;1.2");
                    if ( .ChartType == SeriesChartType.SplineArea)
                    {
                        o3P2TTtuq02("ShowMarkerLines", res.Get("ShowMarkerLines"));
                    }
                    break;

                case SeriesChartType.Bar:
                case SeriesChartType.StackedBar:
                case SeriesChartType.StackedBar100:
                case SeriesChartType.Column:
                case SeriesChartType.StackedColumn:
                case SeriesChartType.StackedColumn100:
                case SeriesChartType.RangeBar:
                case SeriesChartType.RangeColumn:
                    uut2TNTfCYu(res.Get("DrawingStyle"));
                    CZe2TL47cc2("DrawingStyle", true, "Emboss;Cylinder;Wedge;LightToDark");
                    uut2TNTfCYu(res.Get("PointWidth"));
                    CZe2TL47cc2("PointWidth", false, "0.4;0.6;0.8;1.0");
                    if (( .ChartType == SeriesChartType.Bar) || (( .ChartType == SeriesChartType.StackedBar) || (( .ChartType == SeriesChartType.StackedBar100) || ( .ChartType == SeriesChartType.RangeBar))))
                    {
                        uut2TNTfCYu(res.Get("LabelsStyle"));
                        CZe2TL47cc2("BarLabelStyle", true, "Left;Right;Center;Outside");
                    }
                    if ( .ChartType == SeriesChartType.RangeColumn)
                    {
                        o3P2TTtuq02("DrawSideBySide", res.Get("DrawSideBySide"));
                    }
                    break;

                case SeriesChartType.Area:
                case SeriesChartType.StackedArea:
                case SeriesChartType.StackedArea100:
                    o3P2TTtuq02("ShowMarkerLines", res.Get("ShowMarkerLines"));
                    break;

                case SeriesChartType.Pie:
                case SeriesChartType.Doughnut:
                    if ( .ChartType == SeriesChartType.Doughnut)
                    {
                        uut2TNTfCYu(res.Get("DoughnutRadius"));
                        XQ92TswwRnK("DoughnutRadius", 0, 0x63);
                    }
                    uut2TNTfCYu(res.Get("LabelsStyle"));
                    CZe2TL47cc2("PieLabelStyle", true, "Inside;Outside;Disabled");
                    uut2TNTfCYu(Res.Get("Forms,ChartEditor,Common,LineColor"));
                    km52TtnJeTG("PieLineColor");
                    uut2TNTfCYu(res.Get("DrawingStyle"));
                    CZe2TL47cc2("PieDrawingStyle", true, "SoftEdge;Concave");
                    break;

                case SeriesChartType.Stock:
                case SeriesChartType.Candlestick:
                    uut2TNTfCYu(res.Get("Markers"));
                    CZe2TL47cc2("ShowOpenClose", true, "Open;Close;Both");
                    break;

                case SeriesChartType.Radar:
                case SeriesChartType.Polar:
                    uut2TNTfCYu(res.Get("DrawingStyle"));
                    if ( .ChartType == SeriesChartType.Polar)
                    {
                        CZe2TL47cc2("PolarDrawingStyle", true, "Marker;Line");
                    }
                    else
                    {
                        CZe2TL47cc2("RadarDrawingStyle", true, "Area;Marker;Line");
                    }
                    uut2TNTfCYu(res.Get("AreaDrawingStyle"));
                    CZe2TL47cc2("AreaDrawingStyle", true, "Circle;Polygon");
                    uut2TNTfCYu(res.Get("LabelsStyle"));
                    CZe2TL47cc2("CircularLabelsStyle", true, "Horizontal;Circular;Radial");
                    break;

                case SeriesChartType.Renko:
                case SeriesChartType.ThreeLineBreak:
                case SeriesChartType.Kagi:
                case SeriesChartType.PointAndFigure:
                    uut2TNTfCYu(res.Get("PriceUpColor"));
                    km52TtnJeTG("PriceUpColor");
                    if (( .ChartType == SeriesChartType.Kagi) || ( .ChartType == SeriesChartType.PointAndFigure))
                    {
                        uut2TNTfCYu(res.Get("ReversalAmount"));
                        CZe2TL47cc2("ReversalAmount", false, "0.6;0.8;1;1.2;1%;2%;4%");
                    }
                    if (( .ChartType == SeriesChartType.Renko) || ( .ChartType == SeriesChartType.PointAndFigure))
                    {
                        uut2TNTfCYu(res.Get("BoxSize"));
                        CZe2TL47cc2("BoxSize", false, "0.2;0.5;0.8;1;1.5;2");
                    }
                    if ( .ChartType == SeriesChartType.ThreeLineBreak)
                    {
                        uut2TNTfCYu(res.Get("NumberOfLinesInBreak"));
                        CZe2TL47cc2("NumberOfLinesInBreak", false, "1;2;3;4");
                    }
                    break;

                case SeriesChartType.Funnel:
                    uut2TNTfCYu(res.Get("FunnelStyle"));
                    CZe2TL47cc2("FunnelStyle", true, "YIsHeight;YIsWidth");
                    uut2TNTfCYu(res.Get("LabelsStyle"));
                    CZe2TL47cc2("FunnelLabelStyle", true, "OutsideInColumn;Outside;Inside;Disabled");
                    uut2TNTfCYu(res.Get("LabelsPlacement"));
                    CZe2TL47cc2("FunnelOutsideLabelPlacement", true, "Left;Right");
                    uut2TNTfCYu(res.Get("PointsGap"));
                    XQ92TswwRnK("FunnelPointGap", 0, 0x3e8);
                    uut2TNTfCYu(res.Get("MinPointHeight"));
                    XQ92TswwRnK("FunnelMinPointHeight", 0, 0x3e8);
                    uut2TNTfCYu(res.Get("ThreeDDrawingStyle"));
                    CZe2TL47cc2("Funnel3DDrawingStyle", true, "CircularBase;SquareBase");
                    uut2TNTfCYu(res.Get("ThreeDRotation"));
                    XQ92TswwRnK("Funnel3DRotationAngle", -10, 10);
                    break;

                case SeriesChartType.Pyramid:
                    uut2TNTfCYu(res.Get("LabelsStyle"));
                    CZe2TL47cc2("PyramidLabelStyle", true, "OutsideInColumn;Outside;Inside;Disabled");
                    uut2TNTfCYu(res.Get("LabelsPlacement"));
                    CZe2TL47cc2("PyramidOutsideLabelPlacement", true, "Left;Right");
                    uut2TNTfCYu(res.Get("PointsGap"));
                    XQ92TswwRnK("PyramidPointGap", 0, 0x3e8);
                    uut2TNTfCYu(res.Get("MinPointHeight"));
                    XQ92TswwRnK("PyramidMinPointHeight", 0, 0x3e8);
                    uut2TNTfCYu(res.Get("ValueType"));
                    CZe2TL47cc2("PyramidValueType", true, "Linear;Surface");
                    uut2TNTfCYu(res.Get("ThreeDDrawingStyle"));
                    CZe2TL47cc2("Pyramid3DDrawingStyle", true, "CircularBase;SquareBase");
                    uut2TNTfCYu(res.Get("ThreeDRotation"));
                    XQ92TswwRnK("Pyramid3DRotationAngle", -10, 10);
                    break;

                default:
                    uut2TNTfCYu(res.Get("NoSettings"));
                    break;
            }
             .Scale(new SizeF(iOQ2TeoTTna, iOQ2TeoTTna));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void km52TtnJeTG(string  )
        {
            ColorComboBox box = new ColorComboBox {
                Parent = FZW2T9eVqXA,
                Location = new Point(0x80, ah22TWsTxqK),
                Size = new Size(0xac, 20),
                Tag =  ,
                ShowColorName = true
            };
            string str = I7q2TGgWYfy[ ];
            if (!string.IsNullOrEmpty(str))
            {
                box.Color = (Color) Converter.FromString(typeof(Color), str);
            }
            box.ColorSelected += new EventHandler(KudNFrPpgAEcMlnurSN.a2W2TEjEIkJ);
            ah22TWsTxqK += 0x1c;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void n1G2TjL5hrN(object  , EventArgs  )
        {
            NumericUpDown down =   as NumericUpDown;
            string str = down.Tag.ToString();
            I7q2TGgWYfy[str] = down.Value.ToString();
            if (tB62T3jWFEw != null)
            {
                tB62T3jWFEw( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void o3P2TTtuq02(string  , string  )
        {
            CheckBox box = new CheckBox {
                Parent = FZW2T9eVqXA,
                Location = new Point(0x10, ah22TWsTxqK),
                Tag =  ,
                Text =  ,
                AutoSize = true,
                Checked = string.Compare(I7q2TGgWYfy[ ], "true", true) == 0
            };
            box.CheckedChanged += new EventHandler(KudNFrPpgAEcMlnurSN.FJJ2TCLVEas);
            ah22TWsTxqK += 0x1c;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string[] pQD2TvOKss8(SeriesChartType  )
        {
            MyRes res = new MyRes("Forms,ChartEditor,SeriesEditorControl,Data,SeriesValues");
            SeriesChartType type =  ;
            if (type == SeriesChartType.Bubble)
            {
                return new string[] { res.Get("YValue"), res.Get("Size") };
            }
            switch (type)
            {
                case SeriesChartType.Stock:
                case SeriesChartType.Candlestick:
                    return new string[] { res.Get("High"), res.Get("Low"), res.Get("Open"), res.Get("Close") };

                case SeriesChartType.Range:
                case SeriesChartType.SplineRange:
                case SeriesChartType.RangeBar:
                case SeriesChartType.RangeColumn:
                    return new string[] { res.Get("RangeBegin"), res.Get("RangeEnd") };
            }
            if (type != SeriesChartType.PointAndFigure)
            {
                return new string[] { res.Get("YValue") };
            }
            return new string[] { res.Get("YValue1"), res.Get("YValue2") };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void q8Y2TOj7jPw(Chart  , Chart  )
        {
             .BackColor =  .BackColor;
             .BackSecondaryColor =  .BackSecondaryColor;
             .BackGradientStyle =  .BackGradientStyle;
             .BackHatchStyle =  .BackHatchStyle;
             .BorderSkin.SkinStyle =  .BorderSkin.SkinStyle;
             .BorderlineColor =  .BorderlineColor;
             .BorderlineDashStyle =  .BorderlineDashStyle;
             .BorderlineWidth =  .BorderlineWidth;
             .Palette =  .Palette;
            if ( .ChartAreas.Count > 0)
            {
                ChartArea area =  .ChartAreas[0];
                for (int i = 0; i <  .ChartAreas.Count; i++)
                {
                    ChartArea area2 = area;
                    if (i <  .ChartAreas.Count)
                    {
                        area2 =  .ChartAreas[i];
                    }
                    r3L2T4NMkqW( .ChartAreas[i], area2);
                }
            }
            if (( .Legends.Count > 0) && ( .Legends.Count > 0))
            {
                irp2T1crKZd( .Legends[0],  .Legends[0]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void r3L2T4NMkqW(ChartArea  , ChartArea  )
        {
            TiJ2T7rlA29( .AxisX,  .AxisX);
            TiJ2T7rlA29( .AxisX2,  .AxisX2);
            TiJ2T7rlA29( .AxisY,  .AxisY);
            TiJ2T7rlA29( .AxisY2,  .AxisY2);
             .BackColor =  .BackColor;
             .BackSecondaryColor =  .BackSecondaryColor;
             .BackGradientStyle =  .BackGradientStyle;
             .BackHatchStyle =  .BackHatchStyle;
             .BorderColor =  .BorderColor;
             .BorderDashStyle =  .BorderDashStyle;
             .BorderWidth =  .BorderWidth;
             .ShadowColor =  .ShadowColor;
             .ShadowOffset =  .ShadowOffset;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void TiJ2T7rlA29(Axis  , Axis  )
        {
             .LineColor =  .LineColor;
             .LineDashStyle =  .LineDashStyle;
             .LineWidth =  .LineWidth;
             .LabelStyle.Font =  .LabelStyle.Font.Clone() as Font;
             .LabelStyle.ForeColor =  .LabelStyle.ForeColor;
            eAm2TiLhg1d( .MajorGrid,  .MajorGrid);
            eAm2TiLhg1d( .MinorGrid,  .MinorGrid);
            EdN2TSSC8Bw( .MajorTickMark,  .MajorTickMark);
            EdN2TSSC8Bw( .MinorTickMark,  .MinorTickMark);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void uut2TNTfCYu(string  )
        {
            Label label = new Label {
                Parent = FZW2T9eVqXA,
                Text =  ,
                Location = new Point(0x10, ah22TWsTxqK + 4),
                AutoSize = true
            };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void WNZ2TR8BtPq(object  , EventArgs  )
        {
            ComboBox box =   as ComboBox;
            string name = box.Tag.ToString();
            if (box.DropDownStyle == ComboBoxStyle.DropDownList)
            {
                if (box.SelectedIndex == 0)
                {
                    I7q2TGgWYfy.DeleteCustomProperty(name);
                }
                else
                {
                    I7q2TGgWYfy[name] = box.SelectedItem.ToString();
                }
            }
            else if (box.Text == box.Items[0].ToString())
            {
                I7q2TGgWYfy.DeleteCustomProperty(name);
            }
            else
            {
                I7q2TGgWYfy[name] = box.Text;
            }
            if (tB62T3jWFEw != null)
            {
                tB62T3jWFEw( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void XQ92TswwRnK(string  , int  , int  )
        {
            NumericUpDown down = new NumericUpDown {
                Parent = FZW2T9eVqXA,
                Location = new Point(0x80, ah22TWsTxqK),
                Size = new Size(60, 20),
                Tag =  ,
                Minimum =  ,
                Maximum =  
            };
            string str = I7q2TGgWYfy[ ];
            down.Value = string.IsNullOrEmpty(str) ?   : Math.Max(Math.Min(int.Parse(str),  ),  );
            down.ValueChanged += new EventHandler(KudNFrPpgAEcMlnurSN.n1G2TjL5hrN);
            ah22TWsTxqK += 0x1c;
        }
    }
}

