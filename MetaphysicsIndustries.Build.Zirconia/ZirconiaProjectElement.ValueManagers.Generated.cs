

/*****************************************************************************
 *                                                                           *
 *  ZirconiaProjectElement.ValueManagers.Generated.cs                        *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ZirconiaProjectElement.    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaProjectElement : ZirconiaElement<Project>
        , IValueContainer<string, ZirconiaProjectElement.AuthorDummyType>
        , IValueContainer<string, ZirconiaProjectElement.CompanyDummyType>
        , IValueContainer<string, ZirconiaProjectElement.DescriptionDummyType>
        , ICollectionContainer<Interlinking, ZirconiaProjectElement.InterlinkingsDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

            Sections.Add(new InterlinkingElementSection(new CollectionValueManager<Interlinking, InterlinkingsDummyType>(this)));
        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new StringSubElement("Author", new ValueManager<string, AuthorDummyType>(this)));
            SubElements.Add(new StringSubElement("Company", new ValueManager<string, CompanyDummyType>(this)));
            SubElements.Add(new StringSubElement("Description", new ValueManager<string, DescriptionDummyType>(this)));
        }

        public class AuthorDummyType { }
        public class CompanyDummyType { }
        public class DescriptionDummyType { }
        public class InterlinkingsDummyType { }

        string IValueContainer<string, ZirconiaProjectElement.AuthorDummyType>.Value
        {
            get
            {
                return ProjectElement.Author;
            }
            set
            {
                ProjectElement.Author = value;
            }
        }
        string IValueContainer<string, ZirconiaProjectElement.CompanyDummyType>.Value
        {
            get
            {
                return ProjectElement.Company;
            }
            set
            {
                ProjectElement.Company = value;
            }
        }
        string IValueContainer<string, ZirconiaProjectElement.DescriptionDummyType>.Value
        {
            get
            {
                return ProjectElement.Description;
            }
            set
            {
                ProjectElement.Description = value;
            }
        }
        ICollection<Interlinking> ICollectionContainer<Interlinking, ZirconiaProjectElement.InterlinkingsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Interlinkings;
            }
        }
    }
}


