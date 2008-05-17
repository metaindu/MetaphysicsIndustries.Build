
/*****************************************************************************
 *                                                                           *
 *  ProjectElementProjectElementChildrenCollection.cs                        *
 *  20 September 2007                                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of ProjectElement objects for the                *
 *    controller/controllee system.                                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class ProjectElementProjectElementChildrenCollection : ICollection<ProjectElement>
    {
        private ProjectElementProjectElementChildrenCollection() { } 

        public ProjectElementProjectElementChildrenCollection(ProjectElement parent)
        {
            _parent = parent;
            _set = new Set<ProjectElement>();
        }

        public void Dispose()
        {
            Clear();
            //_set = null;
        }

        public virtual void Add(ProjectElement item)
        {
            if (!Contains(item))
            {
                item.Controller = null;
                _set.Add(item);
                item.Controller = _parent;
            }
        }

        public virtual void Clear()
        {
            ProjectElement[] r = new ProjectElement[Count];

            CopyTo(r, 0);

            foreach (ProjectElement _projectElement in r)
            {
                Remove(_projectElement);
            }
            _set.Clear();
        }

        public virtual bool Contains(ProjectElement item)
        {
            return _set.Contains(item);
        }

        public virtual bool Remove(ProjectElement item)
        {
            bool b;
            b = _set.Remove(item);
            if (b && item.Controller == _parent)
            {
                item.Controller = null;
            }
            return b;
        }

        public virtual void CopyTo(ProjectElement[] array, int arrayIndex)
        {
            _set.CopyTo(array, arrayIndex);
        }

        public virtual IEnumerator<ProjectElement> GetEnumerator()
        {
            return _set.GetEnumerator();
        }

        public virtual bool IsReadOnly
        {
            get
            {
                return _set.IsReadOnly;
            }
        }

        public virtual int Count
        {
            get
            {
                return _set.Count;
            }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private ProjectElement _parent;
        private Set<ProjectElement> _set;
    }
}
