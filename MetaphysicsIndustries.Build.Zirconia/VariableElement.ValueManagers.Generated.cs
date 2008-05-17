

/*****************************************************************************
 *                                                                           *
 *  VariableElement.ValueManagers.Generated.cs                               *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for VariableElement<T>.        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class VariableElement<T> : ZirconiaElement<T>
        , IValueContainer<Type, VariableElement<T>.TypeDummyType>
        where T : Variable
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new ZirconiaSubElement<Type>("Type", new ValueManager<Type, TypeDummyType>(this), new TypeMenuItemSource()));
        }

        public class TypeDummyType { }

        Type IValueContainer<Type, VariableElement<T>.TypeDummyType>.Value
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


