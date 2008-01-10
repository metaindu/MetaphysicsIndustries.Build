using System;
//using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;

namespace MetaphysicsIndustries.Build.Plugin
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class MyEditor : UserControl//RichTextBox
    {
        private void SetupImageLists()
        {
            ImageList il;
            il = new ImageList();

            NodeImageIndex = new Dictionary<NodeType, int>();

            il.Images.Add(NodeImages.DefaultImage);
            NodeImageIndex[NodeType.Unknown] = il.Images.Count - 1;

            il.Images.Add(NodeImages.AutomatorImage);
            NodeImageIndex[NodeType.Automator] = il.Images.Count - 1;
            il.Images.Add(NodeImages.BaseClassInheritanceImage);
            NodeImageIndex[NodeType.BaseClassInheritance] = il.Images.Count - 1;
            il.Images.Add(NodeImages.ClassImage);
            NodeImageIndex[NodeType.Class] = il.Images.Count - 1;
            il.Images.Add(NodeImages.ConstructorImage);
            NodeImageIndex[NodeType.Constructor] = il.Images.Count - 1;
            //il.Images.Add(NodeImages.DestructorImage);
            //NodeImageIndex[NodeType.Destructor] = il.Images.Count - 1;
            il.Images.Add(NodeImages.EnumImage);
            //NodeImageIndex[NodeType.Enum] = il.Images.Count - 1;
            il.Images.Add(NodeImages.EventAccessorImage);
            NodeImageIndex[NodeType.EventAccessor] = il.Images.Count - 1;
            il.Images.Add(NodeImages.EventImage);
            NodeImageIndex[NodeType.Event] = il.Images.Count - 1;
            il.Images.Add(NodeImages.FieldImage);
            NodeImageIndex[NodeType.Field] = il.Images.Count - 1;
            il.Images.Add(NodeImages.InterfaceImage);
            NodeImageIndex[NodeType.Interface] = il.Images.Count - 1;
            il.Images.Add(NodeImages.InterfaceInheritanceImage);
            NodeImageIndex[NodeType.InterfaceInheritance] = il.Images.Count - 1;
            il.Images.Add(NodeImages.MethodImage);
            NodeImageIndex[NodeType.Method] = il.Images.Count - 1;
            il.Images.Add(NodeImages.NamespaceImage);
            NodeImageIndex[NodeType.Namespace] = il.Images.Count - 1;
            il.Images.Add(NodeImages.PropertyAccessorImage);
            NodeImageIndex[NodeType.PropertyAccessor] = il.Images.Count - 1;
            il.Images.Add(NodeImages.PropertyImage);
            NodeImageIndex[NodeType.Property] = il.Images.Count - 1;
            il.Images.Add(NodeImages.StaticConstructorImage);
            NodeImageIndex[NodeType.StaticConstructor] = il.Images.Count - 1;
            il.Images.Add(NodeImages.UnknownNodeTypeImage);
            NodeImageIndex[NodeType.Unknown] = il.Images.Count - 1;
            il.Images.Add(NodeImages.ValueClassImage);
            //NodeImageIndex[NodeType.ValueClass] = il.Images.Count - 1;
            il.Images.Add(NodeImages.SourceFileImage);
            NodeImageIndex[NodeType.SourceFile] = il.Images.Count - 1;
            il.Images.Add(NodeImages.HeaderFileImage);
            NodeImageIndex[NodeType.HeaderFile] = il.Images.Count - 1;
            il.Images.Add(NodeImages.PropertyRepresentativeImage);
            NodeImageIndex[NodeType.ExtraNode] = il.Images.Count - 1;


            il.TransparentColor = Color.Magenta;
            treeView1.ImageList = il;
        }

        private Dictionary<Image, int> _imageListIndexesFromImages = new Dictionary<Image,int>();

        private void SetupImageList2()
        {
        }

        //private Image GetNodeImage(object obj)
        //{
        //    if (obj is $className)
        //    {
        //        return NodeImages.$imageName;
        //    }

        //    //NodeImages
        //    AutomatorImage
        //    $.Automator] = il.Images.Count - 1;
        //    BaseClassInheritanceImage
        //    $.BaseClassInheritance] = il.Images.Count - 1;
        //    ClassImage
        //    $.Class] = il.Images.Count - 1;
        //    ConstructorImage
        //    $.Constructor] = il.Images.Count - 1;
        //    DestructorImage
        //    $.Destructor] = il.Images.Count - 1;
        //    EnumImage
        //    //$.Enum] = il.Images.Count - 1;
        //    EventAccessorImage
        //    $.EventAccessor] = il.Images.Count - 1;
        //    EventImage
        //    $.Event] = il.Images.Count - 1;
        //    FieldImage
        //    $.Field] = il.Images.Count - 1;
        //    InterfaceImage
        //    $.Interface] = il.Images.Count - 1;
        //    InterfaceInheritanceImage
        //    $.InterfaceInheritance] = il.Images.Count - 1;
        //    MethodImage
        //    $.Method] = il.Images.Count - 1;
        //    NamespaceImage
        //    $.Namespace] = il.Images.Count - 1;
        //    PropertyAccessorImage
        //    $.PropertyAccessor] = il.Images.Count - 1;
        //    PropertyImage
        //    $.Property] = il.Images.Count - 1;
        //    StaticConstructorImage
        //    $.StaticConstructor] = il.Images.Count - 1;
        //    UnknownNodeTypeImage
        //    $.Unknown] = il.Images.Count - 1;
        //    ValueClassImage
        //    //$.ValueClass] = il.Images.Count - 1;
        //    SourceFileImage
        //    $.SourceFile] = il.Images.Count - 1;
        //    HeaderFileImage
        //    $.HeaderFile] = il.Images.Count - 1;
        //}
    }
}




