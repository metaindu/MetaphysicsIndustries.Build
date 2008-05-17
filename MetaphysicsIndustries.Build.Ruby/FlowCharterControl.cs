using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;
using MetaphysicsIndustries.Collections;
using System.Drawing.Drawing2D;
using MetaphysicsIndustries.Build;

namespace MetaphysicsIndustries.Build.Ruby
{
    public partial class FlowCharterControl : CrystallineControl
    {
        public FlowCharterControl()
        {
            InitializeComponent();
        }

        ////private bool _showDebugInfo = false;
        ////public override bool ShowDebugInfo
        ////{
        ////    get
        ////    {
        ////        return _showDebugInfo;
        ////    }
        ////}

        //StartElement _start;
        //public StartElement Start
        //{
        //    get { return _start; }
        //    protected set { _start = value; }
        //}

        //EndElement _end;
        //public EndElement End
        //{
        //    get { return _end; }
        //    protected set { _end = value; }
        //}

        //MethodInfoElement _methodInfo;
        //public MethodInfoElement MethodInfo
        //{
        //    get { return _methodInfo; }
        //    protected set { _methodInfo = value; }
        //}

        //List<ParameterElement> _parameters = new List<ParameterElement>();
        //List<LocalVarElement> _localVars = new List<LocalVarElement>();

        //Terminal _connectingTerminal = null;
        //Pen _connectionPen = new Pen(Color.Gold, 2);
        //Pen _connectionPen2 = new Pen(Color.Gold, 2);
        //RubyElement _connectionSelection = null;
        //protected PointF GetConnectionPoint()
        //{
        //    return _connectingTerminal.ParentElement.GetOutboundConnectionPoint(_connectingTerminal.Path);
        //}

        //ToolStripMenuItem _addVariableItem;
        //ToolStripMenuItem _addParameterItem;
        //ToolStripMenuItem _addConditionalItem;
        //ToolStripMenuItem _addActionItem;
        //ToolStripMenuItem _addForLoopItem;
        //ToolStripMenuItem _addWhileLoopItem;
        //ToolStripMenuItem _addForeachLoopItem;
        //ToolStripMenuItem _addReturnItem;
        //ToolStripMenuItem _addBreakItem;
        //ToolStripMenuItem _addContinueItem;
        ////ToolStripMenuItem _addItem;
        //ToolStripMenuItem _connectItem;
        //ToolStripMenuItem _cleanupItem;
        //ToolStripMenuItem _generateItem;
        //ToolStripMenuItem _deleteItem;

        //protected override void SetupContextMenuItems()
        //{
        //    ContextMenuStrip menu = ContextMenuStrip;
        //    ToolStripMenuItem menu2 = new ToolStripMenuItem("Add");
        //    ToolStripMenuItem item;

        //    menu.Items.Clear();

        //    menu.Items.Add(menu2);

        //    item = new ToolStripMenuItem("Variable");
        //    item.Click += new EventHandler(AddVariableItem_Click);
        //    _addVariableItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Parameter");
        //    item.Click += new EventHandler(AddParameterItem_Click);
        //    _addParameterItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Conditional");
        //    item.Click += new EventHandler(AddElement<ConditionalElement>);
        //    _addConditionalItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Action");
        //    item.Click += new EventHandler(AddElement<ActionElement>);
        //    _addActionItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("For Loop");
        //    item.Click += new EventHandler(AddElement<ForLoopElement>);
        //    _addForLoopItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("While Loop");
        //    item.Click += new EventHandler(AddElement<WhileLoopElement>);
        //    _addWhileLoopItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Foreach Loop");
        //    item.Click += new EventHandler(AddForeachLoopItem_Click);
        //    _addForeachLoopItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Return");
        //    item.Click += new EventHandler(AddElement<ReturnElement>);
        //    _addReturnItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Break");
        //    item.Click += new EventHandler(AddElement<BreakElement>);
        //    _addBreakItem = item;
        //    menu2.DropDownItems.Add(item);

        //    item = new ToolStripMenuItem("Continue");
        //    item.Click += new EventHandler(AddElement<ContinueElement>);
        //    _addContinueItem = item;
        //    menu2.DropDownItems.Add(item);

        //    menu.Items.Add(new ToolStripSeparator());

