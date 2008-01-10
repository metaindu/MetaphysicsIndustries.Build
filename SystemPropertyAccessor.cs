using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    [SerializationCreatorMethodAttribute("CreateSystemPropertyAccessorForDeserialization")]
    public class SystemPropertyAccessor : PropertyAccessor
    {
    }
}
