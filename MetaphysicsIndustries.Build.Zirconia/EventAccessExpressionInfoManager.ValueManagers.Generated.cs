

/*****************************************************************************
 *                                                                           *
 *  EventAccessExpressionInfoManager.ValueManagers.Generated.cs              *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   EventAccessExpressionInfoManager.                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EventAccessExpressionInfoManager : ExpressionInfoManager<EventAccessExpression>
        , IValueContainer<Expression, EventAccessExpressionInfoManager.ValueDummyType>
        , IValueContainer<Event, EventAccessExpressionInfoManager.MemberEventDummyType>
    {
        public override string ElementName
        {
            get { return "EventAccessExpression"; }
        }
        public override void InitSections(ZirconiaElement<EventAccessExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<EventAccessExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Value", new ValueManager<Expression, ValueDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Event>("MemberEvent", new ValueManager<Event, MemberEventDummyType>(this), new EventMenuItemSource()));
        }

        public class ValueDummyType { }
        public class MemberEventDummyType { }

        Expression IValueContainer<Expression, EventAccessExpressionInfoManager.ValueDummyType>.Value
        {
            get
            {
                return ProjectElement.Value;
            }
            set
            {
                ProjectElement.Value = value;
            }
        }
        Event IValueContainer<Event, EventAccessExpressionInfoManager.MemberEventDummyType>.Value
        {
            get
            {
                return ProjectElement.MemberEvent;
            }
            set
            {
                ProjectElement.MemberEvent = value;
            }
        }
    }
}


