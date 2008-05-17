

/*****************************************************************************
 *                                                                           *
 *  ParameterAccessExpressionInfoManager.ValueManagers.Generated.cs          *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ParameterAccessExpressionInfoManager.                                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ParameterAccessExpressionInfoManager : ExpressionInfoManager<ParameterAccessExpression>
        , IValueContainer<Parameter, ParameterAccessExpressionInfoManager.ParamDummyType>
    {
        public override string ElementName
        {
            get { return "ParameterAccessExpression"; }
        }
        public override void InitSections(ZirconiaElement<ParameterAccessExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<ParameterAccessExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Parameter>("Param", new ValueManager<Parameter, ParamDummyType>(this), new ParameterMenuItemSource()));
        }

        public class ParamDummyType { }

        Parameter IValueContainer<Parameter, ParameterAccessExpressionInfoManager.ParamDummyType>.Value
        {
            get
            {
                return ProjectElement.Param;
            }
            set
            {
                ProjectElement.Param = value;
            }
        }
    }
}


