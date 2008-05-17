

/*****************************************************************************
 *                                                                           *
 *  VariableInfoManager.ValueManagers.Generated.cs                           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for VariableInfoManager<T>.    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class VariableInfoManager<T> : InfoManager<T>
        , IValueContainer<Type, VariableInfoManager<T>.TypeDummyType>
        where T : Variable
    {
        public override string ElementName
        {
            get { return "Variable<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Type>("Type", new ValueManager<Type, TypeDummyType>(this), new TypeMenuItemSource()));
        }

        public class TypeDummyType { }

        Type IValueContainer<Type, VariableInfoManager<T>.TypeDummyType>.Value
        {
            get
            {
                return ProjectElement.Type;
            }
            set
            {
                ProjectElement.Type = value;
            }
        }
    }
}


