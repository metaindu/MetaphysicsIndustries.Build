using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ZirconiaElement<T> : ZirconiaElementBase
        where T : ProjectElement//, new()
    {
        protected ZirconiaElement()
        {
        }

        public ZirconiaElement(InfoManager<T> infoManager)
        {
            //if (projectElement == null) { throw new ArgumentNullException("projectElement"); }
            if (infoManager == null) { throw new ArgumentNullException("infoManager"); }

            //_projectElement = projectElement;
            _infoManager = infoManager;

            infoManager.InitSections(this);
            infoManager.InitSubElements(this);

            //InitSections();
            //InitSubElements();

            UpdateSizeForMembers();
        }

        public override void Dispose()
        {
            _infoManager.Dispose();

            base.Dispose();
        }

        private InfoManager<T> _infoManager;
        public InfoManager<T> InfoManager
        {
            get { return _infoManager; }
        }
        public override InfoManagerBase InfoManagerBase
        {
            get { return InfoManager; }
        }

        //protected virtual void InitSections()
        //{
        //}

        //protected virtual void InitSubElements()
        //{
        //}

        public override string Header
        {
            get { return InfoManager.Header; }
        }

        public T ProjectElement
        {
            get { return InfoManager.ProjectElement; }
        }
        public override ProjectElement ProjectElementBase
        {
            get { return ProjectElement; }
        }

        public override Pen ChooseHeaderPen()
        {
            if (ProjectElement.ParentProject == null)
            {
                return Pens.Red;
            }
            else
            {
                return Pens.Blue;
            }
        }
    }
}
