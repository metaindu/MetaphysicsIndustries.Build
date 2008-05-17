using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class ZirconiaElementBase : Element, ISubElementBaseContainer
    {
        public static float HeaderHeight
        {
            get { return 16; }
        }

        public ZirconiaElementBase()
        {
            _subElements = new ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection(this);
            _sections = new ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection(this);
            _connectors = new ZirconiaElementBaseIZirconiaSubElementParentChildrenCollection(this);

        }

        public override void Dispose()
        {
            DisposeSubElements();

            DisposeSections();

            //Connectors.Clear();
            Connectors.Dispose();

            base.Dispose();
        }

        protected void DisposeSections()
        {
            ElementSectionBase[] array = new ElementSectionBase[_sections.Count];
            _sections.CopyTo(array, 0);

            foreach (ElementSectionBase section in array)
            {
                section.Dispose();
            }

            _sections.Clear();

            _sections.Dispose();
        }

        protected void DisposeSubElements()
        {
            DisposeCollection(_subElements);
        }

        protected void DisposeCollection<T>(ICollection<T> collection)
        {
            T[] array = new T[collection.Count];
            collection.CopyTo(array, 0);
            collection.Clear();

            foreach (T t in array)
            {
                if (t is IDisposable)
                {
                    ((IDisposable)t).Dispose();
                }
            }

            if (collection is IDisposable)
            {
                ((IDisposable)collection).Dispose();
            }
        }

        private ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection _subElements;
        public ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection SubElements
        {
            get { return _subElements; }
        }

        private ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection _sections;
        public ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection Sections
        {
            get { return _sections; }
        }

        ZirconiaElementBaseIZirconiaSubElementParentChildrenCollection _connectors;
        public virtual ZirconiaElementBaseIZirconiaSubElementParentChildrenCollection Connectors
        {
            get { return _connectors; }
        }

        float _headerWidth;
        protected float HeaderWidth
        {
            get { return _headerWidth; }
            set
            {
                if (_headerWidth != value)
                {
                    _headerWidth = value;

                    UpdateSizeForMembers();
                }
            }
        }

        private Dictionary<ElementSectionBase, float> _sectionTopsInElementSpace = new Dictionary<ElementSectionBase, float>();
        private float _totalSectionHeight = 0;
        public void UpdateSizeForMembers()
        {
            float height = HeaderHeight + 2;
            float width = HeaderWidth;
            SizeF size;

            _sectionTopsInElementSpace.Clear();

            foreach (ElementSectionBase section in Sections)
            {
                _sectionTopsInElementSpace[section] = height;

                size = section.Size;
                height += size.Height;
                width = Math.Max(width, size.Width);
            }

            //height += 2;

            _totalSectionHeight = height;

            foreach (SubElementBase sub in SubElements)
            {
                size = sub.Size;
                height += size.Height;
                width = Math.Max(width, size.Width);
            }

            SizeF s = new SizeF(width, height);
            PointF l = Location;

            //Framework.Move or Framework.Resize
            //if (Framework != null)
            //{
            //    Framework.Move(this, Location - Size + s);
            //    Framework.Move(this, l);
            //}

            //if (Framework != null && Framework.ParentControl != null)
            //{
            //    Framework.ParentControl.InvalidateRectFromBox(this, 2);
            //}


            Size = s;

            //if (Framework != null && Framework.ParentControl != null)
            //{
            //    Framework.ParentControl.InvalidateRectFromBox(this, 2);
            //}

            RoutePaths();
        }

        public ElementSectionBase GetElementSectionFromPointInDocumentSpace(PointF location)
        {
            if (!Rect.Contains(location))
            {
                return null;
            }

            if (location.Y < Top + HeaderHeight + 2)
            {
                return null;
            }

            foreach (ElementSectionBase section in Sections)
            {
                if (location.Y >= Top + _sectionTopsInElementSpace[section] &&
                    location.Y < Top + _sectionTopsInElementSpace[section] + section.Height)
                {
                    return section;
                }
            }

            return null;
        }

        public SubElementBase GetSubElementFromPointInDocumentSpace(PointF locationInDocSpace)
        {
            return GetSubElementFromPointInDocumentSpace(Location, locationInDocSpace);
        }

        public SubElementBase GetSubElementFromPointInDocumentSpace(PointF subElementBaseContainerLocation, PointF locationInDocSpace)
        {
            //this method completely ignores subElementBaseContainerLocation

            if (!Rect.Contains(locationInDocSpace))
            {
                return null;
            }

            if (locationInDocSpace.Y < Top + HeaderHeight + 2)
            {
                return null;
            }

            float top = Top + _totalSectionHeight;

            if (locationInDocSpace.Y < top)
            {
                ElementSectionBase section;

                section = GetElementSectionFromPointInDocumentSpace(locationInDocSpace);
                return section.GetSubElementFromPointInDocumentSpace(new PointF(Left, Top + _sectionTopsInElementSpace[section]), locationInDocSpace);
            }

            foreach (SubElementBase sub in SubElements)
            {
                top += sub.Height;

                if (locationInDocSpace.Y < top)
                {
                    return sub;
                }
            }

            return null;
        }


        public abstract string Header
        {
            get;
        }

        public abstract Pen ChooseHeaderPen();

        public override void Render(Graphics g, Pen pen, Brush brush, Font font)
        {
            //base.Render(g, pen, brush, font);
            g.FillRectangle(Brushes.White, Rect);
            g.DrawRectangle(pen, Left, Top, Width, Height);

            g.DrawLine(pen, Left, Top + HeaderHeight, Left + Width, Top + HeaderHeight);
            //g.DrawLine(pen, Left, Top + HeaderHeight + 2, Left + Width, Top + HeaderHeight + 2);
            g.DrawLine(pen, Left, Top + _totalSectionHeight, Left + Width, Top + _totalSectionHeight);

            Pen headerPen = ChooseHeaderPen();

            RenderHeader(g, headerPen, headerPen.Brush, font);
            RenderSections(g, pen, brush, font);
            RenderSubElements(g, pen, brush, font);
        }

        protected virtual void RenderHeader(Graphics g, Pen pen, Brush brush, Font font)
        {
            g.DrawString(Header, font, brush, Location);
            HeaderWidth = g.MeasureString(Header, font).Width;
        }

        protected virtual void RenderSections(Graphics g, Pen pen, Brush brush, Font font)
        {
            float top = Top + HeaderHeight + 2;

            foreach (ElementSectionBase section in Sections)
            {
                g.DrawLine(pen, Left, top, Left + Width, top);
                section.Render(g, pen, brush, font, Left, top, Width);
                top += section.Height;
            }
        }

        protected virtual void RenderSubElements(Graphics g, Pen pen, Brush brush, Font font)
        {
            float top = Top + _totalSectionHeight;

            foreach (SubElementBase subElement in SubElements)
            {
                subElement.Render(g, pen, brush, font, Left, top, Width);
                top += subElement.Height;
            }
        }


        public virtual PointF GetElementSectionPosition(ElementSectionBase section)
        {
            if (section == null) { throw new ArgumentNullException("section"); }

            if (!Sections.Contains(section))
            {
                throw new ArgumentException("Section is not within the element.");
            }

            return new PointF(Left, Top + _sectionTopsInElementSpace[section]);
        }

        public ZirconiaElementBase ContainingElement
        {
            get { return this; }
        }

        public override BoxFramework Framework
        {
            set
            {
                if (Framework != value)
                {
                    CrystallineControl control = ((value != null) ? (value.ParentControl) : (null));

                    foreach (SubElementBase sub in SubElements)
                    {
                        if (sub is IZirconiaSubElement)
                        {
                            ((IZirconiaSubElement)sub).Path.ParentCrystallineControl = control;
                        }
                    }
                }

                base.Framework = value;
            }
        }

        public PointF GetSubElementPositionInDocumentSpace(SubElementBase subElement)
        {
            PointF pt = new PointF(Left, Top + _totalSectionHeight);

            pt.Y += SubElements.IndexOf(subElement) * ElementSectionBase.SubElementHeight;

            return pt;
        }

        public void RoutePaths()
        {
            foreach (ElementSectionBase section in Sections)
            {
                section.RoutePaths();
            }

            foreach (SubElementBase sub in SubElements)
            {
                if (sub is IZirconiaSubElement)
                {
                    ((IZirconiaSubElement)sub).RoutePath();
                }
            }
        }

        public override PointF GetInboundConnectionPoint(Path path)
        {
            if (!(path is ZirconiaPath)) { return base.GetOutboundConnectionPoint(path); }

            float x = Left;
            float y = Top + HeaderHeight / 2;

            if (!ZirconiaControl.IsPathInboundOnLeft(path))
            {
                x = Right;
            }

            return new PointF(x, y);
        }

        public override PointF GetOutboundConnectionPoint(Path path)
        {
            if (!(path is ZirconiaPath)) { return base.GetOutboundConnectionPoint(path); }

            ZirconiaPath path2 = (ZirconiaPath)path;

            float x = Right;
            float y = path2.SubElement.GetPosition().Y + path2.SubElement.Height / 2;

            if (ZirconiaControl.IsPathOutboundOnLeft(path))
            {
                x = Left;
            }

            return new PointF(x, y);
        }

        public abstract ProjectElement ProjectElementBase
        {
            get;
        }

        //private InfoManagerBase _infoManager;
        //public InfoManagerBase InfoManager
        //{
        //    get { return _infoManager; }
        //    protected set { _infoManager = value; }
        //}
        public abstract InfoManagerBase InfoManagerBase { get; }
    }
}
