using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public interface ILocalVarContainerIlStatement
    {
        //ushort LocalVarNumber { get; }
        LocalVar LocalVar { get; }
    }
}
