using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ProjectInfoManager : InfoManager<Project>, INameContainer
        , ICollectionContainer<Namespace, ProjectInfoManager.NamespacesDummyType>
        , ICollectionContainer<Type, ProjectInfoManager.TypesDummyType>
    {
        public ProjectInfoManager()
            : base(new Project())
        {
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        protected override void InternalInitSections(ZirconiaElement<Project> elem)
        {
            base.InternalInitSections(elem);
            elem.Sections.Add(new NamespaceElementSection(new CollectionValueManager<Namespace, NamespacesDummyType>(this)));
            elem.Sections.Add(new TypeElementSection(new CollectionValueManager<Type, TypesDummyType>(this)));
        }

        public class NamespacesDummyType { }
        public class TypesDummyType { }


        public override string Header
        {
            get { return "Project: " + ProjectElement.Name; }
        }


        ICollection<Namespace> ICollectionContainer<Namespace, ProjectInfoManager.NamespacesDummyType>.Collection
        {
            get
            {
                return ProjectElement.GlobalNamespace.Namespaces;
            }
        }
        ICollection<Type> ICollectionContainer<Type, ProjectInfoManager.TypesDummyType>.Collection
        {
            get
            {
                return ProjectElement.GlobalNamespace.Types;
            }
        }

    }
}
