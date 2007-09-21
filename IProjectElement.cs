using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public interface IProjectElement
    {
        Project ParentProject
        {
            get;
        }
    }
}
