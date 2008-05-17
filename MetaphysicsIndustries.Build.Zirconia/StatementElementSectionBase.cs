using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class StatementElementSectionBase : ElementSection<Statement>
        //where TParent : ProjectElement, IStatementContainer//, new()
    {
        public StatementElementSectionBase(ICollectionValueManager<Statement> valueManager)
            : base(valueManager, new StatementMenuItemSource())
        {
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new DoWhileStatementSectionItemAdder(ValueManager));
        //    list.Add(new ExpressionStatementSectionItemAdder(ValueManager));
        //    list.Add(new ForeachStatementSectionItemAdder(ValueManager));
        //    list.Add(new ForStatementSectionItemAdder(ValueManager));
        //    list.Add(new IfStatementSectionItemAdder(ValueManager));
        //    list.Add(new NopStatementSectionItemAdder(ValueManager));
        //    list.Add(new WhileStatementSectionItemAdder(ValueManager));
        //    list.Add(new ReturnStatementSectionItemAdder(ValueManager));
        //    list.Add(new BreakStatementSectionItemAdder(ValueManager));
        //    list.Add(new ContinueStatementSectionItemAdder(ValueManager));
        //    list.Add(new StatementListSectionItemAdder(ValueManager));
        //    list.Add(new FlowchartStatementSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
