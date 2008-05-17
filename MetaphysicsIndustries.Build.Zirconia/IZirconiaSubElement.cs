using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IZirconiaSubElement : IConnectionManager
    {
        void RoutePath();
        void ConnectNullElement();

        ZirconiaPath Path
        {
            get;
        }
    }
}
