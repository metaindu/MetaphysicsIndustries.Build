using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IConnectionManager
    {
        bool IsConnectableElement(ZirconiaElementBase candidate);
        void ConnectElement(ZirconiaElementBase candidate);
        PointF GetPosition();

        SizeF Size { get; }
        ZirconiaElementBase ContainingElement { get; }

        PointF GetNewElementLocation();
    }
}
