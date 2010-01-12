
/*****************************************************************************
 *                                                                           *
 *  DisassemblyManager.cs                                                    *
 *  9 December 2009                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  This class manages information pertinent to the process of               *
 *    disassembling the compiled CIL of a method.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Diagnostics;

namespace MetaphysicsIndustries.Build
{
    public class DisassemblyManager
    {
        public DisassemblyManager(MethodBase methodBase)
        {
            if (methodBase == null) { throw new ArgumentNullException("methodBase"); }
            _methodBase = methodBase;
            _module = _methodBase.Module;

            ExtractParameters(methodBase);
            ExtractLocalVars(methodBase);
        }

        protected void ExtractParameters(MethodBase methodBase)
        {
            foreach (ParameterInfo pi in methodBase.GetParameters())
            {
                Parameter p = new Parameter();

                p.Type = SystemType.GetSystemType(pi.ParameterType);
                p.Name = pi.Name;

                this.Parameters.Add(p);
                Debug.Assert(this.Parameters.IndexOf(p) == pi.Position);

                //attributes
            }
        }

        protected void ExtractLocalVars(MethodBase methodBase)
        {
            MethodBody methodBody = methodBase.GetMethodBody();

            foreach (LocalVariableInfo lvi in methodBody.LocalVariables)
            {
                LocalVar lv = new LocalVar();
                lv.Type = SystemType.GetSystemType(lvi.LocalType);
                lv.Name = string.Format("V_{0}", lvi.LocalIndex);
                this.LocalVars.Add(lv);

                Debug.Assert(this.LocalVars.IndexOf(lv) == lvi.LocalIndex);

                //is pinned?
            }
        }

        Module _module;
        public Module Module
        {
            get { return _module; }
        }

        private MethodBase _methodBase;
        public MethodBase MethodBase
        {
            get { return _methodBase; }
        }



        public class FastList<T> : IList<T>
        {
            private List<T> _list = new List<T>();
            private Dictionary<T, int> _dictionary = new Dictionary<T, int>();

            public int IndexOf(T item)
            {
                if (!Contains(item))
                {
                    return _list.IndexOf(item);
                }

                return _dictionary[item];
            }

            public void Insert(int index, T item)
            {
                int i;
                if (Contains(item))
                {
                    i = IndexOf(item);
                    if (i < index)
                    {
                        index--;
                    }

                    RemoveAt(index);
                }

                _list.Insert(index, item);

                for (i = index; i < Count; i++)
                {
                    _dictionary[_list[i]] = i;
                }
            }

            public void RemoveAt(int index)
            {
                _dictionary.Remove(_list[index]);
                _list.RemoveAt(index);
            }

            public T this[int index]
            {
                get
                {
                    return _list[index];
                }
                set
                {
                    RemoveAt(index);
                    Insert(index, value);
                }
            }
            public int this[T item]
            {
                get { return IndexOf(item); }
            }

            public void Add(T item)
            {
                if (Contains(item))
                {
                    Remove(item);
                }

                Insert(Count, item);
            }

            public void Clear()
            {
                _list.Clear();
                _dictionary.Clear();
            }

            public bool Contains(T item)
            {
                return _dictionary.ContainsKey(item);
            }

            public void CopyTo(T[] array, int arrayIndex)
            {
                _list.CopyTo(array, arrayIndex);
            }

            public int Count
            {
                get { return _list.Count; }
            }

            public bool IsReadOnly
            {
                get { return false; }
            }

            public bool Remove(T item)
            {
                if (!Contains(item))
                {
                    return _list.Remove(item);
                }

                RemoveAt(IndexOf(item));

                return true;
            }

            public IEnumerator<T> GetEnumerator()
            {
                return _list.GetEnumerator();
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        public class IlStatementCollection : List<IlStatement> { }

        public class ParameterCollection : FastList<Parameter> { }

        public class LocalVarCollection : FastList<LocalVar> { }

        private IlStatementCollection _ilStatements = new IlStatementCollection();
        public IlStatementCollection IlStatements
        {
            get { return _ilStatements; }
        }

        public Dictionary<int, IlStatement> StatementsByByteOffset = new Dictionary<int, IlStatement>();
        public Dictionary<IlStatement, int> ByteOffsetsByStatement = new Dictionary<IlStatement, int>();


        private LocalVarCollection _localVars = new LocalVarCollection();
        public LocalVarCollection LocalVars
        {
            get { return _localVars; }
        }

        private ParameterCollection _parameters = new ParameterCollection();
        public ParameterCollection Parameters
        {
            get { return _parameters; }
        }


        public Field ResolveField(byte[] token)
        {
            return ResolveField(ConvertToken(token));
        }
        public Field ResolveField(int token)
        {
            FieldInfo fi = _module.ResolveField(token);

            return SystemField.GetSystemField(fi.DeclaringType, fi);
        }

        public Method ResolveMethod(byte[] token)
        {
            return ResolveMethod(ConvertToken(token));
        }
        public Method ResolveMethod(int token)
        {
            MethodBase mb = _module.ResolveMethod(token);

            if (mb is ConstructorInfo)
            {
                return SystemConstructor.GetSystemConstructor((ConstructorInfo)mb);
            }

            return SystemMethod.GetSystemMethod(mb.DeclaringType, (MethodInfo)mb);
        }

        public string ResolveString(byte[] token)
        {
            return ResolveString(ConvertToken(token));
        }
        public string ResolveString(int token)
        {
            return _module.ResolveString(token);
        }

        public Type ResolveType(byte[] token)
        {
            return ResolveType(ConvertToken(token));
        }
        public Type ResolveType(int token)
        {
            System.Type t = _module.ResolveType(token);

            return SystemType.GetSystemType(t);
        }

        public object ResolveMember(byte[] token)
        {
            return ResolveMember(ConvertToken(token));
        }
        public object ResolveMember(int token)
        {
            throw new NotImplementedException();
        }

        public object ResolveSignature(byte[] token)
        {
            return ResolveSignature(ConvertToken(token));
        }
        public object ResolveSignature(int token)
        {
            throw new NotImplementedException();
        }

        private int ConvertToken(byte[] token)
        {
            return BitConverter.ToInt32(token, 0);
        }

    }
}