        //    item = new ToolStripMenuItem("Connect");
        //    item.Click += new EventHandler(ConnectItem_Click);
        //    _connectItem = item;
        //    menu.Items.Add(item);

        //    menu.Items.Add(new ToolStripSeparator());

        //    item = new ToolStripMenuItem("Clean Up");
        //    item.Click += new EventHandler(CleanUpItem_Click);
        //    _cleanupItem = item;
        //    menu.Items.Add(item);

        //    item = new ToolStripMenuItem("Generate Code");
        //    item.Click += new EventHandler(GenerateItem_Click);
        //    _generateItem = item;
        //    menu.Items.Add(item);

        //    menu.Items.Add(new ToolStripSeparator());

        //    item = new ToolStripMenuItem("Delete");
        //    item.Click += new EventHandler(DeleteItem_Click2);
        //    item.Enabled = false;
        //    _deleteItem = item;
        //    menu.Items.Add(item);
        //}

        //void AddForeachLoopItem_Click(object sender, EventArgs e)
        //{
        //    ForeachLoopElement element = AddElement<ForeachLoopElement>();

        //    //if (_localVars.Count > 0)
        //    //{
        //    //    element.LocalVar = _localVars[0].LocalVar;
        //    //}
        //    //else if (_parameters.Count > 0)
        //    //{
        //    //    element.Variable = _parameters[0].Parameter;
        //    //}
        //}

        //void CleanUpItem_Click(object sender, EventArgs e)
        //{
        //    //throw new Exception("The method or operation is not implemented.");
        //}

        //void ConnectItem_Click(object sender, EventArgs e)
        //{
        //    PointF docSpace = LastRightClickInDocument;

        //    Set<Element> elementsAtPoint = GetElementsAtPoint(docSpace);

        //    _connectingTerminal = null;
        //    foreach (RubyElement element in elementsAtPoint)
        //    {
        //        _connectingTerminal = element.GetTerminalAtPoint(docSpace);
        //        if (_connectingTerminal != null)
        //        {
        //            if (_connectingTerminal.Path == null)
        //            {
        //                RubyPath path = (RubyPath)CreatePath();
        //                AddPath(path);
        //                _connectingTerminal.Path = path;
        //            }
        //            break;
        //        }
        //    }

        //    Invalidate();
        //}

        //protected override Path CreatePath()
        //{
        //    return new RubyPath();
        //}

        //void GenerateItem_Click(object sender, EventArgs e)
        //{
        //    Set<VerificationError> errors = new Set<VerificationError>();
        //    Dictionary<ConditionalElement, RubyElement> endPoints = new Dictionary<ConditionalElement, RubyElement>();

        //    VerifyFlowChart(errors, endPoints);

        //    if (errors.Count > 0)
        //    {
        //        StringBuilder sb = new StringBuilder();

        //        sb.Append("There are errors in the flow chart:\r\n");
        //        foreach (VerificationError error in errors)
        //        {
        //            sb.Append("\t");
        //            sb.Append(error.Element.ToString());
        //            sb.Append(": ");
        //            sb.Append(error.Message);
        //            sb.Append("\r\n");
        //        }

        //        MessageBox.Show(this, sb.ToString(), "Verification Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    else
        //    {
        //        //MethodInfo.Class.IsPartial = true;

        //        Method method = MethodInfo.Method;

        //        method.Parameters.Clear();
        //        method.LocalVars.Clear();
        //        method.Statements.Clear();

        //        foreach (ParameterElement pe in _parameters)
        //        {
        //            method.Parameters.Add(pe.Parameter);
        //        }

        //        foreach (LocalVarElement lve in _localVars)
        //        {
        //            method.LocalVars.Add(lve.LocalVar);
        //        }

        //        LinkedList<Statement> statements = GenerateStatements(endPoints);

        //        method.Statements.AddRange(statements);

        //        CSharpVerifier2 verifier = new CSharpVerifier2();
        //        VerificationReport report = new VerificationReport();

        //        verifier.VerifyMethod(method, report);

        //        if (report.Count > 0)
        //        {
        //            //errors
        //            StringBuilder sb = new StringBuilder();

        //            sb.Append("There are errors in the generated code: \r\n");

