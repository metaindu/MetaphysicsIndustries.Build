using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ZirconiaElement<T>/* : Element */ where T : ProjectElement, new()
    {
        public ZirconiaElement()
        {
            _projectElement = new T();
        }

        public ZirconiaElement(T projectElement)
        {
            if (projectElement == null) { throw new ArgumentNullException("projectElement"); }

            _projectElement = projectElement;
        }

        private T _projectElement;
        public T ProjectElement
        {
            get { return _projectElement; }
        }

    }
}
