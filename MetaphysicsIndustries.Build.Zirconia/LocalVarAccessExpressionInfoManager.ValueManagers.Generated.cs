

/*****************************************************************************
 *                                                                           *
 *  LocalVarAccessExpressionInfoManager.ValueManagers.Generated.cs           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   LocalVarAccessExpressionInfoManager.                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LocalVarAccessExpressionInfoManager : ExpressionInfoManager<LocalVarAccessExpression>
        , IValueContainer<LocalVar, LocalVarAccessExpressionInfoManager.VariableDummyType>
    {
        public override string ElementName
        {
            get { return "LocalVarAccessExpression"; }
        }
        public override void InitSections(ZirconiaElement<LocalVarAccessExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<LocalVarAccessExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<LocalVar>("Variable", new ValueManager<LocalVar, VariableDummyType>(this), new LocalVarMenuItemSource()));
        }

        public class VariableDummyType { }

        LocalVar IValueContainer<LocalVar, LocalVarAccessExpressionInfoManager.VariableDummyType>.Value
        {
            get
            {
                return ProjectElement.Variable;
            }
            set
            {
                ProjectElement.Variable = value;
            }
        }
    }
}


