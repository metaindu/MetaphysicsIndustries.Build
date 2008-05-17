

/*****************************************************************************
 *                                                                           *
 *  ProjectInfoManager.ValueManagers.Generated.cs                            *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ProjectInfoManager.        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ProjectInfoManager : InfoManager<Project>
        , IValueContainer<string, ProjectInfoManager.AuthorDummyType>
        , IValueContainer<string, ProjectInfoManager.CompanyDummyType>
        , IValueContainer<string, ProjectInfoManager.DescriptionDummyType>
        , ICollectionContainer<Interlinking, ProjectInfoManager.InterlinkingsDummyType>
    {
        public override string ElementName
        {
            get { return "Project"; }
        }
        public override void InitSections(ZirconiaElement<Project> elem)
        {
            base.InitSections(elem);

            elem.Sections.Add(new InterlinkingElementSection(new CollectionValueManager<Interlinking, InterlinkingsDummyType>(this)));
        }

        public override void InitSubElements(ZirconiaElement<Project> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new StringSubElement("Author", new ValueManager<string, AuthorDummyType>(this)));
            elem.SubElements.Add(new StringSubElement("Company", new ValueManager<string, CompanyDummyType>(this)));
            elem.SubElements.Add(new StringSubElement("Description", new ValueManager<string, DescriptionDummyType>(this)));
        }

        public class AuthorDummyType { }
        public class CompanyDummyType { }
        public class DescriptionDummyType { }
        public class InterlinkingsDummyType { }

        string IValueContainer<string, ProjectInfoManager.AuthorDummyType>.Value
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
        string IValueContainer<string, ProjectInfoManager.CompanyDummyType>.Value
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
        string IValueContainer<string, ProjectInfoManager.DescriptionDummyType>.Value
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
        ICollection<Interlinking> ICollectionContainer<Interlinking, ProjectInfoManager.InterlinkingsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Interlinkings;
            }
        }
    }
}


