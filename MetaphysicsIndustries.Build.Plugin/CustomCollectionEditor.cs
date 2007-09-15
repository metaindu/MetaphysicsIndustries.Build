using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.Design;

namespace MetaphysicsIndustries.Build.Plugin
{
    public class CustomCollectionEditor : CollectionEditor
    {
        List<CollectionEditor.CollectionForm> forms;
        public CustomCollectionEditor(System.Type t)
            : base(t)
        {
            this.forms = new List<CollectionForm>(1);
        }
        protected override CollectionForm CreateCollectionForm()
        {
            CollectionForm f;
            f = base.CreateCollectionForm();
            //f.col
            forms.Add(f);
            return f;
        }
        protected override System.Type CreateCollectionItemType()
        {
            return base.CreateCollectionItemType();
        }
        protected override object CreateInstance(System.Type itemType)
        {
            return base.CreateInstance(itemType);
        }
        protected override System.Type[] CreateNewItemTypes()
        {
            return base.CreateNewItemTypes();
        }
        protected override void DestroyInstance(object instance)
        {
            base.DestroyInstance(instance);
        }
        public override object EditValue(System.ComponentModel.ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            return base.EditValue(context, provider, value);
        }
        public override System.Drawing.Design.UITypeEditorEditStyle GetEditStyle(System.ComponentModel.ITypeDescriptorContext context)
        {
            return base.GetEditStyle(context);
        }
        protected override object[] GetItems(object editValue)
        {
            return base.GetItems(editValue);
        }
        protected override System.Collections.IList GetObjectsFromInstance(object instance)
        {
            return base.GetObjectsFromInstance(instance);
        }
        protected override object SetItems(object editValue, object[] value)
        {
            return base.SetItems(editValue, value);
        }
        protected override void CancelChanges()
        {
            base.CancelChanges();
        }
    }
}
