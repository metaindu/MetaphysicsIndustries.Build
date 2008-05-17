using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface ISubElementBaseContainer
    {
        void UpdateSizeForMembers();
        SubElementBase GetSubElementFromPointInDocumentSpace(PointF subElementBaseContainerLocation, PointF locationInDocSpace);
        PointF GetSubElementPositionInDocumentSpace(SubElementBase subElement);

        ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection SubElements
        {
            get;
        }
        ZirconiaElementBase ContainingElement
        {
            get;
        }
    }
}
