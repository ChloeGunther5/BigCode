namespace RNNu2GFSSdGPLSRncLu
{
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport;
    using FastReport.Export.OoXML;
    using kEUBsQGmxeV7HQxOXVZ;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;

    internal class L4C5rTFV4MKcrEMcqmB : GZQpuwAmKu9xibXG3C2
    {
        private int B5DIXOKNaoL;
        private StringBuilder RO9IXv06mVk;
        private StringBuilder CcrIXNTIGXX;
        private Excel2007Export msLIXLaJ50E;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public L4C5rTFV4MKcrEMcqmB(Excel2007Export  )
        {
            this.msLIXLaJ50E =  ;
            this.B5DIXOKNaoL = 0;
            this.RO9IXv06mVk = new StringBuilder(0x2000);
            this.CcrIXNTIGXX = new StringBuilder(0x400);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.drawing+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ICxIXS1y1CW()
        {
            this.RO9IXv06mVk = new StringBuilder(0x2000);
            this.CcrIXNTIGXX = new StringBuilder(0x100);
            this.RO9IXv06mVk.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            this.RO9IXv06mVk.Append("<xdr:wsDr xmlns:xdr=\"http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\">");
            this.CcrIXNTIGXX.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?>");
            this.CcrIXNTIGXX.Append("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void NFLIX7lnPXy(string  )
        {
            this.RO9IXv06mVk.Append("</xdr:wsDr>");
            this.CcrIXNTIGXX.Append("</Relationships>");
            if (this.B5DIXOKNaoL != 0)
            {
                MemoryStream stream = new MemoryStream();
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, this.CcrIXNTIGXX.ToString());
                stream.Position = 0L;
                this.msLIXLaJ50E.dr12FfqwiY9().AddStream("xl/drawings/_rels/drawing" +   + ".xml.rels", stream);
                stream = new MemoryStream();
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, this.RO9IXv06mVk.ToString());
                stream.Position = 0L;
                this.msLIXLaJ50E.dr12FfqwiY9().AddStream("xl/drawings/drawing" +   + ".xml", stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int oqDIX4YPMHe() => 
            this.B5DIXOKNaoL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void QywIXiZF9vg(F2sCl6Pmk3QkymV57UT  , int  , int  , int  , int  )
        {
            this.B5DIXOKNaoL++;
            string str = "\"rId" + this.B5DIXOKNaoL.ToString() + "\"";
            this.msLIXLaJ50E.dr12FfqwiY9().AddStream("xl/media/image" + this.B5DIXOKNaoL.ToString() + ".png",  .mYu2jZYknf1());
            this.CcrIXNTIGXX.Append("<Relationship Id=" + str + " Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/image\" Target=\"../media/image" + this.B5DIXOKNaoL.ToString() + ".png\" />");
            this.RO9IXv06mVk.Append("<xdr:twoCellAnchor editAs=\"oneCell\">");
            this.RO9IXv06mVk.Append("<xdr:from>");
            this.RO9IXv06mVk.Append("<xdr:col>").Append( .ToString()).Append("</xdr:col>");
            this.RO9IXv06mVk.Append("<xdr:colOff>0</xdr:colOff>");
            this.RO9IXv06mVk.Append("<xdr:row>").Append( .ToString()).Append("</xdr:row>");
            this.RO9IXv06mVk.Append("<xdr:rowOff>0</xdr:rowOff>");
            this.RO9IXv06mVk.Append("</xdr:from>");
            this.RO9IXv06mVk.Append("<xdr:to>");
            this.RO9IXv06mVk.Append("<xdr:col>").Append((  +  ).ToString()).Append("</xdr:col>");
            this.RO9IXv06mVk.Append("<xdr:colOff>0</xdr:colOff>");
            this.RO9IXv06mVk.Append("<xdr:row>").Append((  +  ).ToString()).Append("</xdr:row>");
            this.RO9IXv06mVk.Append("<xdr:rowOff>0</xdr:rowOff>");
            this.RO9IXv06mVk.Append("</xdr:to>");
            this.RO9IXv06mVk.Append("<xdr:pic>");
            this.RO9IXv06mVk.Append("<xdr:nvPicPr>");
            this.RO9IXv06mVk.Append("<xdr:cNvPr id=\"").Append(this.B5DIXOKNaoL.ToString()).Append("\" name=").Append("\"").Append( .Text).Append("\"").Append(" descr=\"image").Append(this.B5DIXOKNaoL.ToString()).Append(".png\" /> ");
            this.RO9IXv06mVk.Append("<xdr:cNvPicPr>");
            this.RO9IXv06mVk.Append("<a:picLocks noChangeAspect=\"1\" />");
            this.RO9IXv06mVk.Append("</xdr:cNvPicPr>");
            this.RO9IXv06mVk.Append("</xdr:nvPicPr>");
            this.RO9IXv06mVk.Append("<xdr:blipFill>");
            this.RO9IXv06mVk.Append("<a:blip xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" r:embed=").Append(str).Append(" />");
            this.RO9IXv06mVk.Append("<a:stretch><a:fillRect /></a:stretch>");
            this.RO9IXv06mVk.Append("</xdr:blipFill>");
            this.RO9IXv06mVk.Append("<xdr:spPr>");
            this.RO9IXv06mVk.Append("<a:prstGeom prst=\"rect\"><a:avLst /></a:prstGeom>");
            this.syWIXMfu4Gc( .Style);
            this.RO9IXv06mVk.Append("</xdr:spPr>");
            this.RO9IXv06mVk.Append("</xdr:pic>");
            this.RO9IXv06mVk.Append("<xdr:clientData />");
            this.RO9IXv06mVk.Append("</xdr:twoCellAnchor>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void syWIXMfu4Gc(C418fcGle5B61VhHYFl  )
        {
            if ( .Border.Lines == BorderLines.All)
            {
                this.RO9IXv06mVk.AppendFormat("<a:ln w=\"{0}\">",  .Border.LeftLine.Width);
                this.RO9IXv06mVk.Append("<a:solidFill>");
                this.RO9IXv06mVk.AppendFormat("<a:srgbClr val=\"{0:X2}{1:X2}{2:X2}\"/>",  .Border.LeftLine.Color.R,  .Border.LeftLine.Color.G,  .Border.LeftLine.Color.B);
                this.RO9IXv06mVk.Append("</a:solidFill>");
                this.RO9IXv06mVk.Append(base.flA2FpX7K8O( .Border.LeftLine.fXuIcon9ktr()));
                this.RO9IXv06mVk.Append("</a:ln>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing";

        public override string FileName =>
            "xl/drawings/drawing1.xml";
    }
}

