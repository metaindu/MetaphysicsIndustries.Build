using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class SaveFile// : ISerializable
    {
        public SaveFile()
        {
        }

        public SaveFile(RubyControl control)
        {
            _control = control;
        }

        RubyControl _control;
        List<RubyElement> _elements = new List<RubyElement>();
        List<RubyPath> _paths = new List<RubyPath>();
        StartElement _start = null;
        EndElement _end = null;
        MethodInfoElement _methodInfo = null;

        public void Load(RubyControl control)
        {
            control.Reset(_start, _end, _methodInfo);

            control.Elements.AddRange(_elements.ToArray());
            foreach (Path p in _paths)
            {
                control.Paths.Add(p);
            }

            control.RouteAllPaths();
            control.AddVariables(_elements);
        }

        #region ISerializable Members

        //public void Deserialize(DeserializationContext des)
        //{
        //    _elements.Clear();
        //    _paths.Clear();

        //    StringEnumerator lines = des.GetLines();

        //    _elements.AddRange(des.GetCollection<RubyElement>(lines));
        //    _paths.AddRange(des.GetCollection<RubyPath>(lines));
        //    _start = (StartElement)des.GetObjectFromId(lines.GetNext());
        //    _end = (EndElement)des.GetObjectFromId(lines.GetNext());
        //    _methodInfo = (MethodInfoElement)des.GetObjectFromId(lines.GetNext());
        //}

        //public void Serialize(SerializationContext ser)
        //{
        //    List<RubyElement> elements = new List<RubyElement>();
        //    List<RubyPath> paths = new List<RubyPath>();

        //    foreach (Element element in _control.Elements)
        //    {
        //        elements.Add((RubyElement)element);
        //    }
        //    foreach (Path path in _control.Paths)
        //    {
        //        paths.Add((RubyPath)path);
        //    }

        //    ser.WriteCollection(elements);
        //    ser.WriteCollection(paths);
        //    ser.WriteLineId(_control.Start);
        //    ser.WriteLineId(_control.End);
        //    ser.WriteLineId(_control.MethodInfo);
        //}

        #endregion
    }
}