        //            foreach (VerificationReportEntry error in report)
        //            {
        //                sb.Append(error.ObjectOfInterest.ToString());
        //                sb.Append(": ");
        //                sb.Append(error.Description);
        //                sb.AppendLine();
        //            }

        //            MessageBox.Show(this, sb.ToString(), "Verification Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //        else
        //        {
        //            CSharpRenderer2 renderer = new CSharpRenderer2();
        //            StringBuilder sb = new StringBuilder();

        //            renderer.RenderMethod(method, sb, string.Empty);

        //            MessageBox.Show(sb.ToString());
        //        }

        //    }
        //}

        //private LinkedList<Statement> GenerateStatements(Dictionary<ConditionalElement,RubyElement> endPoints)
        //{
        //    return RubyElement.GenerateStatements(_start.DefaultTerminal.Next, _end, endPoints);
        //}

        //protected virtual void VerifyFlowChart(Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints)
        //{
        //    RubyElement element = _start;
        //    VerifyElement(element, verificationErrors, endPoints);
        //}

        //private void VerifyElement(RubyElement element, Set<VerificationError> verificationErrors)
        //{
        //    VerifyElement(element, verificationErrors, null, null);
        //}
        //private void VerifyElement(RubyElement element, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints)
        //{
        //    VerifyElement(element, verificationErrors, endPoints, null);
        //}
        //private void VerifyElement(RubyElement element, Set<VerificationError> verificationErrors, RubyElement stopElement)
        //{
        //    VerifyElement(element, verificationErrors, null, stopElement);
        //}
        //private void VerifyElement(RubyElement element, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (endPoints == null)
        //    {
        //        endPoints = new Dictionary<ConditionalElement, RubyElement>();
        //    }

        //    while (element != null && element != stopElement && !(element is EndElement))
        //    {
        //        //foreach (Path p in element.Outbound)
        //        //{
        //        //    if (p.To == null)
        //        //    {
        //        //        verificationErrors.Add(new VerificationError(element, p, "Path doesn't lead to a valid element"));
        //        //    }
        //        //}
        //        foreach (Terminal terminal in element.Terminals)
        //        {
        //            if (terminal.Next == null)
        //            {
        //                verificationErrors.Add(new VerificationError(element, terminal, "Output terminal \"" + terminal.Name + "\"not connected"));
        //            }
        //        }

        //        if (element is ConditionalElement)
        //        {
        //            VerifyConditionalElement(element as ConditionalElement, verificationErrors, endPoints, stopElement);
        //        }
        //        else if (element is ActionElement)
        //        {
        //            VerifyActionElement(element as ActionElement, verificationErrors, endPoints, stopElement);
        //        }
        //        else if (element is LoopElement)
        //        {
        //            VerifyLoopElement(element as LoopElement, verificationErrors, endPoints, stopElement);
        //        }
        //        else if (element is VariableElement)
        //        {
        //            VerifyVariableElement(element as VariableElement, verificationErrors, endPoints, stopElement);
        //        }
        //        else if (element is ControlElement)
        //        {
        //            VerifyControlElement(element as ControlElement, verificationErrors, endPoints, stopElement);
        //        }
        //        else if (element is FinisherElement)
        //        {
        //            VerifyFinisherElement(element as FinisherElement, verificationErrors, endPoints, stopElement);
        //        }
        //        else
        //        {
        //            throw new InvalidOperationException("Unknown element type: " + element.ToString());
        //        }

        //        if (element.DefaultTerminal.Next != null &&
        //            element.TerminalCount > 0)
        //        {
        //            element = element.DefaultTerminal.Next;
        //        }
        //        else
        //        {
        //            element = null;
        //        }
        //    }
        //}

        //private void VerifyFinisherElement(FinisherElement finisherElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement, RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (finisherElement is LoopFinisherElement)
        //    {
        //        VerifyLoopFinisherElement(finisherElement as LoopFinisherElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else if (finisherElement is ReturnElement)
        //    {
        //        VerifyReturnElement(finisherElement as ReturnElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown FinisherElement: " + finisherElement.ToString());
        //    }
        //}

        //private void VerifyReturnElement(ReturnElement returnElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement, RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyLoopFinisherElement(LoopFinisherElement loopFinisherElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement, RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (loopFinisherElement is BreakElement)
        //    {
        //        VerifyBreakElement(loopFinisherElement as BreakElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else if (loopFinisherElement is ContinueElement)
        //    {
        //        VerifyContinueElement(loopFinisherElement as ContinueElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown LoopFinisherElement: " + loopFinisherElement.ToString());
        //    }
        //}

