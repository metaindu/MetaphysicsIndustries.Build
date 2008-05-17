using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class RubyPath : Path//, ISerializable
    {
        #region ISerializable Members

        //public void Deserialize(DeserializationContext des)
        //{
        //    StringEnumerator lines = des.GetLines();

        //    From = (RubyElement)des.GetObjectFromId(lines.GetNext());
        //    To = (RubyElement)des.GetObjectFromId(lines.GetNext());
        //}

        //public void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLineId((RubyElement)From);
        //    ser.WriteLineId((RubyElement)To);
        //}

        #endregion
    }
}
