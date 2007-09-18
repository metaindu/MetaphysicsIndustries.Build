
/*****************************************************************************
 *                                                                           *
 *  TypeSelectionEditor.cs                                                   *
 *  12 February 2007                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A class that opens a TypeSelectionForm to edit the value of an IType^    *
 *    property.                                                              *
 *                                                                           *
 *  This function retrieves the containing Project object from the           *
 *    object given by ITypeDescriptorContext's Instance property.            *
 *                                                                           *
 *  This file is auto-generated.                                             *
 *                                                                           *
 *****************************************************************************/



using MetaphysicsIndustries.Build;
using System.Diagnostics;


namespace MetaphysicsIndustries.Build.Plugin
{
	public partial class TypeSelectionEditor
	{

		public Project GetProject(object o)
		{
			object _o = o;

			if (o is Automator)
			{
				return ((Automator)(o)).ParentProject;//.ParentClass.ParentNamespace.ParentProject;
			}
			if (o is BaseClassInheritance)
			{
				return ((BaseClassInheritance)(o)).ParentProject;//.InheritedClass.ParentNamespace.ParentProject;
			}
			if (o is Event)
			{
				return ((Event)(o)).ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is EventAccessor)
			{
				return ((EventAccessor)(o)).ParentProject;//.ParentEvent.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is EventAccessorWrapper)
			{
				return ((EventAccessorWrapper)(o)).EventAccessor.ParentProject;//.ParentEvent.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is EventWrapper)
			{
				return ((EventWrapper)(o)).Event.ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is Field)
			{
				return ((Field)(o)).ParentProject;//.ParentClass.ParentNamespace.ParentProject;
			}
			if (o is FieldWrapper)
			{
				return ((FieldWrapper)(o)).Field.ParentProject;//.ParentClass.ParentNamespace.ParentProject;
			}
			if (o is HeaderInclude)
			{
				//return ((HeaderInclude)(o)).ParentProject;//.ParentCodeFile;
			}
			if (o is Interface)
			{
				return ((Interface)(o)).ParentProject;//.ParentNamespace.ParentProject;
			}
			if (o is InterfaceInheritance)
			{
				return ((InterfaceInheritance)(o)).ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is InterfaceWrapper)
			{
				return ((InterfaceWrapper)(o)).Interface.ParentProject;//.ParentNamespace.ParentProject;
			}
			if (o is Method)
			{
				return ((Method)(o)).ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is MethodWrapper)
			{
				return ((MethodWrapper)(o)).Method.ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is Namespace)
			{
				return ((Namespace)(o)).ParentProject;//.ParentProject;
			}
			if (o is NamespaceWrapper)
			{
				return ((NamespaceWrapper)(o)).Namespace.ParentProject;//.ParentProject;
			}
			if (o is Project)
			{
				return ((Project)(o));
			}
			if (o is Property)
			{
				return ((Property)(o)).ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is PropertyAccessor)
			{
				return ((PropertyAccessor)(o)).ParentProject;//.ParentProperty.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is PropertyAccessorWrapper)
			{
				return ((PropertyAccessorWrapper)(o)).PropertyAccessor.ParentProject;//.ParentProperty.ParentInterface.ParentNamespace.ParentProject;
			}
			if (o is PropertyWrapper)
			{
				return ((PropertyWrapper)(o)).Property.ParentProject;//.ParentInterface.ParentNamespace.ParentProject;
			}
            if (o is Parameter)
            {
                return ((Parameter)(o)).ParentProject;
            }
            if (o is ParameterWrapper)
            {
                return ((ParameterWrapper)(o)).Parameter.ParentProject;
            }
			if (o is MetaphysicsIndustries.Build.Plugin.Type)
			{
				return this.GetProject(((MetaphysicsIndustries.Build.Plugin.Type)(o)).InternalType);
			}
            if (o is TypeOfType)
			{
                TypeOfType t;
                t = ((TypeOfType)(o));
                if (t.ReferencedType != null)
				{
					return this.GetProject(t.ReferencedType);
				}

				//return null;
			}

			Debug.Fail("Unknown object passed to TypeSelectionEditor::GetProject: " + o.GetType().FullName);

			return null;
		}



	}
}