        //private void VerifyBreakElement(BreakElement breakElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement, RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyContinueElement(ContinueElement continueElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement, RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyControlElement(ControlElement controlElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (controlElement is StartElement)
        //    {
        //        VerifyStartElement(controlElement as StartElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else if (controlElement is EndElement)
        //    {
        //        VerifyEndElement(controlElement as EndElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown ControlElement: " + controlElement.ToString());
        //    }
        //}

        //private void VerifyEndElement(EndElement endElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyStartElement(StartElement startElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyVariableElement(VariableElement variableElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (variableElement is LocalVarElement)
        //    {
        //        VerifyLocalVarElement(variableElement as LocalVarElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else if (variableElement is ParameterElement)
        //    {
        //        VerifyParameterElement(variableElement as ParameterElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown VariableElement: " + variableElement.ToString());
        //    }
        //}

        //private void VerifyParameterElement(ParameterElement parameterElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    throw new Exception("The method or operation is not implemented.");
        //}

        //private void VerifyLocalVarElement(LocalVarElement localVarElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    throw new Exception("The method or operation is not implemented.");
        //}

        //private void VerifyLoopElement(LoopElement loopElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (loopElement is ForLoopElement)
        //    {
        //        VerifyForLoopElement(loopElement as ForLoopElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else if (loopElement is WhileLoopElement)
        //    {
        //        VerifyWhileLoopElement(loopElement as WhileLoopElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else if (loopElement is ForeachLoopElement)
        //    {
        //        VerifyForeachLoopElement(loopElement as ForeachLoopElement, verificationErrors, endPoints, stopElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown LoopElement: " + loopElement.ToString());
        //    }

        //    if (loopElement.CodeTerminal.Next != null)
        //    {
        //        VerifyElement(loopElement.CodeTerminal.Next, verificationErrors, endPoints);
        //    }
        //}

        //private void VerifyForeachLoopElement(ForeachLoopElement foreachLoopElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement, RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyWhileLoopElement(WhileLoopElement whileLoopElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyForLoopElement(ForLoopElement forLoopElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyActionElement(ActionElement actionElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //}

        //private void VerifyConditionalElement(ConditionalElement conditionalElement, Set<VerificationError> verificationErrors, Dictionary<ConditionalElement,RubyElement> endPoints, RubyElement stopElement)
        //{
        //    if (conditionalElement.LeftVariable == null)
        //    {
        //        verificationErrors.Add(new VerificationError(conditionalElement, null, "Left variable is null"));
        //    }
        //    if (conditionalElement.ConditionType != ConditionType.None)
        //    {
        //        if (conditionalElement.RightIsVariable)
        //        {
        //            if (conditionalElement.RightVariable == null)
        //            {
        //                verificationErrors.Add(new VerificationError(conditionalElement, null, "Right variable is null"));
        //            }
        //        }
        //        else
        //        {
        //            if (string.IsNullOrEmpty(conditionalElement.Value))
        //            {
        //                verificationErrors.Add(new VerificationError(conditionalElement, null, "Text field is empty"));
        //            }
        //        }
        //    }

        //    if (conditionalElement.TrueTerminal.Next != null &&
        //        conditionalElement.FalseTerminal.Next != null)
        //    {
        //        RubyElement end = CalcCommonEndPoint(conditionalElement, endPoints);

        //        VerifyElement(conditionalElement.FalseTerminal.Next, verificationErrors, endPoints, end);
        //    }
        //}

        //void DeleteItem_Click2(object sender, EventArgs e)
        //{
        //    Element[] sel = new Element[SelectionElement.Count];
        //    SelectionElement.CopyTo(sel, 0);

        //    foreach (Element element in sel)
        //    {
        //        if (element != _start && element != _end)
        //        {
        //            Path[] paths;

        //            paths = new Path[element.Inbound.Count];
        //            element.Inbound.CopyTo(paths, 0);
        //            foreach (Path p in paths)
        //            {
        //                p.To = null;
        //                if (p.From == null)
        //                {
        //                    RemovePath(p);
        //                }
        //                else
        //                {
        //                    RoutePath(p);
        //                }
        //            }

