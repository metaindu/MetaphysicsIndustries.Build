using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IfStatementInfoManager : StatementContainerStatementInfoManager<IfStatement>
        , ICollectionContainer<Statement, IfStatementInfoManager.ElseStatementsDummyType>
    {
        public IfStatementInfoManager()
            : base(new IfStatement())
        {
        }

        protected override void InternalInitSections(ZirconiaElement<IfStatement> elem)
        {
            base.InternalInitSections(elem);

            elem.Sections.Add(new ElseStatementElementSection(new CollectionValueManager<Statement, ElseStatementsDummyType>(this)));
        }

        public class ElseStatementsDummyType { }

        public override string Header
        {
            get { return "If Statement"; }
        }

        #region ICollectionContainer<Statement,ElseStatementsDummyType> Members

        ICollection<Statement> ICollectionContainer<Statement, IfStatementInfoManager.ElseStatementsDummyType>.Collection
        {
            get { return ProjectElement.Else.Statements; }
        }

        #endregion
    }
}
