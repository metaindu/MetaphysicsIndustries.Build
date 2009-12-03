using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    //[CustomInstantiationAttribute("CustomInstantiate")]
    public class SystemEnumType : EnumType, ISystemType
    {
        public static SystemEnumType GetSystemEnumType(System.Type type)
        {
            if (type == null) { throw new ArgumentNullException("type"); }
            if (!type.IsEnum) { throw new InvalidOperationException(); }

            if (SystemEnumTypes.ContainsKey(type))
            {
                return SystemEnumTypes[type];
            }

            if (type.IsGenericType && !type.IsGenericTypeDefinition)
            {
                return (SystemEnumType)SystemType.GetSystemType(type);
            }

            return new SystemEnumType(type);
        }

        private static Dictionary<System.Type, SystemEnumType> _systemEnumTypes = new Dictionary<System.Type, SystemEnumType>();

        protected static Dictionary<System.Type, SystemEnumType> SystemEnumTypes
        {
            get { return _systemEnumTypes; }
            set { _systemEnumTypes = value; }
        }

        protected SystemEnumType(System.Type internalType)
        {
            _internalType = internalType;

            SystemEnumTypes[internalType] = this;

            Methods = null;
            Properties = null;
            Events = null;
            Fields = null;
            //GenericTypeArguments = null;
            base.BaseClass = null;
            InheritedInterfaces = null;
            Constructors = null;
            SetStaticConstructor(null);

            SystemType.ExtractTypeInfo(this);
        }

        private System.Type _internalType;
        public System.Type InternalType
        {
            get { return _internalType; }
        }

        public override ProjectElement BeginClone()
        {
            return new EnumType();
        }


        public override string Name
        {
            get { return base.Name; }
            set { }
        }

        public override string Description
        {
            get { return base.Description; }
            set { }
        }

        public override TypeVisibility Visibility
        {
            get { return base.Visibility; }
            set { }
        }

        public override string NamespaceName
        {
            get { return InternalType.Namespace; }
        }

        public override TypeMethodChildrenCollection Methods
        {
            get
            {
                if (base.Methods == null)
                {
                    Methods = new TypeMethodChildrenCollection(this);
                    SystemType.ExtractMethods(this);
                }
                return base.Methods;
            }
        }

        public override TypePropertyChildrenCollection Properties
        {
            get
            {
                if (base.Properties == null)
                {
                    Properties = new TypePropertyChildrenCollection(this);
                    SystemType.ExtractProperties(this);
                }
                return base.Properties;
            }
        }

        public override TypeEventChildrenCollection Events
        {
            get
            {
                if (base.Events == null)
                {
                    Events = new TypeEventChildrenCollection(this);
                    SystemType.ExtractEvents(this);
                }
                return base.Events;
            }
        }

        public override TypeFieldChildrenCollection Fields
        {
            get
            {
                if (base.Fields == null)
                {
                    Fields = new TypeFieldChildrenCollection(this);
                    SystemType.ExtractFields(this);
                }
                return base.Fields;
            }
        }

        //public override GenericTypeArgumentCollection GenericTypeArguments
        //{
        //    get
        //    {
        //        if (base.GenericTypeArguments == null)
        //        {
        //            GenericTypeArguments = new GenericTypeArgumentCollection();
        //            SystemType.ExtractGenericTypeArguments(this);
        //        }
        //        return base.GenericTypeArguments;
        //    }
        //    protected set { }
        //}

        private bool _baseClassInitialized = false;
        public override Class BaseClass
        {
            get
            {
                if (!_baseClassInitialized)
                {
                    SystemType.ExtractBaseClass(this);
                    _baseClassInitialized = true;
                }
                return base.BaseClass;
            }
            set { }
        }

        public override ICollection<Interface> InheritedInterfaces
        {
            get
            {
                if (base.InheritedInterfaces == null)
                {
                    base.InheritedInterfaces = new Set<Interface>();
                    SystemType.ExtractInheritedInterfaces(this);
                }
                return base.InheritedInterfaces;
            }
        }

        public override TypeConstructorChildrenCollection Constructors
        {
            get
            {
                if (base.Constructors == null)
                {
                    base.Constructors = new TypeConstructorChildrenCollection(this);
                    SystemType.ExtractConstructors(this);
                }
                return base.Constructors;
            }
        }

        private bool _staticConstructorInitialized = false;
        public override StaticConstructor StaticConstructor
        {
            get
            {
                if (!_staticConstructorInitialized)
                {
                    SystemType.ExtractStaticConstructor(this);
                    _staticConstructorInitialized = true;
                }
                return base.StaticConstructor;
            }
            set { }
        }

        //disposer?

        #region ISystemType Members

        void ISystemType.SetName(string name)
        {
            base.Name = name;
        }

        void ISystemType.SetDescription(string description)
        {
            base.Description = description;
        }

        void ISystemType.SetVisiblity(TypeVisibility visiblity)
        {
            base.Visibility = visiblity;
        }

        void ISystemType.SetBaseClass(Class baseClass)
        {
            base.BaseClass = baseClass;
        }

        #endregion


        //#region ICustomSerialization Members

        //public void Deserialize(IEnumerable<string> lines)
        //{
        //}

        //public IEnumerable<string> Serialize()
        //{
        //    return new string[] { Serializer.FormatTypeName(InternalType, ProjectElement.DecideAssemblyVersion) };
        //}

        //#endregion

        //object CustomInstantiate(Deserializer des, string[] lines)
        //{
        //    return SystemType.GetSystemType(Serializer.ParseTypeNameS(lines[0]));
        //}
    }
}