        //            paths = new Path[element.Outbound.Count];
        //            element.Outbound.CopyTo(paths, 0);
        //            foreach (Path p in paths)
        //            {
        //                //if (p.To == null)
        //                //{
        //                    RemovePath(p);
        //                //}
        //            }

        //            RemoveElement(element);
        //        }
        //    }
        //}

        //void AddVariableItem_Click(object sender, EventArgs e)
        //{
        //    RubyElement element = AddElement<LocalVarElement>();
        //    (element as LocalVarElement).LocalVar.Name += _localVars.Count.ToString();
        //}

        //private void AddElement<T>(object sender, EventArgs e) where T : RubyElement, new()
        //{
        //    AddElement<T>();
        //}

        //private T AddElement<T>() where T : RubyElement, new()
        //{
        //    PointF docSpace = LastRightClickInDocument;

        //    T t = new T();
        //    t.Location = docSpace;

        //    AddElement(t);

        //    return t;
        //}

        //public override void AddElement(Element elementToAdd)
        //{
        //    if (elementToAdd is VariableElement)
        //    {
        //        AddVariable(elementToAdd as VariableElement);
        //    }

        //    base.AddElement(elementToAdd);
        //}

        //public void AddVariables(IEnumerable<RubyElement> elements)
        //{
        //    foreach (RubyElement element in elements)
        //    {
        //        if (element is VariableElement)
        //        {
        //            AddVariable(element as VariableElement);
        //        }
        //    }
        //}

        //public void AddVariable(VariableElement elementToAdd)
        //{
        //    if (elementToAdd is LocalVarElement)
        //    {
        //        _localVars.Add(elementToAdd as LocalVarElement);
        //    }
        //    else if (elementToAdd is ParameterElement)
        //    {
        //        _parameters.Add(elementToAdd as ParameterElement);
        //    }

        //}

        //public override void RemoveElement(Element elementToRemove)
        //{
        //    if (elementToRemove is LocalVarElement)
        //    {
        //        _localVars.Remove(elementToRemove as LocalVarElement);
        //    }
        //    else if (elementToRemove is ParameterElement)
        //    {
        //        _parameters.Remove(elementToRemove as ParameterElement);
        //    }

        //    base.RemoveElement(elementToRemove);
        //}

        //void AddParameterItem_Click(object sender, EventArgs e)
        //{
        //    RubyElement element;

        //    element = AddElement<ParameterElement>();
        //    (element as ParameterElement).Parameter.Name += _parameters.Count.ToString();
        //}

        //protected override void UpdateContextMenuItems()
        //{
        //    UpdateDeleteItem();
        //    UpdateConnectItem();
        //}

        //private void UpdateConnectItem()
        //{
        //    PointF docSpace = LastRightClickInDocument;

        //    Set<Element> elementsAtPoint = GetElementsAtPoint(docSpace);

        //    _connectItem.Enabled = false;

        //    foreach (RubyElement element in elementsAtPoint)
        //    {
        //        if (!(element is VariableElement))
        //        {
        //            Terminal terminal = element.GetTerminalAtPoint(docSpace);
        //            if (terminal != null)
        //            {
        //                _connectItem.Enabled = true;
        //                break;
        //            }
        //        }
        //    }
        //}

        //private void UpdateDeleteItem()
        //{
        //    bool enable = false;

        //    if (SelectionElement.Count > 0)
        //    {
        //        if (SelectionElement.Count == 1)
        //        {
        //            if (SelectionElement.Contains(_start) ||
        //                SelectionElement.Contains(_end))
        //            {
        //                enable = false;
        //            }
        //            else
        //            {
        //                enable = true;
        //            }
        //        }
        //        else if (SelectionElement.Count == 2)
        //        {
        //            if (SelectionElement.Contains(_start) &&
        //                SelectionElement.Contains(_end))
        //            {
        //                enable = false;
        //            }
        //            else
        //            {
        //                enable = true;
        //            }
        //        }
        //        else
        //        {
        //            enable = true;
        //        }
        //    }
        //    else
        //    {
        //        enable = false;
        //    }

        //    _deleteItem.Enabled = enable;
        //}

