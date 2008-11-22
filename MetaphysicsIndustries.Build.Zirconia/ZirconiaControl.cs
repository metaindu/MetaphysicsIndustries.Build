
/*****************************************************************************
 *                                                                           *
 *  ZirconiaControl.Input.cs                                                *
 *  10 January 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A specialized form of the Crystalline control that constructs Build      *
 *    projects.                                                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Collections;
using System.Drawing.Drawing2D;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaControl : CrystallineControl
    {
        public ZirconiaControl()
            : this(null)
        {
        }

        public ZirconiaControl(ZirconiaElementBase root)
        {
            InitializeComponent();


            if (root == null)
            {
                ZirconiaElement<Project> project;
                project = new ZirconiaElement<Project>(new ProjectInfoManager());
                project.ProjectElement.Name = "Unnamed Project";
                project.ProjectElement.Author = "Richard Sartor";
                project.ProjectElement.Company = "Metaphysics Industries, Inc.";
                project.ProjectElement.Description = "Unnamed Project";
                _rootElement = project;
            }
            else
            {
                _rootElement = root;
            }

            RootElement.Location = new PointF(25, 25);
            AddElement(RootElement);

            _connectionDashPen.DashStyle = DashStyle.Dash;

            ShowPathJoints = false;
        }

        //protected override void OnLoad(EventArgs e)
        //{
        //    base.OnLoad(e);
        //}

        protected override void ProcessLoad()
        {
            base.ProcessLoad();

            //SelectionRenderStyle = SelectionRenderStyle.Outline;
        }

        //ZirconiaElement<Project> _project;
        ZirconiaElementBase _rootElement;
        public Project Project
        {
            //get { return _project.ProjectElement; }
            get { return _rootElement.ProjectElementBase.ParentProject; }
        }
        public ZirconiaElementBase RootElement
        {
            get { return _rootElement; }
        }
        public ProjectElement Root
        {
            get { return _rootElement.ProjectElementBase; }
        }

        protected override Pen ChoosePenForElement(Element element)
        {
            if (element == _connectionCandidate)
            {
                return _connectionPen;
            }
            else
            {
                return base.ChoosePenForElement(element);
            }
        }

        protected override Pen ChoosePenForPath(Path path)
        {
            if (path is ZirconiaPath)
            {
                ZirconiaPath path2 = (ZirconiaPath)path;

                if (path2.State == ZirconiaPathState.Controlling)
                {
                    return Pens.Blue;
                }
                else if (path2.State == ZirconiaPathState.Using)
                {
                    return Pens.Green;
                }
                //else if (path2.State == ZirconiaPathState.Connecting)
                //{
                //    return _connectionDashPen;
                //}
            }

            return base.ChoosePenForPath(path);
        }

        ZirconiaElementBase GetSelectedElementAtLocationInDocumentSpace(PointF locationInDocSpace)
        {
            if (SelectionElement.Count < 1) { return null; }

            Set<Element> elementsAtLocation = GetElementsAtPoint(locationInDocSpace);

            foreach (Element elem in elementsAtLocation)
            {
                if (elem is ZirconiaElementBase && SelectionElement.Contains(elem))
                {
                    return (ZirconiaElementBase)elem;
                }
            }

            return null;
        }

        protected override void InternalRoutePath(Path path)
        {
            if (IsPathRoutedNormally(path))
            {
                base.InternalRoutePath(path);
            }
            else
            {
                InvalidateRectFromPath(path);

                foreach (PathJoint pj in path.PathJoints)
                {
                    SelectionPathJoint.Remove(pj);
                }
                path.PathJoints.Clear();


                float x;
                RectangleF fromRect = path.From.Rect;
                RectangleF toRect = path.To.Rect;
                float arrowSize = 3 * path.ArrowSize;

                if (IsPathOutboundOnLeft(path))
                {
                    x = Math.Min(fromRect.Left, toRect.Left) - arrowSize;
                }
                else
                {
                    x = Math.Max(fromRect.Right, toRect.Right) + arrowSize;
                }

                PointF fromPoint = path.From.GetOutboundConnectionPoint(path);
                PointF toPoint = path.To.GetInboundConnectionPoint(path);

                path.PathJoints.Add(new PathJoint(fromPoint));
                path.PathJoints.Add(new PathJoint(x, fromPoint.Y));
                path.PathJoints.Add(new PathJoint(x, toPoint.Y));
                path.PathJoints.Add(new PathJoint(toPoint));

                InvalidateRectFromPath(path);
            }
        }

        public static bool IsPathRoutedNormally(Path path)
        {
            if (path.From == null || path.To == null)
            {
                return true;
            }

            RectangleF fromRect = path.From.Rect;
            RectangleF toRect = path.To.Rect;
            float arrowSize = path.ArrowSize;

            fromRect.Inflate(arrowSize, 0);
            toRect.Inflate(arrowSize, 0);

            if (fromRect.Left > toRect.Right || fromRect.Right < toRect.Left)
            {
                return true;
            }

            return false;
        }

        public static bool IsPathInboundOnLeft(Path path)
        {
            if (path.From == null || path.To == null)
            {
                return true;
            }

            if (IsPathRoutedNormally(path))
            {
                return (path.From.Left - path.ArrowSize < path.To.Right + path.ArrowSize);
            }

            RectangleF fromRect = path.From.Rect;
            RectangleF toRect = path.To.Rect;
            float arrowSize = path.ArrowSize;

            fromRect.Inflate(arrowSize, arrowSize);
            toRect.Inflate(arrowSize, arrowSize);

            if (fromRect.Left <= toRect.Right && fromRect.Right >= toRect.Left)
            {
                //intersect

                float leftDiff = Math.Abs(fromRect.Left - toRect.Left);
                float rightDiff = Math.Abs(fromRect.Right - toRect.Right);

                if (leftDiff < rightDiff)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsPathOutboundOnLeft(Path path)
        {
            if (path.From == null || path.To == null)
            {
                return false;
            }

            if (IsPathRoutedNormally(path))
            {
                return (path.From.Left - path.ArrowSize >= path.To.Right + path.ArrowSize);
            }

            RectangleF fromRect = path.From.Rect;
            RectangleF toRect = path.To.Rect;
            float arrowSize = path.ArrowSize;

            fromRect.Inflate(arrowSize, arrowSize);
            toRect.Inflate(arrowSize, arrowSize);

            if (fromRect.Left <= toRect.Right && fromRect.Right >= toRect.Left)
            {
                //intersect

                float leftDiff = Math.Abs(fromRect.Left - toRect.Left);
                float rightDiff = Math.Abs(fromRect.Right - toRect.Right);

                if (leftDiff < rightDiff)
                {
                    return true;
                }
            }

            return false;
        }

        protected void InvalidateConnectionLine()
        {
            PointF cursorPos = LastMouseMoveInDocument;
            PointF managerPos = GetConnectionManagerPoint();

            InvalidateRectFromPointsInDocument(cursorPos, managerPos);
        }

        protected PointF GetConnectionManagerPoint()
        {
            PointF managerPos = _connectionManager.GetPosition();
            managerPos.X += _connectionManager.Size.Width / 2;
            managerPos.Y += _connectionManager.Size.Height / 2;
            return managerPos;
        }

        //this needs to be moved down to Crystalline
        protected PointF GetCenterOfElement(Element element)
        {
            PointF pt = element.Location;
            pt.X += element.Width / 2;
            pt.Y += element.Height / 2;
            return pt;
        }

        protected override void ProcessPaint(PaintEventArgs e)
        {
            base.ProcessPaint(e);

            if (_connecting)
            {
                PointF cursorPos = LastMouseMoveInDocument;
                PointF managerPos = GetConnectionManagerPoint();

                if (_connectionCandidate != null)
                {
                    //PointF candidatePos = GetCenterOfElement(_connectionCandidate);
                    //e.Graphics.DrawLine(_connectionPen, managerPos, candidatePos);
                    e.Graphics.DrawLine(_connectionPen, managerPos, cursorPos);
                }
                else
                {
                    e.Graphics.DrawLine(_connectionPen, managerPos, cursorPos);
                }
            }
        }

        //this needs to be moved down to Crystalline
        public virtual void ResetContent()
        {
            SelectionElement.Clear();
            SelectionPathingJunction.Clear();
            SelectionPathJoint.Clear();
            SelectionPathway.Clear();
            Elements.Clear();
            Paths.Clear();
            PathingJunctions.Clear();
            Pathways.Clear();

            //Framework.ResetContent();
        }

        public void SetRootElement(ZirconiaElementBase elem)
        {
            _rootElement = elem;
        }

        internal ZirconiaElementBase GetElement(Type type)
        {
            foreach (Element elem in Elements)
            {
                if (elem is ZirconiaElementBase)
                {
                    ZirconiaElementBase elem2 = (ZirconiaElementBase)elem;
                    if (elem2.ProjectElementBase == type)
                    {
                        return elem2;
                    }
                }
            }

            return null;
        }
    }
}

