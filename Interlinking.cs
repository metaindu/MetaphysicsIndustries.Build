
/*****************************************************************************
 *                                                                           *
 *  Interlinking.cs                                                          *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that describes a regular, predictable way in which classes       *
 *    interact with each other.                                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class Interlinking : ProjectElement
	{
		public Interlinking()
		{
            GenerateCollectionClass();
            GenerateParentItems();
            GenerateChildItems();
		}

        public override void Dispose()
        {
            SetParentProject(null);
            //Ordered = false; ?
            ParentClass = null;
            ChildClass = null;

            base.Dispose();
        }

        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }


        private Project _parentProject;
        public override Project ParentProject
        {
            get
            {
                return _parentProject;
            }
            //set
            //{
            //    SetParentProject(value);
            //}
        }

        public void SetParentProject(Project value)
        {
            if (ParentProject != value)
            {
                if (ParentProject != null)
                {
                    ParentProject.Interlinkings.Remove(this);
                }

                _parentProject = value;

                if (ParentProject != null)
                {
                    ParentProject.Interlinkings.Add(this);
                }
            }
        }

        private Class _parentClass;
        public Class ParentClass
        {
            get { return _parentClass; }
            set
            {
                if (_parentClass != value)
                {
                    OnParentClassChanging(new EventArgs());

                    _parentClass = value;

                    OnParentClassChanged(new EventArgs());
                }
            }
        }

        private void OnParentClassChanged(EventArgs e)
        {
            if (ParentClass != null)
            {
                AttachParentItems();
                RenameChildItems();
            }

            UpdateCollectionClassForParentClass();
        }

        private void RenameChildItems()
        {
            //rename child field
            FieldInChildClass.Name = "_parent" + ParentClass.Name;

            //rename child property
            PropertyInChildClass.Name = "Parent" + ParentClass.Name;
        }

        private void AttachParentItems()
        {
            //attach collection class to parent's namespace
            CollectionClass.ParentNamespace = ParentClass.ParentNamespace;

            //attach parent field
            FieldInParentClass.ParentType = ParentClass;

            //attach parent property
            PropertyInParentClass.ParentType = ParentClass;

            //attach parent constructor statement
            Constructor cc = null;
            foreach (Constructor c in ParentClass.Constructors)
            {
                if (c.Parameters.Count < 1)
                {
                    cc = c;
                    break;
                }
            }
            if (cc == null)
            {
                cc = new Constructor();
                ParentClass.Constructors.Add(cc);
            }
            cc.Statements.Insert(0, ParentConstructorStatements);

            //attach parent disposer statement
            Method disposer = ParentClass.GenerateDisposer();
            disposer.Statements.Insert(0, ParentDisposerStatements);
        }

        protected virtual void OnParentClassChanging(EventArgs e)
        {
            if (ParentClass != null)
            {
                DetachParentItems();
            }
        }

        private void DetachParentItems()
        {
            //detach collection class from namespace
            CollectionClass.ParentNamespace = null;

            //detach field
            FieldInParentClass.ParentType = null;

            //detach property
            PropertyInParentClass.ParentType = null;

            //detach constructor statement
            ParentConstructorStatements.ParentStatementContainer.Statements.Remove(ParentConstructorStatements);

            //detach disposer statement
            ParentDisposerStatements.ParentStatementContainer.Statements.Remove(ParentDisposerStatements);
        }

        private Class _childClass;
        public Class ChildClass
        {
            get { return _childClass; }
            set
            {
                if (_childClass != value)
                {
                    OnChildClassChanging(new EventArgs());

                    _childClass = value;

                    OnChildClassChanged(new EventArgs());
                }
            }
        }

        protected virtual void OnChildClassChanging(EventArgs e)
        {
            if (ChildClass != null)
            {
                DetachChildItems();
            }
        }

        private void DetachChildItems()
        {
            //detach child field
            FieldInChildClass.ParentType = null;

            //detach child property
            PropertyInChildClass.ParentType = null;

            //detach child disposer statement
            ChildDisposerStatements.ParentStatementContainer.Statements.Remove(ChildDisposerStatements);
        }

        protected virtual void OnChildClassChanged(EventArgs e)
        {
            if (ChildClass != null)
            {
                AttachChildItems();
                RenameParentItems();
            }

            UpdateCollectionClassForChildClass();
        }

        private void RenameParentItems()
        {
            string name = CSharpRenderer.Pluralize(ChildClass.Name);

            //rename parent property according to child class name
            PropertyInParentClass.Name = name;

            //rename parent field according to child class name
            FieldInParentClass.Name = "_" + name[0].ToString().ToLower() + name.Substring(1);
        }

        private void AttachChildItems()
        {
            //attach child field
            FieldInChildClass.ParentType = ChildClass;

            //attach child property
            PropertyInChildClass.ParentType = ChildClass;

            //attach child disposer statement
            Method disposer = ChildClass.GenerateDisposer();
            disposer.Statements.Insert(0, ChildDisposerStatements);
        }

        private bool _ordered;
        public bool Ordered
        {
            get { return _ordered; }
            set
            {
                if (_ordered != value)
                {
                    _ordered = value;

                    OnOrderedChanged(new EventArgs());
                }
            }
        }

        protected virtual void OnOrderedChanged(EventArgs e)
        {
            UpdateCollectionClassForOrdered();
        }

        protected void UpdateCollectionClassForParentClass()
        {
            _collectionParentField.FieldType = ParentClass;
            _collectionConstructor.Parameters[0].Type = ParentClass;

            FieldInChildClass.FieldType = ParentClass;
            PropertyInChildClass.PropertyType = ParentClass;

            UpdateCollectionClassName();
        }

        private void UpdateCollectionClassForChildClass()
        {
            //private Set<Variable> _collectionChildVarRefs = new Set<Variable>();
            //private Set<Variable> _collectionChildVarArrayRefs = new Set<Variable>();
            //private Set<NewExpression> _collectionChildNewExprRefs = new Set<NewExpression>();
            //private Set<NewExpression> _collectionChildNewExprArrayRefs = new Set<NewExpression>();
            //private Constructor _collectionConstructor = new Constructor();
            //private Method _collectionEnumerator = new Method();
            //private Property _collectionIndexer = new Property();

            foreach (Variable var in _collectionChildVarRefs)
            {
                var.Type = ChildClass;
            }
            foreach (Variable var in _collectionChildVarArrayRefs)
            {
                var.Type = ArrayOfType.GetArrayOfType(ChildClass);
            }
            foreach (NewExpression newExpr in _collectionChildNewExprRefs)
            {
            }
            foreach (NewArrayExpression newExpr in _collectionChildNewExprArrayRefs)
            {
            }

            System.Type enuType = typeof(IEnumerator<>);
            _collectionEnumerator.ReturnType = Type.MakeConstructedType(SystemType.GetSystemType(enuType), ChildClass);

            _collectionIndexer.PropertyType = ChildClass;


            UpdateCollectionClassName();

            UpdateCollectionClassForInternalCollectionChange();
        }

        private void UpdateCollectionClassName()
        {
            string name = string.Empty;

            if (ParentClass != null)
            {
                name += ParentClass.Name;
            }
            else
            {
                name += "Unknown";
            }

            if (ChildClass != null)
            {
                name += ChildClass.Name;
            }
            else
            {
                name += "Unknown";
            }

            if (Ordered)
            {
                name += "Ordered";
            }

            name += "ParentChildrenCollection";
            CollectionClass.Name = name;
        }

        private void UpdateCollectionClassForOrdered()
        {
            UpdateCollectionClassName();

            UpdateCollectionClassForInternalCollectionChange();
        }

        private void UpdateCollectionClassForInternalCollectionChange()
        {
            //change all calls to methods on the internal collection


            Build.Type internalCollectionType;
            Interface interfaceType;
            string name = "_set";

            if (ChildClass != null)
            {
                System.Type internalCollectionType2;
                System.Type interfaceType2;

                if (Ordered)
                {
                    //internal collection will be List<ChildClass>
                    internalCollectionType2 = typeof(List<>);
                    interfaceType2 = typeof(IList<>);
                    name = "_list";
                }
                else
                {
                    //internal collection will be Set<ChildClass>
                    internalCollectionType2 = typeof(Set<>);
                    interfaceType2 = typeof(ICollection<>);
                }

                internalCollectionType = Type.MakeConstructedType(SystemType.GetSystemType(internalCollectionType2), ChildClass);
                interfaceType = (Interface)Type.MakeConstructedType(SystemType.GetSystemType(interfaceType2), ChildClass);

                CollectionClass.InheritedInterfaces.Clear();
                CollectionClass.InheritedInterfaces.Add(interfaceType);
                CollectionClass.InheritedInterfaces.Add((Interface)SystemType.GetSystemType(typeof(IDisposable)));

                foreach (Variable var in _collectionChildVarRefs)
                {
                    var.Type = ChildClass;
                }
                foreach (Variable var in _collectionChildVarArrayRefs)
                {
                    var.Type = ArrayOfType.GetArrayOfType(ChildClass);
                }
                foreach (NewExpression newExpr in _collectionChildNewExprRefs)
                {
                    newExpr.Type = internalCollectionType;
                        //ChildClass;
                }
                foreach (NewArrayExpression newArrayExpr in _collectionChildNewExprArrayRefs)
                {
                    newArrayExpr.ElementType = ChildClass;
                }

                _collectionAddCall.MemberMethod = internalCollectionType.FindFirstMethod("Add");
                _collectionClearCall.MemberMethod = internalCollectionType.FindFirstMethod("Clear");
                _collectionContainsCall.MemberMethod = internalCollectionType.FindFirstMethod("Contains");
                _collectionRemoveCall.MemberMethod = internalCollectionType.FindFirstMethod("Remove");
                _collectionCopyToCall.MemberMethod = internalCollectionType.FindFirstMethod("CopyTo");
                _collectionGetEnuCall.MemberMethod = internalCollectionType.FindFirstMethod("GetEnumerator");
                _collectionIndexOfCall.MemberMethod = internalCollectionType.FindFirstMethod("IndexOf");
                _collectionInsertCall.MemberMethod = internalCollectionType.FindFirstMethod("Insert");

                _collectionIsReadOnlyAccess.MemberProperty = internalCollectionType.FindFirstProperty("IsReadOnly");
                _collectionCountAccess.MemberProperty = internalCollectionType.FindFirstProperty("Count");
                _collectionIndexerGetAccess.MemberProperty = internalCollectionType.FindFirstProperty("Item");

            }
            else
            {
                internalCollectionType = null;

                _collectionAddCall.MemberMethod = null;
                _collectionClearCall.MemberMethod = null;
                _collectionContainsCall.MemberMethod = null;
                _collectionRemoveCall.MemberMethod = null;
                _collectionCopyToCall.MemberMethod = null;
                _collectionGetEnuCall.MemberMethod = null;
                _collectionIndexOfCall.MemberMethod = null;
                _collectionInsertCall.MemberMethod = null;

                _collectionIsReadOnlyAccess.MemberProperty = null;
                _collectionCountAccess.MemberProperty = null;
                _collectionIndexerGetAccess.MemberProperty = null;

            }

            _collectionCollectionField.Name = name;
            _collectionCollectionField.FieldType = internalCollectionType;


            //private MethodCallExpression _collectionAddCall = new MethodCallExpression();
            //private MethodCallExpression _collectionClearCall = new MethodCallExpression();
            //private MethodCallExpression _collectionContainsCall = new MethodCallExpression();
            //private MethodCallExpression _collectionRemoveCall = new MethodCallExpression();
            //private MethodCallExpression _collectionCopyToCall = new MethodCallExpression();
            //private MethodCallExpression _collectionGetEnuCall = new MethodCallExpression();
            //private MethodCallExpression _collectionIndexOfCall = new MethodCallExpression();
            //private MethodCallExpression _collectionInsertCall = new MethodCallExpression();
            //private PropertyAccessExpression _collectionIsReadOnlyAccess = new PropertyAccessExpression();
            //private PropertyAccessExpression _collectionCountAccess = new PropertyAccessExpression();
            //private PropertyAccessExpression _collectionIndexerGetAccess = new PropertyAccessExpression();


        }

        private Class _collectionClass = new Class();
        public Class CollectionClass
        {
            get { return _collectionClass; }
        }
        private Field _collectionCollectionField = new Field();
        //protected Field CollectionCollectionField
        //{
        //    get { return _collectionCollectionField; }
        //}
        private Field _collectionParentField = new Field();
        //protected Field CollectionParentField
        //{
        //    get { return _collectionParentField; }
        //}
        private Set<Method> _collectionMethodsForOrdered = new Set<Method>();
        //protected Set<Method> CollectionMethodsForOrdered
        //{
        //    get { return _collectionMethodsForOrdered; }
        //}
        private Set<Variable> _collectionChildVarRefs = new Set<Variable>();
        private Set<Variable> _collectionChildVarArrayRefs = new Set<Variable>();
        private Set<NewExpression> _collectionChildNewExprRefs = new Set<NewExpression>();
        private Set<NewArrayExpression> _collectionChildNewExprArrayRefs = new Set<NewArrayExpression>();
        private Constructor _collectionConstructor = new Constructor();
        private Method _collectionEnumerator = new Method();
        private Property _collectionIndexer = new Property();
        private Method _collectionClassAddMethod = new Method();
        private Method _collectionClassRemoveMethod = new Method();
        private Method _collectionClassClearMethod = new Method();
        private Method _collectionClassDisposeMethod;

        private MethodCallExpression _collectionAddCall = new MethodCallExpression();
        private MethodCallExpression _collectionClearCall = new MethodCallExpression();
        private MethodCallExpression _collectionContainsCall = new MethodCallExpression();
        private MethodCallExpression _collectionRemoveCall = new MethodCallExpression();
        private MethodCallExpression _collectionCopyToCall = new MethodCallExpression();
        private MethodCallExpression _collectionGetEnuCall = new MethodCallExpression();
        private MethodCallExpression _collectionIndexOfCall = new MethodCallExpression();
        private MethodCallExpression _collectionInsertCall = new MethodCallExpression();
        private PropertyAccessExpression _collectionIsReadOnlyAccess = new PropertyAccessExpression();
        private PropertyAccessExpression _collectionCountAccess = new PropertyAccessExpression();
        private PropertyAccessExpression _collectionIndexerGetAccess = new PropertyAccessExpression();

        //private Type _collectionInternalCollectionType;

        private void GenerateCollectionClass()
        {
            ExpressionStatement stmt;

            Build.Type boolType = SystemType.GetSystemType(typeof(bool));
            Build.Type intType = SystemType.GetSystemType(typeof(int));

            _collectionParentField.Name = "_parent";
            _collectionParentField.Accessibility = MemberAccessibility.Private;
            _collectionCollectionField.Accessibility = MemberAccessibility.Private;

            _collectionAddCall.ExtraInfo = "_collectionAddCall";
            _collectionClearCall.ExtraInfo = "_collectionClearCall";
            _collectionContainsCall.ExtraInfo = "_collectionContainsCall";
            _collectionRemoveCall.ExtraInfo = "_collectionRemoveCallInRemove";
            _collectionCopyToCall.ExtraInfo = "_collectionCopyToCall";
            _collectionGetEnuCall.ExtraInfo = "_collectionGetEnuCall";
            _collectionIndexOfCall.ExtraInfo = "_collectionIndexOfCall";
            _collectionInsertCall.ExtraInfo = "_collectionInsertCall";
            _collectionIsReadOnlyAccess.ExtraInfo = "_collectionIsReadOnlyAccess";
            _collectionCountAccess.ExtraInfo = "_collectionCountAccess";
            _collectionIndexerGetAccess.ExtraInfo = "_collectionIndexerGetAccess";

            CollectionClass.Fields.Add(_collectionCollectionField);
            CollectionClass.Fields.Add(_collectionParentField);

            //constructor
            Method disposeMethod = CollectionClass.GenerateDisposer();
            _collectionClassDisposeMethod = disposeMethod;
            Method addMethod = _collectionClassAddMethod;
            addMethod = _collectionClassAddMethod;
            Method clearMethod = _collectionClassClearMethod;
            Method containsMethod = new Method();
            Method removeMethod = _collectionClassRemoveMethod;
            Method copyToMethod = new Method();
            //enumerator
            Property isReadOnlyProperty = new Property();
            PropertyAccessor isReadOnlyGet = new PropertyAccessor();
            Property countProperty = new Property();
            PropertyAccessor countGet = new PropertyAccessor();
            Method enumerator2Method = new Method();
            Method indexOfMethod = new Method();
            Method insertMethod = new Method();
            Method removeAtMethod = new Method();
            //indexer
            PropertyAccessor indexerGet = new PropertyAccessor();
            PropertyAccessor indexerSet = new PropertyAccessor();

            addMethod.Name = "Add";
            clearMethod.Name = "Clear";
            containsMethod.Name = "Contains";
            removeMethod.Name = "Remove";
            copyToMethod.Name = "CopyTo";
            _collectionEnumerator.Name = "GetEnumerator";
            enumerator2Method.Name = "System.Collections.IEnumerable.GetEnumerator";
            indexOfMethod.Name = "IndexOf";
            insertMethod.Name = "Insert";
            removeAtMethod.Name = "RemoveAt";
            isReadOnlyProperty.Name = "IsReadOnly";
            countProperty.Name = "Count";
            _collectionIndexer.Name = "this";

            enumerator2Method.IsExplicitInterfaceImplementation = true;

            //attach
            CollectionClass.Constructors.Add(_collectionConstructor);
            CollectionClass.Methods.Add(disposeMethod);
            CollectionClass.Methods.Add(addMethod);
            CollectionClass.Methods.Add(clearMethod);
            CollectionClass.Methods.Add(containsMethod);
            CollectionClass.Methods.Add(removeMethod);
            CollectionClass.Methods.Add(copyToMethod);
            CollectionClass.Methods.Add(_collectionEnumerator);
            CollectionClass.Methods.Add(enumerator2Method);
            CollectionClass.Properties.Add(isReadOnlyProperty);
            CollectionClass.Properties.Add(countProperty);

            _collectionMethodsForOrdered.Add(indexOfMethod);
            _collectionMethodsForOrdered.Add(insertMethod);
            _collectionMethodsForOrdered.Add(removeAtMethod);

            isReadOnlyProperty.GetAccessor = isReadOnlyGet;
            countProperty.GetAccessor = countGet;
            _collectionIndexer.GetAccessor = indexerGet;
            _collectionIndexer.SetAccessor = indexerSet;

            _collectionAddCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionClearCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionContainsCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionRemoveCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionCopyToCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionGetEnuCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionIndexOfCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionInsertCall.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);

            _collectionIsReadOnlyAccess.Value =
                new FieldAccessExpression(
                    new ThisExpression(),
                    _collectionCollectionField);
            _collectionCountAccess.Value = 
            new FieldAccessExpression(
                new ThisExpression(),
                _collectionCollectionField);
            _collectionIndexerGetAccess.Value = 
            new FieldAccessExpression(
                new ThisExpression(),
                _collectionCollectionField);


            //generate method bodies
            _collectionConstructor.Parameters.Add(new Parameter(null, "parent"));
            stmt = new ExpressionStatement(new AssignmentExpression(new FieldAccessExpression(new ThisExpression(), _collectionParentField), new ParameterAccessExpression(_collectionConstructor.Parameters[0])));
            _collectionConstructor.Statements.Add(stmt);
            NewExpression newExpression = new NewExpression(null, null);
            newExpression.ExtraInfo = "Collection Constructor";
            _collectionChildNewExprRefs.Add(newExpression);
            stmt = new ExpressionStatement();
            AssignmentExpression assignmentExpression = new AssignmentExpression();
            stmt.Expression = assignmentExpression;
            FieldAccessExpression fae = new FieldAccessExpression();
            assignmentExpression.LeftOperand = fae;
            fae.Value = new ThisExpression();
            fae.MemberField = _collectionCollectionField;
            assignmentExpression.RightOperand = newExpression;
            _collectionConstructor.Statements.Add(stmt);

            disposeMethod.Statements.Add(new ExpressionStatement(new MethodCallExpression(new ThisExpression(), clearMethod, null, null)));

            Parameter param = new Parameter(null, "item");
            addMethod.Parameters.Add(param);
            _collectionChildVarRefs.Add(param);
            IfStatement ifs = new IfStatement(
                new LogicalNotExpression(
                    new MethodCallExpression(
                        new ThisExpression(),
                        containsMethod,
                        new ParameterAccessExpression(param),
                        null))
                //        ,
                //null,
                //null
                );
            //StatementList statementList = new StatementList();
            //ifs.Block = statementList;
            //statementList.Statements.Add(
            ifs.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new PropertyAccessExpression(
                            new ParameterAccessExpression(param),
                            PropertyInChildClass),
                        new NullExpression())));
            //statementList.Statements.Add(
            ifs.Statements.Add(
                new ExpressionStatement(
                    _collectionAddCall));
            _collectionAddCall.Arguments.Add(new ParameterAccessExpression(param));
            //statementList.Statements.Add(
            ifs.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new PropertyAccessExpression(
                            new ParameterAccessExpression(param),
                            PropertyInChildClass),
                        new FieldAccessExpression(
                            new ThisExpression(),
                            _collectionParentField))));
            addMethod.Statements.Add(ifs);

            LocalVar arrayVar = new LocalVar(null, "array");
            _collectionChildVarArrayRefs.Add(arrayVar);
            NewArrayExpression newArrayExpression = new NewArrayExpression();
            newArrayExpression.Length =
                new PropertyAccessExpression(
                    new ThisExpression(),
                    countProperty);
            newArrayExpression.ExtraInfo = "Child[] r = new Child[Count];";
            _collectionChildNewExprArrayRefs.Add(newArrayExpression);
            clearMethod.LocalVars.Add(arrayVar);
            assignmentExpression = new AssignmentExpression();
            assignmentExpression.LeftOperand = new LocalVarAccessExpression(arrayVar);
            assignmentExpression.RightOperand = newArrayExpression;
            stmt = new ExpressionStatement();
            stmt.Expression = assignmentExpression;
            clearMethod.Statements.Add(stmt);
            clearMethod.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new ThisExpression(),
                        copyToMethod,
                        new LocalVarAccessExpression(arrayVar),
                        new IntegerLiteralExpression(0))));
            LocalVar enuVar = new LocalVar(null, "item");
            enuVar.GenerateDeclaration = false;
            clearMethod.LocalVars.Add(enuVar);
            _collectionChildVarRefs.Add(enuVar);
            ForeachStatement foreachStatement = 
                new ForeachStatement(
                    enuVar,
                    new LocalVarAccessExpression(arrayVar));
            foreachStatement.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new ThisExpression(),
                        removeMethod,
                        new LocalVarAccessExpression(enuVar),
                        null)));
            clearMethod.Statements.Add(foreachStatement);
            clearMethod.Statements.Add(new ExpressionStatement(_collectionClearCall));

            containsMethod.ReturnType = boolType;
            param = new Parameter(null, "item");
            _collectionChildVarRefs.Add(param);
            containsMethod.Parameters.Add(param);
            containsMethod.Statements.Add(
                new ReturnStatement(_collectionContainsCall));
            _collectionContainsCall.Arg0 = new ParameterAccessExpression(param);

            removeMethod.ReturnType = boolType;
            param = new Parameter(null, "item");
            _collectionChildVarRefs.Add(param);
            removeMethod.Parameters.Add(param);
            LocalVar retVar = new LocalVar(SystemType.GetSystemType(typeof(bool)), "ret");
            removeMethod.LocalVars.Add(retVar);
            removeMethod.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new LocalVarAccessExpression(retVar),
                        _collectionRemoveCall)));
            _collectionRemoveCall.Arg0 = new ParameterAccessExpression(param);
            ifs = 
                new IfStatement(
                    new LogicalAndExpression(
                        new LocalVarAccessExpression(retVar),
                        new EqualExpression(
                            new PropertyAccessExpression(
                                new ParameterAccessExpression(param),
                                PropertyInChildClass),
                            new FieldAccessExpression(
                                new ThisExpression(),
                                _collectionParentField))));
            ifs.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new PropertyAccessExpression(
                            new ParameterAccessExpression(param),
                            PropertyInChildClass),
                        new NullExpression())));
            removeMethod.Statements.Add(ifs);

            removeMethod.Statements.Add(
                new ReturnStatement(
                    new LocalVarAccessExpression(retVar)));

            param = new Parameter(null, "array");
            Parameter param2 = new Parameter(SystemType.GetSystemType(typeof(int)), "arrayIndex");
            copyToMethod.Parameters.Add(param);
            _collectionChildVarArrayRefs.Add(param);
            copyToMethod.Parameters.Add(param2);
            copyToMethod.Statements.Add(
                new ExpressionStatement(
                    _collectionCopyToCall));
            _collectionCopyToCall.Arg0 = new ParameterAccessExpression(param);
            _collectionCopyToCall.Arg1 = new ParameterAccessExpression(param2);

            _collectionEnumerator.Statements.Add(
                new ReturnStatement(
                    _collectionGetEnuCall));

            isReadOnlyProperty.PropertyType = boolType;
            isReadOnlyGet.Statements.Add(
                new ReturnStatement(
                    _collectionIsReadOnlyAccess));

            countProperty.PropertyType = intType;
            countGet.Statements.Add(
                new ReturnStatement(
                    _collectionCountAccess));

            enumerator2Method.ReturnType = SystemType.GetSystemType(typeof(System.Collections.IEnumerator));
            enumerator2Method.Statements.Add(
                new ReturnStatement(
                    new MethodCallExpression(
                        new ThisExpression(),
                        _collectionEnumerator,
                        null,
                        null)));

            param = new Parameter(null, "item");
            indexOfMethod.Parameters.Add(param);
            _collectionChildVarRefs.Add(param);
            indexOfMethod.Statements.Add(
                new ReturnStatement(
                    _collectionIndexOfCall));
            _collectionIndexOfCall.Arg0 = new ParameterAccessExpression(param);

            param = new Parameter(SystemType.GetSystemType(typeof(int)), "index");
            param2 = new Parameter(null, "item");
            _collectionChildVarRefs.Add(param2);
            insertMethod.Parameters.Add(param);
            insertMethod.Parameters.Add(param2);
            ifs = 
                new IfStatement(
                    new MethodCallExpression(
                        new ThisExpression(),
                        containsMethod,
                        new ParameterAccessExpression(param2),
                        null));
            IfStatement ifs2 = 
                new IfStatement(
                    new LessThanExpression(
                        new MethodCallExpression(
                            new ThisExpression(),
                            indexOfMethod,
                            new ParameterAccessExpression(param2),
                            null),
                        new ParameterAccessExpression(param)));
            ifs2.Statements.Add(
                new ExpressionStatement(
                    new DecrementExpression(
                        new ParameterAccessExpression(param))));
            ifs.Statements.Add(ifs2);
            ifs.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new ThisExpression(),
                        removeMethod,
                        new ParameterAccessExpression(param2),
                        null)));
            insertMethod.Statements.Add(ifs);

            insertMethod.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new PropertyAccessExpression(
                            new ParameterAccessExpression(param2),
                            PropertyInChildClass),
                        new NullExpression())));
            insertMethod.Statements.Add(
                new ExpressionStatement(
                    _collectionInsertCall));
            _collectionInsertCall.Arg0 = new ParameterAccessExpression(param);
            _collectionInsertCall.Arg1 = new ParameterAccessExpression(param2);
            insertMethod.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new PropertyAccessExpression(
                            new ParameterAccessExpression(param2),
                            PropertyInChildClass),
                        new FieldAccessExpression(
                            new ThisExpression(),
                            _collectionParentField))));

            param = new Parameter(SystemType.GetSystemType(typeof(int)), "index");
            removeAtMethod.Parameters.Add(param);
            removeAtMethod.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new ThisExpression(),
                        removeMethod,
                        new PropertyAccessExpression(
                            new ThisExpression(),
                            _collectionIndexer),
                        null)));

            //add methods to collection class
            CollectionClass.Constructors.Add(_collectionConstructor);
            //CollectionClass.Methods.Add(disposeMethod);
            CollectionClass.Methods.Add(addMethod);
            CollectionClass.Methods.Add(clearMethod);
            CollectionClass.Methods.Add(containsMethod);
            CollectionClass.Methods.Add(removeMethod);
            CollectionClass.Methods.Add(copyToMethod);
            CollectionClass.Methods.Add(_collectionEnumerator);
            CollectionClass.Methods.Add(enumerator2Method);
            CollectionClass.Properties.Add(isReadOnlyProperty);
            CollectionClass.Properties.Add(countProperty);

            UpdateCollectionClassForOrdered();
        }

        private void GenerateParentItems()
        {
            FieldInParentClass.FieldType = CollectionClass;
            PropertyInParentClass.PropertyType = CollectionClass;

            PropertyAccessor getAccessor = new PropertyAccessor();
            PropertyInParentClass.GetAccessor = getAccessor;
            ReturnStatement returnStatement = new ReturnStatement();
            returnStatement.Value = new FieldAccessExpression(new ThisExpression(), FieldInParentClass);
            getAccessor.Statements.Add(returnStatement);

            ExpressionStatement constructorStatement = new ExpressionStatement();
            NewExpression constructorNewExpression = new NewExpression();
            constructorNewExpression.Type = CollectionClass;
            constructorNewExpression.ConstructorArguments.Add(new ThisExpression());
            AssignmentExpression assignmentExpression = new AssignmentExpression();
            assignmentExpression.LeftOperand =
                new FieldAccessExpression(
                    new ThisExpression(),
                    FieldInParentClass);
            assignmentExpression.RightOperand = constructorNewExpression;
            constructorStatement.Expression = assignmentExpression;
            ParentConstructorStatements.Statements.Add(constructorStatement);

            ParentDisposerStatements.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new PropertyAccessExpression(
                            new ThisExpression(),
                            PropertyInParentClass),
                        _collectionClassClearMethod,
                        null,
                        null)));
            ParentDisposerStatements.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new PropertyAccessExpression(
                            new ThisExpression(),
                            PropertyInParentClass),
                        _collectionClassDisposeMethod,
                        null,
                        null)));

        }

        private void GenerateChildItems()
        {
            PropertyAccessor getAccessor = new PropertyAccessor();
            PropertyInChildClass.GetAccessor = getAccessor;
            ReturnStatement returnStatement = new ReturnStatement();
            returnStatement.Value = new FieldAccessExpression(new ThisExpression(), FieldInChildClass);
            getAccessor.Statements.Add(returnStatement);

            PropertyAccessor setAccessor = new PropertyAccessor();
            PropertyInChildClass.SetAccessor = setAccessor;
            IfStatement ifs =
                new IfStatement(
                    new NotEqualExpression(
                        new FieldAccessExpression(
                            new ThisExpression(),
                            FieldInChildClass),
                        new ValueExpression()));
            IfStatement ifs2 =
                new IfStatement(
                    new NotEqualExpression(
                        new FieldAccessExpression(
                            new ThisExpression(),
                            FieldInChildClass),
                        new NullExpression()));
            ifs2.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new PropertyAccessExpression(
                            new FieldAccessExpression(
                                new ThisExpression(),
                                FieldInChildClass),
                            PropertyInParentClass),
                        _collectionClassRemoveMethod,
                        new ThisExpression(),
                        null)));

            ifs.Statements.Add(ifs2);
            ifs.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new FieldAccessExpression(
                            new ThisExpression(),
                            FieldInChildClass),
                        new ValueExpression())));

            ifs2 =
                new IfStatement(
                    new NotEqualExpression(
                        new FieldAccessExpression(
                            new ThisExpression(),
                            FieldInChildClass),
                        new NullExpression()));
            ifs.Statements.Add(ifs2);
            ifs2.Statements.Add(
                new ExpressionStatement(
                    new MethodCallExpression(
                        new PropertyAccessExpression(
                            new FieldAccessExpression(
                                new ThisExpression(),
                                FieldInChildClass),
                            PropertyInParentClass),
                        _collectionClassAddMethod,
                        new ThisExpression(),
                        null)));
            setAccessor.Statements.Add(ifs);

            ChildDisposerStatements.Statements.Add(
                new ExpressionStatement(
                    new AssignmentExpression(
                        new PropertyAccessExpression(
                            new ThisExpression(),
                            PropertyInChildClass),
                        new NullExpression())));
        }

        private Field _fieldInParentClass = new Field();
        public Field FieldInParentClass
        {
            get { return _fieldInParentClass; }
        }
        private Property _propertyInParentClass = new Property();
        public Property PropertyInParentClass
        {
            get { return _propertyInParentClass; }
        }
        private StatementList _parentConstructorStatements = new StatementList();
        public StatementList ParentConstructorStatements
        {
            get { return _parentConstructorStatements; }
        }
        private StatementList _parentDisposerStatements = new StatementList();
        public StatementList ParentDisposerStatements
        {
            get { return _parentDisposerStatements; }
        }

        private Field _fieldInChildClass = new Field();
        public Field FieldInChildClass
        {
            get { return _fieldInChildClass; }
        }
        private Property _propertyInChildClass = new Property();
        public Property PropertyInChildClass
        {
            get { return _propertyInChildClass; }
        }
        private StatementList _childDisposerStatements = new StatementList();
        public StatementList ChildDisposerStatements
        {
            get { return _childDisposerStatements; }
        }
    }
}
