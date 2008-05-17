using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaProjectElement : ZirconiaElement<Project>, INameContainer
        , ICollectionContainer<Namespace, ZirconiaProjectElement.NamespacesDummyType>
        , ICollectionContainer<Type, ZirconiaProjectElement.TypesDummyType>
        //, ICollectionContainer<Expression, ZirconiaProjectElement.ExpressionsDummyType>
    {
        public ZirconiaProjectElement()
            : this(new Project())
        {
        }

        public ZirconiaProjectElement(Project projectElement, InfoManager<Project> infoManager)
            : base(projectElement, infoManager)
        {
            Sections.Add(new NamespaceElementSection(new CollectionValueManager<Namespace, NamespacesDummyType>(this)));
            Sections.Add(new TypeElementSection(new CollectionValueManager<Type, TypesDummyType>(this)));
            //Sections.Add(new ExpressionElementSection(new CollectionValueManager<Expression, ExpressionsDummyType>(this)));
        }

        public class NamespacesDummyType { }
        public class TypesDummyType { }
        //public class ExpressionsDummyType { }

        public override string Header
        {
            get { return "Project: " + ProjectElement.Name; }
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }

        ICollection<Namespace> ICollectionContainer<Namespace, ZirconiaProjectElement.NamespacesDummyType>.Collection
        {
            get
            {
                return ProjectElement.GlobalNamespace.Namespaces;
            }
        }
        ICollection<Type> ICollectionContainer<Type, ZirconiaProjectElement.TypesDummyType>.Collection
        {
            get
            {
                return ProjectElement.GlobalNamespace.Types;
            }
        }

        //Set<Expression> _expressions = new Set<Expression>();
        //ICollection<Expression> ICollectionContainer<Expression, ZirconiaProjectElement.ExpressionsDummyType>.Collection
        //{
        //    get
        //    {
        //        return _expressions;
        //    }
        //}
    }
}
