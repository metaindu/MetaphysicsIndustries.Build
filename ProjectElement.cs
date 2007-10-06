using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public abstract class ProjectElement : IProjectElement, IDisposable
    {
        public ProjectElement()
        {
            _controllees = new ProjectElementProjectElementChildrenCollection(this);
        }

        public virtual void Dispose()
        {
            Controllees.Clear();
            Controller = null;
        }

        public abstract Project ParentProject
        {
            get;
        }

        public virtual ProjectElement Controller
        {
            get
            {
                return _controller;
            }
            set
            {
                if (_controller != value)
                {
                    OnControllerChanging(new EventArgs());

                    _controller = value;

                    OnControllerChanged(new EventArgs());
                }
            }
        }

        public event EventHandler ControllerChanging;
        public event EventHandler ControllerChanged;

        protected void OnControllerChanged(EventArgs e)
        {
            if (_controller != null)
            {
                _controller.Controllees.Add(this);
            }

            if (ControllerChanged != null)
            {
                ControllerChanged(this, e);
            }
        }

        protected void OnControllerChanging(EventArgs e)
        {
            if (Controller != null)
            {
                Controller.Controllees.Remove(this);
            }

            if (ControllerChanging != null)
            {
                ControllerChanging(this, e);
            }
        }

        public virtual ProjectElementProjectElementChildrenCollection Controllees
        {
            get
            {
                return _controllees;
            }
        }

        ProjectElement _controller;
        ProjectElementProjectElementChildrenCollection _controllees;
    }
}
