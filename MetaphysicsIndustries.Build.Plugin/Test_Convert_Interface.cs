
/*****************************************************************************
 *                                                                           *
 *  Interface.cs                                                             *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 19 July 2007                                 *
 *                                                                           *
 *  A class containing information about an automatically-created            *
 *    interface.                                                             *
 *                                                                           *
 *****************************************************************************/

using System;

namespace MetaphysicsIndustries.Build
{
	public class Interface : Type, ISerializable
	{
		public Interface()
		{
			methods = new InterfaceMethodChildrenCollection(this);
			properties = new InterfacePropertyChildrenCollection(this);
			events = new InterfaceEventChildrenCollection(this);
			interfaceinheritances = new InterfaceInterfaceInheritanceChildrenCollection(this);
			header = new HeaderFile();
			source = new SourceFile();
		}

		public virtual void Dispose()
		{
			Methods.Clear();
			methods.Dispose();
			methods = null;
			Properties.Clear();
			properties.Dispose();
			properties = null;
			Events.Clear();
			events.Dispose();
			events = null;
			InterfaceInheritances.Clear();
			interfaceinheritances.Dispose();
			interfaceinheritances = null;
			header.Dispose();
			header = null;
			source.Dispose();
			source = null;
		}

		public virtual void GenerateCode()
		{
			System.Text.StringBuilder	text;
			MemberAccessibility[]		accesses;
			string							s;
			List<Interface>				list;
			List<Event>					evs;
			List<Property>				props;
			List<Method>					mes;
			int								i;
			int								j;
			string[]					r;
			Project						proj;
			text = new System.Text.StringBuilder();
			proj = ParentNamespace.ParentProject;
			text.Append(proj.GenerateHeader(Header.Filename, Description));
			text.Append("\n\n\n#pragma once\n\n");
			if (Header.HeaderIncludes.Count > 0)
			{
				foreach (HeaderInclude hi in Header.HeaderIncludes)
				{
					text.Append("#include ");
					if (hi.IsSystemInclude != null)
					{
						text.Append("<");
					}
					else
					{
						text.Append("\"");
					}
					text.Append(hi.IncludedFilename);
					if (hi.IsSystemInclude != null)
					{
						text.Append(">");
					}
					else
					{
						text.Append("\"");
					}
					text.Append("\n");
				}
				text.Append("\n");
			}
			text.Append("\n\n");
			if (ParentNamespace != null)
			{
				text.Append(ParentNamespace.CalcDeclaration());
				text.Append("\n;\n\n\n\n");
			}
			text.Append("public interface class ");
			text.Append(Name);
			list = new List<Interface>(InterfaceInheritances.Count);
			foreach (InterfaceInheritance ii in InterfaceInheritances)
			{
				if (ii.InheritedInterface != null)
				{
					list.Add(ii.InheritedInterface);
				}
			}
			if (list.Count > 0)
			{
				text.Append(" : ");
				if (list.Count > 0)
				{
					j = list.Count - 1;
					for (i = 0; i < j; i++)
					{
						text.Append(list[i].Name);
						text.Append(", ");
					}
					text.Append(list[j].Name);
				}
			}
			text.Append("\n{\n\n");
			accesses = new MemberAccessibility[6];
			accesses[0] = MemberAccessibility.Public;
			accesses[1] = MemberAccessibility.PublicProtected;
			accesses[2] = MemberAccessibility.Internal;
			accesses[3] = MemberAccessibility.Protected;
			accesses[4] = MemberAccessibility.ProtectedPrivate;
			accesses[5] = MemberAccessibility.Private;
			mes = new List<Method>(Methods.Count);
			props = new List<Property>(Properties.Count);
			evs = new List<Event>(Events.Count);
			foreach (MemberAccessibility access in accesses)
			{
				mes.Clear();
				props.Clear();
				evs.Clear();
				foreach (Method method in Methods)
				{
					if (method.Accessibility == access)
					{
						mes.Add(method);
					}
				}
				foreach (Property p in Properties)
				{
					if (p.Accessibility == access)
					{
						props.Add(p);
					}
				}
				foreach (Event e in Events)
				{
					if (e.Accessibility == access)
					{
						evs.Add(e);
					}
				}
				if (mes.Count > 0 || props.Count > 0 || evs.Count > 0)
				{
					switch (access)
					{
						case MemberAccessibility.Public:			s = "public";				break;
						case MemberAccessibility.Protected:		s = "protected";			break;
						case MemberAccessibility.Private:			s = "private";				break;
						case MemberAccessibility.PublicProtected:	s = "public protected";		break;
						case MemberAccessibility.ProtectedPrivate:	s = "protected private";	break;
						case MemberAccessibility.Internal:			s = "internal";				break;
					}
					text.Append(s);
					text.Append(":\n\n");
				}
				if (mes.Count > 0)
				{
					foreach (Method method in mes)
					{
						text.Append("\t");
						text.Append(method.CalcMethodDeclaration());
						text.Append("\n");
					}
					text.Append("\n");
				}
				if (props.Count > 0)
				{
					foreach (Property p in props)
					{
						r = p.CalcPropertyDeclaration();
						foreach (string s in r)
						{
							text.Append("\t");
							text.Append(s);
							text.Append("\n");
						}
					}
					text.Append("\n");
				}
				if (evs.Count > 0)
				{
					foreach (Event e in evs)
					{
						r = e.CalcEventDeclaration();
						foreach (string s in r)
						{
							text.Append("\t");
							text.Append(s);
							text.Append("\n");
						}
					}
					text.Append("\n");
				}
			}
			text.Append("};\n\n\n\n");
			if (ParentNamespace != null)
			{
				text.Append(ParentNamespace.CalcDeclarationEnd());
				text.Append("\n\n\n");
			}
			Header.Text = text.ToString();
		}

