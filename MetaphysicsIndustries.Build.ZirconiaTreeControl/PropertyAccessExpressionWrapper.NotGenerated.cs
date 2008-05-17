
/*****************************************************************************
 *                                                                           *
 *  PropertyAccessExpressionWrapper.cs                                       *
 *  6 October 2007                                                           *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for PropertyAccessExpression objects that exposes        *
 *    useful properties to the component model and the Property Browser      *
 *    window.                                                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;
using System.Windows.Forms;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public partial class PropertyAccessExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, PropertyAccessExpressionWrapper.ValueDummyType>,
        IPropertyRep<Property, PropertyAccessExpressionWrapper.MemberPropertyDummyType>
    {
    }
}



