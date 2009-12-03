using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public abstract class Variable : ProjectElement//, ISerializable
    {
        public Variable()
        {
        }

        public Variable(Type type, string name)
        {
            _type = type;
            _name = name;
        }

        public override ProjectElement Clone()
        {
            Variable dest = (Variable)base.Clone();

            CloneVariable(dest, this);

            return dest;
        }
        protected static void CloneVariable(Variable dest, Variable source)
        {
            dest.Name = source.Name;
            dest.Type = source.Type;
        }

        //public virtual void Serialize(SerializationContext tw)
        //{
        //    tw.WriteLine(Name);
        //    tw.WriteLine(tw.GetIdFromObject(Type).ToString());

        //    InternalSerialize(tw);
        //}

        //public virtual void Deserialize(DeserializationContext tr)
        //{
        //    StringEnumerator lines = tr.GetLines();
        //    Name = lines.GetNext();
        //    Type = (Build.Type)tr.GetObjectFromId(int.Parse(lines.GetNext()));

        //    InternalDeserialize(tr);
        //}

        public virtual Method ParentMethod
        {
            get
            {
                return _parentMethod;
            }
            set
            {
                _parentMethod = value;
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

        public override Project ParentProject
        {
            get
            {
                return ParentMethod != null ? ParentMethod.ParentProject : null;
            }
        }


        //protected virtual void InternalSerialize(SerializationContext ser)
        //{
        //}

        //protected virtual void InternalDeserialize(DeserializationContext des)
        //{
        //}

        private string _name;
        private Build.Type _type;
        private Method _parentMethod;


    }
}
