using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IfStatementElement : StatementContainerStatementElement<IfStatement>
        , ICollectionContainer<Statement, IfStatementElement.ElseStatementsDummyType>
    {
        public IfStatementElement()
            : this(new IfStatement())
        {
        }

        public IfStatementElement(IfStatement projectElement)
            : base(projectElement)
        {
            //Sections.Add(new StatementElementSection<IfStatement>());
            Sections.Add(new ElseStatementElementSection(new CollectionValueManager<Statement, ElseStatementsDummyType>(this)));

        }

        public class ElseStatementsDummyType { }

        public override string Header
        {
            get { return "If Statement"; }
        }

        #region ICollectionContainer<Statement,ElseStatementsDummyType> Members

        ICollection<Statement> ICollectionContainer<Statement, IfStatementElement.ElseStatementsDummyType>.Collection
        {
            get { return ProjectElement.Else.Statements; }
        }

        #endregion
    }
}
