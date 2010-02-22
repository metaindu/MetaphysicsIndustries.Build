
/*****************************************************************************
 *                                                                           *
 *  Namespace.cs                                                             *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class representing a namespace.                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Namespace : ProjectElement//, ISerializable
	{
		public Namespace()
		{
			_namespaces = new NamespaceNamespaceChildrenCollection(this);
			_types = new NamespaceTypeChildrenCollection(this);
		}

		public override void Dispose()
		{
			_namespaces.Dispose();
			_types.Dispose();
            ParentNamespace = null;
            SetParentProject(null);

            base.Dispose();
		}

        public override ProjectElement Clone()
        {
            Namespace dest = (Namespace)base.Clone();

            CloneNamespace(dest, this);

            return dest;
        }

        protected static void CloneNamespace(Namespace dest, Namespace source)
        {
            dest.Name = source.Name;
            foreach (Namespace ns in source.Namespaces)
            {
                dest.Namespaces.Add((Namespace)ns.Clone());
            }

        }

        //public virtual void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(Name);

        //    SerializeNamespaces(ser);
        //    SerializeTypes(ser);
        //}

        //public virtual void Deserialize(DeserializationContext des)
        //{
        //    StringEnumerator	lines = des.GetLines();

        //    Namespaces.Clear();
        //    TypeIndexes.Clear();

        //    Name = lines.GetNext();

        //    DeserializeNamespaces(des, lines);
        //    DeserializeTypes(des, lines);
        //}

        public void GatherTypes(ICollection<Type> types)
        {
            if (types == null) { throw new ArgumentNullException("types"); }

            foreach (Type t in Types)
            {
                types.Add(t);
            }

            foreach (Namespace ns in Namespaces)
            {
                ns.GatherTypes(types);
            }
        }

        public string CalcExpression()
        {
            Namespace n;
            List<string> list = new List<string>();

            n = this;
            while (n != null)
            {
                if (n.ParentNamespace == n)
                {
                    break;
                }
                if (string.IsNullOrEmpty(n.Name)) { break; }
                list.Add(n.Name);
                n = n.ParentNamespace;
            }

            return string.Join(".", list.ToArray());
        }

        public void SetParentProject(Project project)
        {
            if (_parentProject != project)
            {
                _parentProject = project;
            }
        }

        public virtual Namespace ParentNamespace
		{
			get
			{
				return _parentNamespace;
			}
			set
			{
                if (value != null && ParentProject != null)
                {
                    throw new InvalidOperationException("The global namespace can't be added to any other namespace.");
                }

				if (_parentNamespace != value)
				{
					if (_parentNamespace != null)
					{
						_parentNamespace.Namespaces.Remove(this);
					}
                    _parentNamespace = value;
					if (_parentNamespace != null)
					{
						_parentNamespace.Namespaces.Add(this);
					}
				}
			}
		}

		public virtual NamespaceNamespaceChildrenCollection Namespaces
		{
			get
			{
				return _namespaces;
			}
		}

		public virtual NamespaceTypeChildrenCollection Types
		{
			get
			{
				return _types;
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
                if (Name != value)
				{
                    _name = value;
				}
			}
		}

        private Project _parentProject;
        //public virtual Project ParentProject
        //{
        //    get { return _parentProject; }
        //    set { _parentProject = value; }
        //}

        public override Project ParentProject
		{
			get
			{
				if (ParentNamespace != null)
				{
					return ParentNamespace.ParentProject;
				}
				else
				{
                    return _parentProject;
				}
			}
            //set
            //{
            //}
		}

        //protected virtual void SerializeTypes(SerializationContext ser)
        //{
        //    ser.WriteCollection(TypeIndexes);
        //}

        //protected virtual void SerializeNamespaces(SerializationContext ser)
        //{
        //    ser.WriteCollection(Namespaces);
        //}

        //protected virtual void DeserializeNamespaces(DeserializationContext tr, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Namespaces.Add((Namespace)tr.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        //protected virtual void DeserializeTypes(DeserializationContext tr, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        TypeIndexes.Add((Type)(tr.GetObjectFromId(int.Parse(lines.GetNext()))));
        //    }
        //}

        private Namespace                               _parentNamespace;
        //private Project                                 _parentProject;
        private NamespaceTypeChildrenCollection         _types;
        private string                                  _name;
        private NamespaceNamespaceChildrenCollection    _namespaces;
	}
}
