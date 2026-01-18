namespace AufrBAx0UUA8wSXtw8Q
{
    using FastReport.Map;
    using FastReport.Map.Import;
    using FastReport.Utils;
    using lhDQN4xASVU5LixVK10;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;

    internal class Nx6d5QxqphAq3XqyEjk : O5pGcAxPQNEImD2SRor
    {
        private MapObject omh50DWUr6;
        private Stream muj5Pb6cWO;
        private MapLayer JHN5Hookbb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CQU53AFOND()
        {
            byte[] buffer = new byte[4];
            this.muj5Pb6cWO.Seek(0L, SeekOrigin.Begin);
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            Array.Reverse(buffer);
            bool flag = BitConverter.ToInt32(buffer, 0) == 0x270a;
            this.muj5Pb6cWO.Seek((long) 0x18, SeekOrigin.Begin);
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            Array.Reverse(buffer);
            bool flag2 = (BitConverter.ToInt32(buffer, 0) * 2) == this.muj5Pb6cWO.Length;
            this.muj5Pb6cWO.Seek((long) 0x20, SeekOrigin.Begin);
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            int num = BitConverter.ToInt32(buffer, 0);
            bool flag3 = ((num == 1) || ((num == 3) || (num == 5))) || (num == 8);
            if (flag && (flag2 && flag3))
            {
                if (this.JHN5Hookbb == null)
                {
                    this.JHN5Hookbb = new MapLayer();
                    this.omh50DWUr6.Layers.Add(this.JHN5Hookbb);
                }
                switch (num)
                {
                    case 1:
                        this.JHN5Hookbb.Type = LayerType.Point;
                        break;

                    case 3:
                        this.JHN5Hookbb.Type = LayerType.Line;
                        break;

                    case 5:
                        this.JHN5Hookbb.Type = LayerType.Polygon;
                        break;

                    default:
                        break;
                }
                this.muj5Pb6cWO.Seek((long) 0x24, SeekOrigin.Begin);
                this.JHN5Hookbb.Box.LgFg2Td5VJ7(this.muj5Pb6cWO);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ECQ5qj1hZV()
        {
            int num = this.Vgv5WsoRJr();
            this.TIm5DjjDHW(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFilter() => 
            Res.Get("FileFilters,ShpFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hMl5ar5TNy(MapObject  , Stream  )
        {
            this.omh50DWUr6 =  ;
            this.muj5Pb6cWO =  ;
            this.CQU53AFOND();
            this.LOG5KNB1AC();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ImportMap(MapObject  , MapLayer  , string  )
        {
            this.JHN5Hookbb =  ;
            using (FileStream stream = new FileStream( , FileMode.Open, FileAccess.Read))
            {
                this.hMl5ar5TNy( , stream);
            }
            this.Rn55mSXaqv( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ShapePolygon j0D5hsNU1F()
        {
            ShapePolygon polygon = new ShapePolygon();
            polygon.XI0I091c808(this.muj5Pb6cWO);
            return polygon;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ShapePolyLine jm35waUbC4()
        {
            ShapePolyLine line = new ShapePolyLine();
            line.XI0I091c808(this.muj5Pb6cWO);
            return line;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LOG5KNB1AC()
        {
            this.muj5Pb6cWO.Seek((long) 100, SeekOrigin.Begin);
            while (this.muj5Pb6cWO.Position < this.muj5Pb6cWO.Length)
            {
                this.ECQ5qj1hZV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ShapePoint Pk35eo12uF()
        {
            ShapePoint point = new ShapePoint();
            point.L6oIEcEt0D1(this.muj5Pb6cWO);
            return point;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Rn55mSXaqv(string  )
        {
            string path = Path.ChangeExtension( , ".dbf");
            if (File.Exists(path))
            {
                new DbfFileImport().ImportFile(this.JHN5Hookbb, path);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TIm5DjjDHW(int  )
        {
            byte[] buffer = new byte[4];
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            int num = BitConverter.ToInt32(buffer, 0);
            if ((num == 1) && (this.JHN5Hookbb.Type == LayerType.Point))
            {
                ShapePoint point = this.Pk35eo12uF();
                this.JHN5Hookbb.Shapes.Add(point);
            }
            else if ((num == 3) && (this.JHN5Hookbb.Type == LayerType.Line))
            {
                ShapePolyLine line = this.jm35waUbC4();
                this.JHN5Hookbb.Shapes.Add(line);
            }
            else if ((num == 5) && (this.JHN5Hookbb.Type == LayerType.Polygon))
            {
                ShapePolygon polygon = this.j0D5hsNU1F();
                this.JHN5Hookbb.Shapes.Add(polygon);
            }
            else if ((num == 8) && (this.JHN5Hookbb.Type == LayerType.Point))
            {
                foreach (ShapePoint point2 in this.uGc5F5aMOj())
                {
                    this.JHN5Hookbb.Shapes.Add(point2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<ShapePoint> uGc5F5aMOj()
        {
            List<ShapePoint> list = new List<ShapePoint>();
            byte[] buffer = new byte[4];
            this.muj5Pb6cWO.Seek((long) 0x20, SeekOrigin.Current);
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            int num = BitConverter.ToInt32(buffer, 0);
            for (int i = 0; i < num; i++)
            {
                ShapePoint item = new ShapePoint();
                item.L6oIEcEt0D1(this.muj5Pb6cWO);
                list.Add(item);
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int Vgv5WsoRJr()
        {
            byte[] buffer = new byte[4];
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            Array.Reverse(buffer);
            BitConverter.ToInt32(buffer, 0);
            this.muj5Pb6cWO.Read(buffer, 0, buffer.Length);
            Array.Reverse(buffer);
            return (BitConverter.ToInt32(buffer, 0) * 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private PointD Xqo5b1XWOo()
        {
            PointD td = new PointD();
            td.yNhIBRyKZ7E(this.muj5Pb6cWO);
            return td;
        }
    }
}

