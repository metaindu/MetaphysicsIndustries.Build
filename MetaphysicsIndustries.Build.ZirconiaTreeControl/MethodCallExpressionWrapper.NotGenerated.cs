
/*****************************************************************************
 *                                                                           *
 *  MethodCallExpressionWrapper.NotGenerated.cs                              *
 *  1 October 2007                                                           *
 *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A wrapper class for MethodCallExpression objects that exposes useful     *
 *    properties to the component model and the Property Browser window.     *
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
    public partial class MethodCallExpressionWrapper : ObjectWrapper,
        IPropertyRep<Expression, MethodCallExpressionWrapper.ValueDummyType>,
        IPropertyRep<Method, MethodCallExpressionWrapper.MemberMethodDummyType>
    {
        //public override string GetNodeText()
        //{
        //    string str = base.GetNodeText();
        //    if (MemberMethod != null)
        //    {
        //        str += ": " + MemberMethod.Name;
        //    }
        //    return str;
        //}
    }
}



