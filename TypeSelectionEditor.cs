
/*****************************************************************************
 *                                                                           *
 *  TypeSelectionEditor.cs                                                   *
 *  21 January 2007                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A class that opens a TypeSelectionForm to edit the value of an IType^    *
 *    property.                                                              *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using System.Windows.Forms;
using MetaphysicsIndustries;
using System.ComponentModel;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
    public /*partial*/ class TypeSelectionEditor : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(System.ComponentModel.ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;//base.GetEditStyle(context);
        }

        public override object EditValue(System.ComponentModel.ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            IWindowsFormsEditorService editorservice = null;
            if (provider != null)
            {
                editorservice = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
            }

            IContainer container = context.Container;
            Object o = context.Instance;
            PropertyDescriptor pd = context.PropertyDescriptor;

            if (editorservice != null)
            {
                Build.TypeSelectionForm f;
                DialogResult dr;

                f = new Build.TypeSelectionForm();
                //f.TheProject = this.GetProject(context.Instance);

                Project proj = null;
                Set<Build.Type> types = new Set<Type>(); 

                if (context != null && 
                    context.Instance != null && 
                    context.Instance is IProjectElement)
                {
                    IProjectElement eop = (context.Instance as IProjectElement);
                    proj = eop.ParentProject;
                    proj.GatherTypes(types);
                }

                f.ProjectTypes.AddRange(types);

                f.Result = value as Build.Type;
                dr = editorservice.ShowDialog(f);
                if (dr == DialogResult.OK)
                {
                    return f.Result;
                }
            }

            return value;
        }

        //private Set<Build.Type> GatherTypes(Project proj)
        //{
        //    Set<Build.Type> types = new Set<MetaphysicsIndustries.Build.Type>();

        //    GatherTypes(proj.GlobalNamespace, types);

        //    return types;
        //}

        //private void GatherTypes(Namespace ns, Set<MetaphysicsIndustries.Build.Type> types)
        //{
        //    foreach (Build.Type type in ns.TypeIndexes)
        //    {
        //        types.Add(type);
        //    }
        //    foreach (Namespace ns2 in ns.Namespaces)
        //    {
        //        GatherTypes(ns2, types);
        //    }
        //}
    }
}