        //private void FlowCharterControl_Load(object sender, EventArgs e)
        //{
        //    Reset(new StartElement(), new EndElement(), new MethodInfoElement());

        //    SizeF docSize;
        //    Point pt = new Point(ClientSize.Width, ClientSize.Height);
        //    docSize = new SizeF(DocumentSpaceFromClientSpace(pt));

        //    Start.Location = new PointF(docSize.Width / 2, 50);
        //    End.Location = new PointF(Start.Left, docSize.Height - 50);
        //    MethodInfo.Location = new PointF(25, 25);

        //    _connectionPen.DashStyle = DashStyle.Dash;

        //    ShowPathJoints = false;
        //}

        //public void Reset(StartElement start, EndElement end, MethodInfoElement methodInfo)
        //{
        //    Elements.Clear();
        //    Paths.Clear();

        //    AddElement(start);
        //    AddElement(end);
        //    AddElement(methodInfo);
        //    Start = start;
        //    End = end;
        //    MethodInfo = methodInfo;
        //}

        //protected override void ProcessMouseDown(MouseEventArgs e)
        //{
        //    if (_connectingTerminal != null)
        //    {
        //    }
        //    else
        //    {
        //        base.ProcessMouseDown(e);
        //    }
        //}

        //protected override void ProcessMouseMove(MouseEventArgs e)
        //{
        //    if (_connectingTerminal != null)
        //    {
        //        PointF connectionPoint = GetConnectionPoint();

        //        InvalidateRectFromPointsInDocument(connectionPoint, LastMouseMoveInDocument);
        //        InvalidateRectFromPointsInDocument(connectionPoint, DocumentSpaceFromClientSpace(e.Location));

        //        InvalidateConnectionSelection();

        //        _connectionSelection = null;
        //        Set<Element> elementsUnderCursor = GetElementsAtPoint(DocumentSpaceFromClientSpace(e.Location));
        //        if (elementsUnderCursor != null && elementsUnderCursor.Count > 0)
        //        {
        //            foreach (Element element in elementsUnderCursor)
        //            {
        //                if (element != _connectingTerminal.ParentElement && !(element is VariableElement))
        //                {
        //                    _connectionSelection = element as RubyElement;
        //                    break;
        //                }
        //            }
        //        }

        //        InvalidateConnectionSelection();
        //    }

        //    base.ProcessMouseMove(e);
        //}

        //protected override void ProcessMouseDoubleClick(MouseEventArgs e)
        //{
        //    if (SelectionElement.Count == 1)
        //    {
        //        DoubleClickElement(SelectionElement.GetFirst() as RubyElement);
        //    }

        //    base.ProcessMouseDoubleClick(e);
        //}

        //private void DoubleClickElement(RubyElement flowChartElement)
        //{
        //    Rectangle rect = ClientSpaceFromDocumentSpace(flowChartElement.Rect);

        //    if (flowChartElement is ConditionalElement)
        //    {
        //        DoubleClickConditionalElement(flowChartElement as ConditionalElement);
        //    }
        //    else if (flowChartElement is ActionElement)
        //    {
        //        DoubleClickActionElement(flowChartElement as ActionElement);
        //    }
        //    else if (flowChartElement is VariableElement)
        //    {
        //        DoubleClickVariableElement(flowChartElement as VariableElement);
        //    }
        //    else if (flowChartElement is LoopElement)
        //    {
        //        DoubleClickLoopElement(flowChartElement as LoopElement);
        //    }
        //    else if (flowChartElement is ControlElement)
        //    {
        //    }
        //    else if (flowChartElement is FinisherElement)
        //    {
        //    }
        //    else if (flowChartElement is MethodInfoElement)
        //    {
        //        DoubleClickMethodInfoElement(flowChartElement as MethodInfoElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown element: " + flowChartElement.ToString());
        //    }

        //    Invalidate(rect);
        //    InvalidateRectFromElement(flowChartElement);
        //}

        //private void DoubleClickConditionalElement(ConditionalElement conditionalElement)
        //{
        //    List<VariableElement> variables = new List<VariableElement>();

        //    variables.AddRange(_localVars.ToArray());
        //    variables.AddRange(_parameters.ToArray());

        //    (new ConditionalForm(conditionalElement, variables)).ShowDialog(this);
        //}

