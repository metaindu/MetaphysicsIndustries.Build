using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public interface ISystemType //: ICustomSerialization
    {
        System.Type InternalType { get; }

        string Name { get; }
        string Description { get; }
        TypeVisibility Visibility { get; }
        Namespace ParentNamespace { get; set; }

        Class BaseClass { get; }
        ICollection<Interface> InheritedInterfaces { get; }
        StaticConstructor StaticConstructor { get; set; }
        TypeConstructorChildrenCollection Constructors { get; }
        //destructor
        TypeMethodChildrenCollection Methods { get; }
        TypePropertyChildrenCollection Properties { get; }
        TypeEventChildrenCollection Events { get; }
        TypeFieldChildrenCollection Fields { get; }
        GenericTypeArgumentCollection GenericTypeArguments { get; }
        //Project ParentProject?
        //attributes?

        void SetName(string name);
        void SetDescription(string description);
        void SetVisiblity(TypeVisibility visiblity);
        void SetBaseClass(Class baseClass);


    }
}
