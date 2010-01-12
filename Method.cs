
/*****************************************************************************
 *                                                                           *
 *  Method.cs                                                                *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created method.    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Method : ProjectElement, IStatementContainer, IComparable<Method>//, ISerializable
	{
		public Method()
		{
            _returnType = SystemTypes.Void;

            _parameters = InitParametersCollection();
            _localVars = InitLocalVarsCollection();
            _statements = InitStatementsCollection();
		}

        protected virtual IStatementContainerStatementOrderedChildrenCollection InitStatementsCollection()
        {
            return new IStatementContainerStatementOrderedChildrenCollection(this);
        }

        protected virtual MethodLocalVarChildrenCollection InitLocalVarsCollection()
        {
            return new MethodLocalVarChildrenCollection(this);
        }

        protected virtual MethodParameterOrderedChildrenCollection InitParametersCollection()
        {
            return new MethodParameterOrderedChildrenCollection(this);
        }

        

        public override void Dispose()
        {
            //do not dispose the contents of the collections
            //zirconia needs to be able to manage that

            _parameters.Dispose();
            _localVars.Dispose();
            _statements.Dispose();
            ParentType = null;
            //ReturnType = null; ?

            base.Dispose();
        }

        public override ProjectElement BeginClone()
        {
            return new Method();
        }
        public override ProjectElement Clone()
        {
            Method dest = (Method)base.Clone();

            CloneMethod(dest, this);

            return dest;
        }

        protected static void CloneMethod(Method dest, Method source)
        {
            dest.Accessibility = source.Accessibility;
            dest.IsAbstract = source.IsAbstract;
            dest.IsOverridden = source.IsOverridden;
            dest.IsSealed = source.IsSealed;
            dest.IsStatic = source.IsStatic;
            dest.IsVirtual = source.IsVirtual;
            foreach (LocalVar localVar in source.LocalVars)
            {
                dest.LocalVars.Add((LocalVar)localVar.Clone());
            }
            dest.Name = source.Name;
            foreach (Parameter parameter in source.Parameters)
            {
                dest.Parameters.Add((Parameter)parameter.Clone());
            }
            //parent project
            //parent type
            dest.ReturnType = source.ReturnType;
            foreach (Statement statement in source.Statements)
            {
                dest.Statements.Add((Statement)statement.Clone());
            }
        }

        //public virtual void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(Name);
        //    ser.WriteLine(Accessibility.ToString());
        //    ser.WriteLineId(ReturnType);

        //    ser.WriteLine(IsVirtual.ToString());
        //    ser.WriteLine(IsAbstract.ToString());
        //    ser.WriteLine(IsSealed.ToString());
        //    ser.WriteLine(IsOverridden.ToString());
        //    ser.WriteLine(IsStatic.ToString());

        //    SerializeParameters(ser);
        //    SerializeLocalVars(ser);
        //    SerializeStatements(ser);

        //    InternalSerialize(ser);
        //}

        //protected virtual void InternalSerialize(SerializationContext ser)
        //{
        //}

        //protected virtual void SerializeLocalVars(SerializationContext ser)
        //{
        //    ser.WriteCollection(LocalVars);
        //}

        //protected virtual void SerializeStatements(SerializationContext ser)
        //{
        //    ser.WriteCollection(Statements);
        //}

        //protected virtual void SerializeParameters(SerializationContext ser)
        //{
        //    ser.WriteCollection(Parameters);
        //}

        ////public virtual void UpdateParameterNames()
        ////{
        ////    Debug.Fail(new System.Diagnostics.StackFrame(true).ToString() /*__WCODESIG__*/);
        ////}
        
        //public virtual void Deserialize(DeserializationContext des)
        //{
        //    StringEnumerator	lines = des.GetLines();

        //    Parameters.Clear();
        //    Statements.Clear();
			
        //    Name = lines.GetNext();
        //    Accessibility = (MemberAccessibility)Enum.Parse(typeof(MemberAccessibility), lines.GetNext());
        //    ReturnType = (Type)des.GetObjectFromId(lines.GetNext());

        //    IsVirtual = bool.Parse(lines.GetNext());
        //    IsAbstract = bool.Parse(lines.GetNext());
        //    IsSealed = bool.Parse(lines.GetNext());
        //    IsOverridden = bool.Parse(lines.GetNext());
        //    IsStatic = bool.Parse(lines.GetNext());

        //    DeserializeParameters(des, lines);
        //    DeserializeLocalVars(des, lines);
        //    DeserializeStatements(des, lines);

        //    InternalDeserialize(des, lines);
        //}

        //protected virtual void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
        //}

        //protected virtual void DeserializeLocalVars(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        LocalVars.Add((LocalVar)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        //protected virtual void DeserializeParameters(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Parameters.Add((Parameter)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        //protected virtual void DeserializeStatements(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Statements.Add((Statement)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        public virtual bool IsStatic
		{
			get
			{
				return _isStatic;
			}
			set
			{
                if (IsStatic != value)
				{
                    _isStatic = value;
                    if (value)
					{
						IsVirtual = false;
						IsAbstract = false;
						IsSealed = false;
						IsOverridden = false;
					}
				}
			}
		}

		public virtual bool IsSealed
		{
			get
			{
				return _isSealed;
			}
			set
			{
                if (IsSealed != value)
				{
					_isSealed = value;
                    if (value)
					{
						IsVirtual = true;
						IsStatic = false;
					}
				}
			}
		}

		public virtual bool IsVirtual
		{
			get
			{
				return _isVirtual;
			}
			set
			{
                if (IsVirtual != value)
				{
                    _isVirtual = value;
                    if (value)
					{
						IsStatic = false;
					}
					else
					{
						IsAbstract = false;
						IsOverridden = false;
						IsSealed = false;
					}
				}
			}
		}

        public override Project ParentProject
		{
			get
			{
                if (ParentType == null)
                {
                    return null;
                }

				return ParentType.ParentProject;
			}
		}

		public virtual MemberAccessibility Accessibility
		{
			get
			{
				return _accessibility;
			}
			set
			{
                if (Accessibility != value)
				{
                    _accessibility = value;
				}
			}
		}

		public virtual MethodParameterOrderedChildrenCollection Parameters
		{
			get
			{
				return _parameters;
			}
            protected set
            {
                _parameters = value;
            }
		}

		public virtual IStatementContainerStatementOrderedChildrenCollection Statements
		{
			get
			{
				return _statements;
			}
            protected set
            {
                _statements = value;
            }
		}

		public virtual Type ParentType
		{
			get
			{
				return _parentType;
			}
			set
			{
                if (ParentType != value)
				{
                    if (ParentType != null)
                    {
                        ParentType.Methods.Remove(this);
                    }

                    SetParentType(value);

                    if (ParentType != null)
                    {
                        ParentType.Methods.Add(this);
                    }
				}
			}
		}

        protected void SetParentType(Type value)
        {
            _parentType = value;
        }

        //public virtual string DisplayName
        //{
        //    get
        //    {
        //        System.Text.StringBuilder	sb;
        //        int								i;
        //        int								j;
        //        string							s;
        //        sb = new System.Text.StringBuilder();
        //        sb.Append(Name);
        //        sb.Append("(");
        //        j = Parameters.Count;
        //        if (j > 0)
        //        {
        //            j--;
        //            for (i = 0; i < j; i++)
        //            {
        //                sb.Append(Parameters[i].Type.Name);
        //                s = Parameters[i].Name;
        //                if (!string.IsNullOrEmpty(s))
        //                {
        //                    sb.Append(" ");
        //                    sb.Append(s);
        //                }
        //                sb.Append(", ");
        //            }
        //            sb.Append(Parameters[j].Type.Name);
        //            s = Parameters[j].Name;
        //            if (!string.IsNullOrEmpty(s))
        //            {
        //                sb.Append(" ");
        //                sb.Append(s);
        //            }
        //        }
        //        else
        //        {
        //            //sb.Append("void");
        //        }
        //        sb.Append(")");
        //        return sb.ToString();
        //    }
        //}

		public virtual Type ReturnType
		{
			get
			{
				return _returnType;
			}
			set
			{
                if (_returnType != value)
				{
                    _returnType = value;
				}
			}
		}

        //public virtual string Container
        //{
        //    get
        //    {
        //        string	s = string.Empty;
        //        if (ParentType != null)
        //        {
        //            s = ParentType.Name;
        //            if (!string.IsNullOrEmpty(s))
        //            {
        //                return s;
        //            }
        //        }
        //        return s;
        //    }
        //}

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

		public virtual bool IsAbstract
		{
			get
			{
				return _isAbstract;
			}
			set
			{
                if (IsAbstract != value)
				{
                    _isAbstract = value;
                    if (value)
					{
						IsVirtual = true;
						IsSealed = false;
						IsStatic = false;
						
					}
				}
			}
		}

		public virtual bool IsOverridden
		{
			get
			{
				return _isOverridden;
			}
			set
			{
                if (IsOverridden != value)
				{
                    _isOverridden = value;
                    if (value)
					{
						IsVirtual = true;
						IsStatic = false;
					}
				}
			}
		}

        public virtual MethodLocalVarChildrenCollection LocalVars
        {
            get
            {
                return _localVars;
            }
            protected set
            {
                _localVars = value;
            }
        }

        //ew...
        private bool _isExplicitInterfaceImplementation = false;
        public virtual bool IsExplicitInterfaceImplementation
        {
            get { return _isExplicitInterfaceImplementation; }
            set { _isExplicitInterfaceImplementation = value; }
        }




        public bool IsValueTypeConstructor
        {
            get
            {
                if (!(this is Constructor)) { return false; }
                if (this.IsStatic) { return false; }

                return (this.ParentType is Struct);
            }
        }



        private IStatementContainerStatementOrderedChildrenCollection _statements;
        private bool _isStatic;
        private MemberAccessibility _accessibility;
        private Type _parentType;
        private bool _isVirtual;
        private string _name;
        private bool _isAbstract;
        private MethodParameterOrderedChildrenCollection _parameters;
        private Type _returnType;
        private bool _isOverridden;
        private bool _isSealed;
        private MethodLocalVarChildrenCollection _localVars;


        #region IComparable<Method> Members

        public int CompareTo(Method other)
        {
            int x = Name.CompareTo(other.Name);
            if (x != 0)
            {
                return x;
            }

            x = Parameters.Count.CompareTo(other.Parameters.Count);
            if (x != 0)
            {
                return x;
            }

            int i;
            for (i = 0; i < Parameters.Count; i++)
            {
                x = Parameters[i].Type.CompareTo(other.Parameters[i].Type);
            }

            return 0;
        }

        #endregion
    }
}
