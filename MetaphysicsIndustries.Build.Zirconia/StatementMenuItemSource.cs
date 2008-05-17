using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StatementMenuItemSource : MenuItemSource<Statement>
    {
        public override MenuItem[] GetMenuItems(IConnectionManager connectionManager)
            //IValueManager<Statement> valueManager)
        {

            List<MenuItem> list = new List<MenuItem>();
            list.Add(new ElementMenuItem<Statement, DoWhileStatement, DoWhileStatementInfoManager>("DoWhileStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, ExpressionStatement, ExpressionStatementInfoManager>("ExpressionStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, ForeachStatement, ForeachStatementInfoManager>("ForeachStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, ForStatement, ForStatementInfoManager>("ForStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, IfStatement, IfStatementInfoManager>("IfStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, NopStatement, NopStatementInfoManager>("NopStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, WhileStatement, WhileStatementInfoManager>("WhileStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, ReturnStatement, ReturnStatementInfoManager>("ReturnStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, BreakStatement, BreakStatementInfoManager>("BreakStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, ContinueStatement, ContinueStatementInfoManager>("ContinueStatement", connectionManager));
            list.Add(new ElementMenuItem<Statement, StatementList, StatementListInfoManager>("StatementList", connectionManager));
            list.Add(new FlowchartElementMenuItem("Flowchart", connectionManager));
            return list.ToArray();
        }
    }
}