        //private void DoubleClickMethodInfoElement(MethodInfoElement methodInfoElement)
        //{
        //    (new MethodInfoForm(methodInfoElement)).ShowDialog(this);
        //}

        //private void DoubleClickLoopElement(LoopElement loopElement)
        //{
        //    if (loopElement is ForLoopElement)
        //    {
        //        DoubleClickForLoopElement(loopElement as ForLoopElement);
        //    }
        //    else if (loopElement is WhileLoopElement)
        //    {
        //        DoubleClickWhileLoopElement(loopElement as WhileLoopElement);
        //    }
        //    else if (loopElement is ForeachLoopElement)
        //    {
        //        DoubleClickForeachLoopElement(loopElement as ForeachLoopElement);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("Unknown LoopElement: " + loopElement.ToString());
        //    }
        //}

        //private void DoubleClickForeachLoopElement(ForeachLoopElement foreachLoopElement)
        //{
        //    (new ForeachLoopForm(foreachLoopElement, _localVars, _parameters)).ShowDialog(this);
        //}

        //private void DoubleClickWhileLoopElement(WhileLoopElement whileLoopElement)
        //{
        //    List<VariableElement> variables = new List<VariableElement>();

        //    variables.AddRange(_localVars.ToArray());
        //    variables.AddRange(_parameters.ToArray());

        //    (new WhileLoopForm(whileLoopElement, variables)).ShowDialog(this);
        //}

        //private void DoubleClickForLoopElement(ForLoopElement forLoopElement)
        //{
        //    List<VariableElement> variables = new List<VariableElement>();

        //    variables.AddRange(_localVars.ToArray());
        //    variables.AddRange(_parameters.ToArray());

        //    (new ForLoopForm(forLoopElement, variables)).ShowDialog(this);
        //}

        //private void DoubleClickActionElement(ActionElement actionElement)
        //{
        //    (new ActionForm(actionElement)).ShowDialog(this);
        //}

        //private void DoubleClickVariableElement(VariableElement variableElement)
        //{
        //    (new VariableForm(variableElement)).ShowDialog(this);
        //}

        //protected void InvalidateConnectionSelection()
        //{
        //    Rectangle rect2;

        //    if (_connectionSelection != null)
        //    {
        //        rect2 = ClientSpaceFromDocumentSpace(_connectionSelection.Rect);
        //        rect2.Inflate(2, 2);
        //        Invalidate(rect2);
        //    }
        //}

        //protected override void ProcessMouseUp(MouseEventArgs e)
        //{
        //    if (_connectingTerminal != null)
        //    {
        //        PointF connectionPoint = GetConnectionPoint();

        //        InvalidateRectFromPointsInDocument(connectionPoint, DocumentSpaceFromClientSpace(e.Location));
        //        InvalidateRectFromPointsInDocument(connectionPoint, LastMouseMoveInDocument);

        //        InvalidateConnectionSelection();

        //        InvalidateRectFromElement(_connectingTerminal.ParentElement);

        //        if (_connectionSelection != null)
        //        {
        //            _connectingTerminal.Path.To = _connectionSelection;
        //            RoutePath(_connectingTerminal.Path);
        //        }
        //        else
        //        {
        //        }

        //        _connectingTerminal = null;
        //        _connectionSelection = null;
        //    }
        //    else
        //    {
        //        base.ProcessMouseUp(e);
        //    }
        //}


        //protected override void ProcessPaint(PaintEventArgs e)
        //{
        //    if (_connectingTerminal != null)
        //    {
        //        PointF connectionPoint = _connectingTerminal.ParentElement.GetOutboundConnectionPoint(_connectingTerminal.Path);

        //        connectionPoint = ClientSpaceFromDocumentSpace(connectionPoint);

        //        PointF cursor = PointToClient(MousePosition);

        //        e.Graphics.DrawLine(_connectionPen, connectionPoint, cursor);
        //    }

        //    base.ProcessPaint(e);
        //}

        //protected override Pen ChoosePenForElement(Element element)
        //{
        //    if (element == _connectionSelection)
        //    {
        //        return _connectionPen2;
        //    }
        //    else if (_connectingTerminal != null && 
        //            element == _connectingTerminal.ParentElement)
        //    {
        //        return _connectionPen2;
        //    }

