using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class InfoManager<T> : InfoManagerBase
        where T : ProjectElement
    {
        public InfoManager(T projectElement)
        {
            if (projectElement == null) { throw new ArgumentNullException("projectElement"); }

            _projectElement = projectElement;

            //InitSections(elem);
            //InitSubElements(elem);
        }

        public override void Dispose()
        {
            _projectElement.Dispose();

            base.Dispose();
        }

        //public virtual string ElementName
        //{
        //    get { return "ProjectElement"; }
        //}

        public override string Header
        {
            get { return ElementName; }
        }

        public virtual void InitSections(ZirconiaElement<T> elem)
        {
            InternalInitSections(elem);
        }

        protected virtual void InternalInitSections(ZirconiaElement<T> elem)
        {
        }

        public virtual void InitSubElements(ZirconiaElement<T> elem)
        {
            InternalInitSubElements(elem);
        }

        protected virtual void InternalInitSubElements(ZirconiaElement<T> elem)
        {
        }

        private T _projectElement;
        public T ProjectElement
        {
            get { return _projectElement; }
        }
        public override ProjectElement ProjectElementBase
        {
            get { return ProjectElement; }
        }
    }
}
