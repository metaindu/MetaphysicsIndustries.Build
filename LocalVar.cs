using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class LocalVar : ISerializable
    {
        public LocalVar()
        {
        }

        public LocalVar(Type __type, string __name)
        {
        }

        //public  void Dispose()
        //{
        //}

        public virtual void Serialize(SerializationContext tw)
        {
            tw.WriteLine(Name);
            tw.WriteLine(tw.GetIdFromObject(Type).ToString());

            InternalSerialize(tw);
        }

        public virtual void Deserialize(DeserializationContext tr)
        {
            StringEnumerator lines = tr.GetLines();
            Name = lines.GetNext();
            Type = (Build.Type)tr.GetObjectFromId(int.Parse(lines.GetNext()));

            InternalDeserialize(tr);
        }

        protected virtual void InternalSerialize(SerializationContext ser)
        {
        }

        protected virtual void InternalDeserialize(DeserializationContext des)
        {
        }

        public virtual Method ParentMethod
        {
            get
            {
                return _parentMethod;
            }
            set
            {
                if (_parentMethod != value)
                {
                    if (_parentMethod != null)
                    {
                        _parentMethod.LocalVars.Remove(this);
                    }
                    _parentMethod = value;
                    if (_parentMethod != null)
                    {
                        _parentMethod.LocalVars.Add(this);
                    }
                }
            }
        }

        public virtual Build.Type Type
        {
            get
            {
                return _type;
            }
            set
            {
                if (_type != value)
                {
                    _type = value;
                }
            }
        }

        public virtual string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (_name != value)
                {
                    _name = value;
                }
            }
        }

        public virtual Project ParentProject
        {
            get
            {
                return ParentMethod.ParentProject;
            }
        }

        private string _name;
        private Method _parentMethod;
        private Build.Type _type;

    }
}
