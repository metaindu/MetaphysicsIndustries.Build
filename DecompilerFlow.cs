using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class DecompilerFlow
    {
        public DecompilerFlow()
        {
            _targets = new DecompilerFlowDecompilerFlowNeighborTargetsCollection(this);
            _sources = new DecompilerFlowDecompilerFlowNeighborSourcesCollection(this);
        }

        public IlStatement IlStatement;

        private DecompilerFlowDecompilerFlowNeighborTargetsCollection _targets;
        public DecompilerFlowDecompilerFlowNeighborTargetsCollection Targets
        {
            get { return _targets; }
        }

        private DecompilerFlowDecompilerFlowNeighborSourcesCollection _sources;
        public DecompilerFlowDecompilerFlowNeighborSourcesCollection Sources
        {
            get { return _sources; }
        }

        private DecompilerFlow _next;
        public DecompilerFlow Next
        {
            get { return _next; }
            set
            {
                if (value != _next)
                {
                    if (_next != null)
                    {
                        _next.Previous = null;
                    }

                    _next = value;

                    if (_next != null)
                    {
                        _next.Previous = this;
                    }
                }
            }
        }

        private DecompilerFlow _previous;
        public DecompilerFlow Previous
        {
            get { return _previous; }
            set
            {
                if (value != _previous)
                {
                    if (_previous != null)
                    {
                        _previous.Next = null;
                    }

                    _previous = value;

                    if (_previous != null)
                    {
                        _previous.Next = this;
                    }
                }
            }
        }

        public virtual string Label
        {
            get
            {
                if (IlStatement == null) { return "null"; }

                return string.Format("{0}\r\n{1}/{2}", IlStatement.AssemblerName, IlStatement.StackItemsPopped, IlStatement.StackItemsPushed);
            }
        }
    }



    public class StatementConstruct : DecompilerFlow
    {
        public override string Label
        {
            get { return string.Format("statement ({0})", IlStatements.Count); }
        }

        public List<IlStatement> IlStatements = new List<IlStatement>();
    }

    public class IfConstruct : DecompilerFlow
    {
        public List<IlStatement> Condition = new List<IlStatement>();
        public List<IlStatement> If = new List<IlStatement>();
        public List<IlStatement> Else = new List<IlStatement>();

        public override string Label
        {
            get
            {
                return string.Format("If ({0}, {1}, {2})", Condition.Count, If.Count, Else.Count);
            }
        }
    }

    public class LoopConstruct : DecompilerFlow
    {
        public List<IlStatement> Leadin = new List<IlStatement>();
        public List<IlStatement> Body = new List<IlStatement>();
        public List<IlStatement> Condition = new List<IlStatement>();
        public List<IlStatement> Leadout = new List<IlStatement>();

        public override string Label
        {
            get
            {
                return string.Format("Loop ({0}, {1}, {2}, {3})", Leadin.Count, Body.Count, Condition.Count, Leadout.Count);
            }
        }
    }
}