		public virtual Namespace ParentNamespace
		{
			get
			{
				return parentnamespace;
			}
			set
			{
				if (parentnamespace != _parentnamespace)
				{
					if (parentnamespace != null)
					{
						parentnamespace.Interfaces.Remove(this);
					}
					parentnamespace = _parentnamespace;
					if (parentnamespace != null)
					{
						parentnamespace.Interfaces.Add(this);
					}
				}
			}
		}

		public virtual bool IsPartial
		{
			get
			{
				return ispartial;
			}
			set
			{
				if (IsPartial != b)
				{
					ispartial = b;
				}
			}
		}

		public virtual InterfaceMethodChildrenCollection Methods
		{
			get
			{
				return methods;
			}
		}

		public virtual Project ParentProject
		{
			get
			{
				return ParentNamespace.ParentProject;
			}
		}

		public virtual InterfaceInterfaceInheritanceChildrenCollection InterfaceInheritances
		{
			get
			{
				return interfaceinheritances;
			}
		}

		public virtual TypeVisibility Visibility
		{
			get
			{
				return visibility;
			}
			set
			{
				if (Visibility != tv)
				{
					visibility = tv;
				}
			}
		}

		public virtual InterfaceEventChildrenCollection Events
		{
			get
			{
				return events;
			}
		}

        public override string NameForDeclaration
		{
			get
			{
				return Name + "";
			}
		}

		public virtual SourceFile Source
		{
			get
			{
				return source;
			}
		}

		public virtual InterfacePropertyChildrenCollection Properties
		{
			get
			{
				return properties;
			}
		}

        public override string NameForRvalue { get { return Name } }
		public virtual string Name
		{
			get
			{
				return name;
			}
			set
			{
				if (Name != s)
				{
					name = s;
					Header.Filename = s + "." + Header.Extension;
					Source.Filename = s + "." + Source.Extension;
				}
			}
		}

		public virtual string Description
		{
			get
			{
				return description;
			}
			set
			{
				if (Description != s)
				{
					description = s;
				}
			}
		}

		public virtual string NamespaceName
		{
			get
			{
				if (ParentNamespace != null)
				{
					return ParentNamespace.CalcExpression();
				}
				else
				{
					return string.Empty;
				}
			}
		}

		public virtual HeaderFile Header
		{
			get
			{
				return header;
			}
		}

		protected override void InternalDeserialize(DeserializationContext tr, StringEnumerator lines)
		{
			int						i;
			int						j;
			Method					m;
			Property				p;
			Event					e;
			InterfaceInheritance	ii;
			Methods.Clear();
			Properties.Clear();
			Events.Clear();
			InterfaceInheritances.Clear();
			
			Description = lines.GetNext();
			header = (HeaderFile)tr.GetObjectFromId(int.Parse(lines.GetNext()));
			source = (SourceFile)tr.GetObjectFromId(int.Parse(lines.GetNext()));
			j = int.Parse(lines.GetNext());
			for (i = 0; i < j; i++)
			{
				m = new Method();
				m = (Method)tr.GetObjectFromId(int.Parse(lines.GetNext()));
				Methods.Add(m);
			}
			j = int.Parse(lines.GetNext());
			for (i = 0; i < j; i++)
			{
				p = new Property();
				p = (Property)tr.GetObjectFromId(int.Parse(lines.GetNext()));
				Properties.Add(p);
			}
			j = int.Parse(lines.GetNext());
			for (i = 0; i < j; i++)
			{
				e = new Event();
				e = (Event)tr.GetObjectFromId(int.Parse(lines.GetNext()));
				Events.Add(e);
			}
			j = int.Parse(lines.GetNext());
			for (i = 0; i < j; i++)
			{
				ii = new InterfaceInheritance();
				ii = (InterfaceInheritance)tr.GetObjectFromId(int.Parse(lines.GetNext()));
				InterfaceInheritances.Add(ii);
			}
		}

		protected override void DeserializeNameForDeclaration(DeserializationContext des, StringEnumerator lines)
		{
			Name = lines.GetNext();
		}

		protected override void InternalSerialize(SerializationContext tw)
		{
			
			tw.WriteLine(Description);
			tw.WriteLine(tw.GetIdFromObject(Header).ToString());
			tw.WriteLine(tw.GetIdFromObject(Source).ToString());
			tw.WriteLine(Methods.Count.ToString());
			foreach (Method m in Methods)
			{
				tw.WriteLine(tw.GetIdFromObject(m).ToString());
			}
			tw.WriteLine(Properties.Count.ToString());
			foreach (Property p in Properties)
			{
				tw.WriteLine(tw.GetIdFromObject(p).ToString());
			}
			tw.WriteLine(Events.Count.ToString());
			foreach (Event e in Events)
			{
				tw.WriteLine(tw.GetIdFromObject(e).ToString());
			}
			tw.WriteLine(InterfaceInheritances.Count.ToString());
			foreach (InterfaceInheritance ii in InterfaceInheritances)
			{
				tw.WriteLine(tw.GetIdFromObject(ii).ToString());
			}
		}

		protected  string                                          description;
		protected  InterfaceEventChildrenCollection                events;
		protected  HeaderFile                                      header;
		protected  InterfaceInterfaceInheritanceChildrenCollection interfaceinheritances;
		protected  bool                                            ispartial;
		protected  InterfaceMethodChildrenCollection               methods;
		protected  string                                          name;
		protected  Namespace                                       parentnamespace;
		protected  InterfacePropertyChildrenCollection             properties;
		protected  SourceFile                                      source;
		protected  TypeVisibility                                  visibility;
	}
}


