using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public interface ISystemMethod : ISystemMethodBase
    {
        MethodInfo InternalMethod { get; }

        //string Name { get; }
        //MemberAccessibility Accessibility { get; }
        //Type ParentType { get; }
        //bool IsStatic { get; }
        //bool IsSealed { get; }
        //bool IsVirtual { get; }
        //bool IsAbstract { get; }
        //bool IsOverridden { get; }
        //bool IsExplicitInterfaceImplementation { get; }

        //MethodParameterOrderedChildrenCollection Parameters { get; }
        //IStatementContainerStatementOrderedChildrenCollection Statements { get; }
        //MethodLocalVarChildrenCollection LocalVars { get; }
        //Type ReturnType { get; }

        //void SetName(string name);
        //void SetAccessibility(MemberAccessibility accessibility);
        //void SetParentType(Type parentType);
        //void SetIsStatic(bool isStatic);
        //void SetIsSealed(bool isSealed);
        //void SetIsVirtual(bool isVirtual);
        //void SetIsAbstract(bool isAbstract);
        //void SetIsOverridded(bool isOverridded);
        //void SetIsExplicitInterfaceImplementation(bool isExplicitInterfaceImplementation);

        //void SetParameters(MethodParameterOrderedChildrenCollection parameters);
        //void SetStatements(IStatementContainerStatementOrderedChildrenCollection statements);
        //void SetLocalVars(MethodLocalVarChildrenCollection localVars);
        //void SetReturnType(Type returnType);

    }
}