        //    return base.ChoosePenForElement(element);
        //}

        //protected override void InternalRoutePath(Path path)
        //{
        //    float spacing = 20;

        //    InvalidateRectFromPath(path);

        //    if (path.To == null && path.From == null)
        //    {
        //        path.PathJoints.Clear();
        //    }
        //    else if (path.To == null)
        //    {
        //        path.PathJoints.Clear();
        //    }
        //    else if (path.From == null)
        //    {
        //        path.PathJoints.Clear();
        //    }
        //    else
        //    {
        //        PointF fromConnection = path.From.GetOutboundConnectionPoint(path);
        //        PointF toConnection = path.To.GetInboundConnectionPoint(path);

        //        PointF routePoint;

        //        PointF arrowCommon = toConnection - new SizeF(0, spacing);

        //        List<PointF> pathJoints = new List<PointF>();

        //        pathJoints.Add(fromConnection);

        //        if ((path.From is ConditionalElement && 
        //            (path.From as ConditionalElement).DefaultTerminal.Path != path)
        //            ||
        //            (path.From is LoopElement &&
        //            (path.From as LoopElement).CodeTerminal.Path == path))
        //        {
        //            if (path.From is ConditionalElement &&
        //                (path.From as ConditionalElement).FalseTerminal.Path == path)
        //            {
        //                //left
        //                if (toConnection.X <= fromConnection.X - spacing)
        //                {
        //                    routePoint = new PointF(toConnection.X, fromConnection.Y);
        //                }
        //                else
        //                {
        //                    routePoint = fromConnection - new SizeF(spacing, 0);
        //                }
        //            }
        //            else
        //            {
        //                //right
        //                if (toConnection.X >= fromConnection.X + spacing)
        //                {
        //                    routePoint = new PointF(toConnection.X, fromConnection.Y);
        //                }
        //                else
        //                {
        //                    routePoint = fromConnection + new SizeF(spacing, 0);
        //                }
        //            }

        //            pathJoints.Add(routePoint);
        //        }
        //        else
        //        {
        //            //down
        //            routePoint = fromConnection;
        //        }

        //        PointF bend = new PointF(routePoint.X, arrowCommon.Y);

        //        if (bend.X != arrowCommon.X)
        //        {
        //            pathJoints.Add(bend);
        //            pathJoints.Add(arrowCommon);
        //        }
        //        pathJoints.Add(toConnection);

        //        path.PathJoints.Clear();
        //        foreach (PointF pt in pathJoints)
        //        {
        //            path.PathJoints.Add(new PathJoint(pt));
        //        }

        //        InvalidateRectFromPath(path);
        //    }

        //    //base.RoutePath(path);
        //}

        //protected RubyElement CalcCommonEndPoint(ConditionalElement cond, Dictionary<ConditionalElement, RubyElement> endPointsFromConditionals)
        //{
        //    if (endPointsFromConditionals.ContainsKey(cond))
        //    {
        //        return endPointsFromConditionals[cond];
        //    }

        //    Set<RubyElement> elements = new Set<RubyElement>();
        //    RubyElement left = null;
        //    RubyElement right = null;
        //    RubyElement ret = null;

        //    left = cond.FalseTerminal.Next;
        //    right = cond.TrueTerminal.Next;

        //    while (left != null && right != null)
        //    {
        //        if (elements.Contains(left))
        //        {
        //            ret = left;
        //            break;
        //        }
        //        elements.Add(left);

        //        if (elements.Contains(right))
        //        {
        //            ret = right;
        //            break;
        //        }
        //        elements.Add(right);

        //        if (left is ConditionalElement)
        //        {
        //            left = CalcCommonEndPoint(left as ConditionalElement, endPointsFromConditionals);
        //        }
        //        else
        //        {
        //            left = left.DefaultTerminal.Next;
        //        }

        //        if (right is ConditionalElement)
        //        {
        //            right = CalcCommonEndPoint(right as ConditionalElement, endPointsFromConditionals);
        //        }
        //        else
        //        {
        //            right = right.DefaultTerminal.Next;
        //        }
        //    }

        //    if (ret == null)
        //    {
        //        ret = _end;
        //    }

        //    endPointsFromConditionals.Add(cond, ret);
        //    return ret;
        //}
    }
}

