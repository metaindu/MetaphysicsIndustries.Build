using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    public abstract class ProjectElement : IProjectElement, IDisposable
    {
        public static bool DecideAssemblyVersion(System.Type type)
        {
            if (type.Namespace.StartsWith("MetaphysicsIndustries."))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        
        public ProjectElement()
        {
            _controllees = new ProjectElementProjectElementChildrenCollection(this);
        }

        public virtual void Dispose()
        {
            Controllees.Clear();
            Controller = null;
        }

        public virtual ProjectElement BeginClone()
        {
            //ew...
            System.Type type = GetType();
            Assembly assembly = type.Assembly;
            object instance = assembly.CreateInstance(type.FullName);
            return (ProjectElement)(instance);
        }
        public virtual ProjectElement Clone()
        {
            ProjectElement pe = BeginClone();

            //controller
            //controllees

            return pe;
        }

        //private Project _parentProject;
        public abstract Project ParentProject
        {
            get;// { return _parentProject; }
            //set { _parentProject = value; }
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

        private object _extraInfo;

        public object ExtraInfo
        {
            get { return _extraInfo; }
            set { _extraInfo = value; }
        }


        ProjectElement _controller;
        ProjectElementProjectElementChildrenCollection _controllees;
    }
}
