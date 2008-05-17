# ..\..\Perl files\ZirconiaTreeControl.Hydra.pl.txt

#/*****************************************************************************
# *                                                                           *
# *  ZirconiaTreeControl.Hydra.pl                                                 *
# *  18 August 2007                                                           *
# *  Project: MetaphysicsIndustries.Build.ZirconiaTreeControl                            *
# *  Written by: Richard Sartor                                               *
# *  Copyright © 2007 Metaphysics Industries, Inc.                            *
# *                                                                           *
# *  Converted from C++ to C# on 4 August 2007                                *
# *                                                                           *
# *  Automatically generates menu items for items in the tree.                *
# *                                                                           *
# *****************************************************************************/

#note:	eventually, we'll be able to gather this kind of information from
#		the interlinkings specified in the project.

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

#the following gets the information from autogen.pl
    $datafile = "..\\..\\Perl files\\ZirconiaTreeControl.Hydra.pl.txt";
    $datatime = (stat $datafile)[9];
    $infile = "..\\..\\Perl files\\$file";
    $outfile = "..\\..\\ZirconiaTreeControl.Hydra.cs";
    $intime = (stat $infile)[9];
    $outtime = (stat $outfile)[9];
    if ($intime <= $outtime and $datatime <= $outtime)
    {
      print "up to date.\n";
      return 1;
    }

    @lines = split /[\r\n]+/,$a;
#


$out = '';
$out .= "//\n";
$out .= "// ZirconiaTreeControl.AddNodeToNode.cs\n";
$out .= "//\n\n";
$out .= "using System;\n";
$out .= "using System.ComponentModel;\n";
$out .= "using System.Drawing;\n";
$out .= "using System.Windows.Forms;\n";
$out .= "using System.Runtime.InteropServices;\n";
$out .= "using Microsoft.VisualStudio.Shell.Interop;\n";
$out .= "//using MetaphysicsIndustries.Collections;\n";
$out .= "using System.Collections.Generic;\n";
$out .= "using System.Diagnostics;\n";
$out .= "using System.Resources;\n";
$out .= "using MetaphysicsIndustries.Build;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= "    public partial class ZirconiaTreeControl : UserControl\n";
$out .= "    {\n";
$out .= "        Dictionary<object, TreeNode> NodeTags;\n";
$out .= "\n";

%childClasses = ();

@items = ();

for $line (@lines)
{
  $line =~ s/^\s+//;
  next if $line =~ /^\#/;
  
  @parts = split/\s*`\s*/, $line;
  
  $parentClassName =        $parts[ 0] || next;
  $childClassName =         $parts[ 1] || next;
  $isSingleProperty =       $parts[ 2] || 0;
  $displayNamePart =        $parts[ 3] || $childClassName;
  $propertyName =           $parts[ 4] || ( $isSingleProperty ? $childClassName : build::build_pluralize($childClassName) );
  $methodNamePart =         $parts[ 5] || $childClassName;
  $childHasNameProperty =   $parts[ 6] || 0;
  $childHasNameProperty =   !$childHasNameProperty;
  $nodeText =               $parts[ 7] || '';
  $propertyRepType =        $parts[ 8] || '';
  $breakOutOnSync =         $parts[ 9] || 0;
  $propertyRepSubType =     $parts[10] || '';
  $propertyRepMenuHandler = $parts[11] || '';
  $useWrapperNode =         $parts[12] || '';
  $deleteItem =             $parts[13] || 0;
  $changeEventHandlers =    $parts[14] || '';
  
  if ($parentClassName ne 'PropertyRepWrapperBase' ||
      !(exists $childClasses{$childClassName}) )
  {
    $childClasses{$childClassName} = { childHasNameProperty => $childHasNameProperty,
                                       nodeText             => $nodeText,
                                     };
  }
  
  $item = { parentClassName        => $parentClassName,
            childClassName         => $childClassName,
            isSingleProperty       => $isSingleProperty,
            displayNamePart        => $displayNamePart,
            propertyName           => $propertyName,
            methodNamePart         => $methodNamePart,
            childHasNameProperty   => $childHasNameProperty,
            childHasNameProperty   => $childHasNameProperty,
            nodeText               => $nodeText,
            propertyRepType        => $propertyRepType,
            breakOutOnSync         => $breakOutOnSync,
            propertyRepSubType     => $propertyRepSubType,
            propertyRepMenuHandler => $propertyRepMenuHandler,
            useWrapperNode         => $useWrapperNode,
            deleteItem             => $deleteItem,
            changeEventHandlers    => $changeEventHandlers,
          };

  push @items, $item;
}

sub GetItemInfo
{
  $parentClassName        = $item->{'parentClassName'};
  $childClassName         = $item->{'childClassName'};
  $isSingleProperty       = $item->{'isSingleProperty'};
  $displayNamePart        = $item->{'displayNamePart'};
  $propertyName           = $item->{'propertyName'};
  $methodNamePart         = $item->{'methodNamePart'};
  $childHasNameProperty   = $item->{'childHasNameProperty'};
  $nodeText               = $item->{'nodeText'};
  $propertyRepType        = $item->{'propertyRepType'};
  $breakOutOnSync         = $item->{'breakOutOnSync'};
  $propertyRepSubType     = $item->{'propertyRepSubType'};
  $propertyRepMenuHandler = $item->{'propertyRepMenuHandler'};
  $useWrapperNode         = $item->{'useWrapperNode'};
  $deleteItem             = $item->{'deleteItem'};
  $changeEventHandlers    = $item->{'changeEventHandlers'};
}

%itemsByParent = ();
%propertyRepSubTypes = ();
%itemsByChildClass = ();

for $item (@items)
{
  GetItemInfo();

  push @{$itemsByParent{$parentClassName}}, $item;
  $propertyRepSubTypes{$propertyRepType}->{$propertyRepSubType} = 1;
  $itemsByChildClass{$childClassName} = $item;
}

#### Add X to Y

for $item (@items)
{
  GetItemInfo();  
  

  #$out .= "//parentClassName        = $parentClassName\n";
  #$out .= "//childClassName         = $childClassName\n";
  #$out .= "//isSingleProperty       = $isSingleProperty\n";
  #$out .= "//displayNamePart        = $displayNamePart\n";
  #$out .= "//propertyName           = $propertyName\n";
  #$out .= "//methodNamePart         = $methodNamePart\n";
  #$out .= "//childHasNameProperty   = $childHasNameProperty\n";
  #$out .= "//nodeText               = $nodeText\n";
  #$out .= "//propertyRepType        = $propertyRepType\n";
  #$out .= "//breakOutOnSync         = $breakOutOnSync\n";
  #$out .= "//propertyRepSubType     = $propertyRepSubType\n";
  #$out .= "//propertyRepMenuHandler = $propertyRepMenuHandler\n";
  #$out .= "//useWrapperNode         = $useWrapperNode\n";
  #$out .= "//deleteItem             = $deleteItem\n";
  #$out .= "//changeEventHandlers    = $changeEventHandlers\n";


  if (length $propertyRepMenuHandler)
  {
      $out .= "\t\tprivate ToolStripMenuItem ${propertyRepMenuHandler}()\n";
      $out .= "\t\t{\n";
      $out .= "            ToolStripMenuItem item = new ToolStripMenuItem(\"$displayNamePart\");\n";
      $out .= "            item.DropDownItems.Add(new ToolStripMenuItem(\"Dummy Placeholder\"));\n";
      $out .= "            item.DropDownOpening += new EventHandler(${propertyRepMenuHandler}_DropDownOpening);\n";
      $out .= "            return item;\n";
      #$out .= "\t\t\treturn new ToolStripMenuItem(\"$displayNamePart\");\n";
      $out .= "\t\t}\n";
      $out .= "\n";
  }
  else
  {
    if (exists $propertyRepSubTypes{$propertyRepType} and 
        exists $propertyRepSubTypes{$propertyRepType}->{$childClassName} and 
        $propertyRepSubTypes{$propertyRepType}->{$childClassName})
    {
      next;
    }
    
    if ($parentClassName eq 'PropertyRepWrapperBase')
    {
      $out .= "\t\tprivate void SetPropertyRepWrapperBaseTo${childClassName}_Click(object sender, EventArgs e)\n";
    }
    else
    {
      $out .= "\t\tprivate void Add${methodNamePart}To${parentClassName}_Click(object sender, EventArgs e)\n";
    }
    
    if (1)
    {
      $out .= "\t\t{\n";
      $out .= "\t\t\tMarkAsDirty();\n";
      $out .= "\n";
      $out .= "\t\t\tTreeNode tn = treeView1.SelectedNode;\n";
      $out .= "\n";
      $out .= "\t\t\tif (tn == null)\n";
      $out .= "\t\t\t{\n";
      $out .= "\t\t\t\treturn;\n";
      $out .= "\t\t\t}\n";
      $out .= "\n";
      $out .= "\t\t\tobject obj = tn.Tag;\n";
      $out .= "\t\t\tobj = UnwrapObject(obj);\n";
#      $out .= "\t\t\tif (obj is ObjectWrapper)\n";
#      $out .= "\t\t\t{\n";
#      $out .= "\t\t\t\tobj = (obj as ObjectWrapper).Object;\n";
#      $out .= "\t\t\t}\n";
      $out .= "\n";
      $out .= "\t\t\tif (!(obj is $parentClassName))\n";
      $out .= "\t\t\t{\n";
      $out .= "\t\t\t\tDebug.Fail(\"Selected node's tag is not a $parentClassName object\");\n";
      $out .= "\t\t\t\treturn;\n";
      $out .= "\t\t\t}\n";
      $out .= "\n";
      
      if ($parentClassName eq 'PropertyRepWrapperBase')
      {
        $out .= "            PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;\n";
        $out .= "\n";
        $out .= "            if (rep.PropertyBase != null)\n";
        $out .= "            {\n";
        $out .= "                object oldObject = rep.PropertyBase;\n";
        $out .= "                rep.PropertyBase = null;\n";
        $out .= "                NodeTags[oldObject].Parent.Nodes.Remove(NodeTags[oldObject]);\n";
        $out .= "                NodeTags.Remove(oldObject);\n";
        $out .= "            }\n";
        $out .= "\n";
      }
      
      $out .= "\t\t\t$childClassName child;\n";
      $out .= "\t\t\tchild = new $childClassName();\n";
      $out .= "\n";
      
      if ($childClassName ne 'Constructor' and $childHasNameProperty)
      {
        $out .= "\t\t\tchild.Name = \"Unnamed$childClassName\";\n";
        $out .= "\n";
      }
        
      if ($parentClassName eq 'PropertyRepWrapperBase')
      {
        $out .= "\t\t\trep.PropertyBase = child;\n";
      }
      else
      {
        if ($isSingleProperty)
        {
          $out .= "\t\t\t(obj as $parentClassName).$propertyName = child;\n";
        }
        else
        {
          $out .= "\t\t\t(obj as $parentClassName).$propertyName.Add(child);\n";
        }
      }
      $out .= "\t\t\ttreeView1_AfterSelect(this, new TreeViewEventArgs(treeView1.SelectedNode));\n";

      $out .= "\n";
      $out .= "\t\t\tTreeNode tn2 = Generate${childClassName}Node(child);\n";
#      if (length $nodeText)
#      {
#        $out .= "\t\t\ttn2.Text = \"$nodeText\";\n";
#      }
      if ($useWrapperNode)
      {
        $out .= "\t\t\t(tn.Tag as ${parentClassName}Wrapper).${propertyName}Node.Nodes.Add(tn2);\n";
      }
      else
      {
        $out .= "\t\t\ttn.Nodes.Add(tn2);\n";
      }
      $out .= "\t\t\ttn.Expand();\n";
      $out .= "\t\t\tSortNodes(tn);\n";
      $out .= "\t\t}\n";
      $out .= "\n";
    }
  }
}
    
#### Remove X from Y
    
#    $out .= "\t\tprivate void Remove${methodNamePart}From${parentClassName}_Click(object sender, EventArgs e)\n";
#    $out .= "\t\t{\n";
#    $out .= "\t\t\t

#### Generate X

$mibuild = "MetaphysicsIndustries.Build";

for $childClassName (keys %childClasses)
{
  $item = $itemsByChildClass{$childClassName};
  GetItemInfo();
  
  $childHasNameProperty = $childClasses{$childClassName}->{'childHasNameProperty'};
  $nodeText = $childClasses{$childClassName}->{'nodeText'};
  
  ($paramName) = build::buildfunction_generateparameternames($childClassName);

  $out .= "\t\tpublic TreeNode Generate${childClassName}Node(${mibuild}.$childClassName $paramName)\n";
  $out .= "\t\t{\n";
  $out .= "\t\t\tTreeNode\tnode;\n";
  $out .= "\n";
  $out .= "\t\t\tif ($paramName == null) { throw new ArgumentNullException(\"$paramName\"); }\n";
  $out .= "\n";
  $out .= "\t\t\tnode = new TreeNode();\n";
  #$out .= "\t\t\tnode.Tag = new ${childClassName}Wrapper($paramName, node);\n";
  $out .= "\t\t\tObjectWrapper objectWrapper = new ${childClassName}Wrapper($paramName, node, NodeImageIndex);\n";
  @changeEventHandlers = split/,/, $changeEventHandlers;
  for $handler (@changeEventHandlers)
  {
    $out .= "\t\t\t(objectWrapper as ${childClassName}Wrapper).${handler}Changed += new EventHandler(ZirconiaControl_${childClassName}_${handler}Changed);\n";
  }
  $out .= "\t\t\t//objectWrapper.Node = node;\n";
  $out .= "\t\t\t//objectWrapper.InitExtraNodes(node);\n";
  $out .= "\t\t\tNodeTags[$paramName] = node;\n";

  $out .= "\t\t\tnode.Text = ";
  if (length $nodeText)
  {
    $out .= "\"$nodeText\"";
  }
  elsif ($childClassName eq 'StaticConstructor')
  {
    $out .= "\"static \" + $paramName.ParentType.Name + \"()\"";
  }
#  elsif ($childClassName eq 'Destructor')
#  {
#    $out .= "\"~\" + $paramName.ParentClass.Name + \"()\"";
#  }
  elsif ($childClassName eq 'Constructor')
  {
    $out .= "$paramName.ParentType.Name + \"()\"";
  }
  elsif ($childHasNameProperty)
  {
    $out .= "$paramName.Name";
  }
  else
  {
    $out .= "objectWrapper.GetNodeText()";#"\"\"";
  }
  $out .= ";\n";
  
  $out .= "\t\t\tif (NodeImageIndex.ContainsKey(NodeType.${childClassName}))\n";
  $out .= "\t\t\t{\n";
  $out .= "\t\t\t\tnode.ImageIndex = NodeImageIndex[NodeType.${childClassName}];\n";
  $out .= "\t\t\t\tnode.SelectedImageIndex = NodeImageIndex[NodeType.${childClassName}];\n";
  $out .= "\t\t\t}\n";
  $out .= "\n";
  $out .= "\t\t\tnode.ExpandAll();\n";
  
  if (($childClassName eq 'Class' or $childClassName eq 'Interface') and 0)
  {
    $out .= "\n";
    $out .= "\t\t\tTreeNode node2;\n\n";
    if ($childClassName eq 'Class')
    {
      $out .= "\t\t\tnode2 = new TreeNode();\n";
      $out .= "\t\t\tnode2.Tag = $paramName.Source;\n";
      $out .= "\t\t\tNodeTags[$paramName.Source] = node2;\n";
      $out .= "\t\t\tnode2.Text = $paramName.Source.Filename;\n";
      $out .= "\t\t\tif (NodeImageIndex.ContainsKey(NodeType.SourceFile))\n";
      $out .= "\t\t\t{\n";
      $out .= "\t\t\t\tnode2.ImageIndex = NodeImageIndex[NodeType.SourceFile];\n";
      $out .= "\t\t\t\tnode2.SelectedImageIndex = NodeImageIndex[NodeType.SourceFile];\n";
      $out .= "\t\t\t}\n";
      $out .= "\t\t\tnode.Nodes.Add(node2);\n\n";
    }
    $out .= "\t\t\tnode2 = new TreeNode();\n";
    $out .= "\t\t\tnode2.Tag = $paramName.Header;\n";
    $out .= "\t\t\tNodeTags[$paramName.Header] = node2;\n";
    $out .= "\t\t\tnode2.Text = $paramName.Header.Filename;\n";
    $out .= "\t\t\tif (NodeImageIndex.ContainsKey(NodeType.HeaderFile))\n";
    $out .= "\t\t\t{\n";
    $out .= "\t\t\t\tnode2.ImageIndex = NodeImageIndex[NodeType.HeaderFile];\n";
    $out .= "\t\t\t\tnode2.SelectedImageIndex = NodeImageIndex[NodeType.HeaderFile];\n";
    $out .= "\t\t\t}\n";
    $out .= "\t\t\tnode.Nodes.Add(node2);\n";
    $out .= "\n";
    $out .= "\t\t\tnode.Expand();\n";
    $out .= "\t\t\tSortNodes(node);\n";
  }

  $out .= "\n";
  $out .= "\t\t\treturn node;\n";
  $out .= "\t\t}\n";
  $out .= "\n";
}

#### GenerateMenu

$out .= "\t\tprivate ContextMenuStrip GenerateMenu(object obj)\n";
$out .= "\t\t{\n";
$out .= "\t\t\tContextMenuStrip menu = new ContextMenuStrip();\n";
$out .= "\t\t\tToolStripMenuItem item;\n";
$out .= "\n";
#$out .= "\t\t\tGenerateMenuNotGenerated(obj, menu, item);\n";
$out .= "\n";

for $parentClassName (keys %itemsByParent)
{
  
  $out .= "\n";
  $out .= "\t\t\tif (obj is $parentClassName)\n";
  $out .= "\t\t\t{\n";
  if ($parentClassName eq 'PropertyRepWrapperBase')
  {
    $out .= "                PropertyRepWrapperBase rep = obj as PropertyRepWrapperBase;\n";
    $out .= "\n";
    $out .= "                System.Type type = null;\n";
    $out .= "\n";
    $out .= "                if (rep.PropertyBase != null)\n";
    $out .= "                {\n";
    $out .= "                    type = rep.PropertyBase.GetType();\n";
    $out .= "                }\n";
    $out .= "\n";
    
    %propertyRepTypes = ();
    for $item (@{$itemsByParent{$parentClassName}})
    {
      GetItemInfo();

      push @{$propertyRepTypes{$propertyRepType}}, $item;
    }
    $i = 0;
    for $propertyRepType (keys %propertyRepTypes)
    {
      $out .= "\t\t\t\t";
      
      if ($i > 0)
      {
        $out .= "else ";
      }
      else
      {
        $i = 1;
      }
      
      $out .= "if (rep.PropertyType == typeof($propertyRepType))\n";
      $out .= "\t\t\t\t{\n";
      %propertyRepSubTypes = ();
      for $item (@{$propertyRepTypes{$propertyRepType}})
      {
        GetItemInfo();
      
        $propertyRepSubTypes{$propertyRepSubType} = $item if $propertyRepSubType;
      }
      
      for $propertyRepSubType (keys %propertyRepSubTypes)
      {
        $menuName = lcfirst($propertyRepSubType) . 'Menu';
        $out .= "\t\t\t\t\tToolStripMenuItem $menuName = new ToolStripMenuItem(\"$propertyRepSubType\");\n";
      }
      
      if (keys %propertyRepSubTypes > 0)
      {
        $out .= "\n";
      }
      
      for $item (@{$propertyRepTypes{$propertyRepType}})
      {
        GetItemInfo();
        
        if (exists $propertyRepSubTypes{$childClassName})
        {
          $menuName = lcfirst($childClassName) . 'Menu';
          $out .= "\t\t\t\t\titem = $menuName;\n";
        }
        else
        {
          if (length $propertyRepMenuHandler)
          {
            $out .= "\t\t\t\t\titem = $propertyRepMenuHandler();\n";
          }
          else
          {
            $out .= "\t\t\t\t\titem = new ToolStripMenuItem(\"$displayNamePart\");\n";
            $out .= "\t\t\t\t\titem.Click += new EventHandler(this.SetPropertyRepWrapperBaseTo${childClassName}_Click);\n";
            $out .= "\t\t\t\t\tif (type != null && type == typeof($childClassName)) { item.Checked = true; }\n";
          }
        }
        if (length $propertyRepSubType)
        {
          $menuName = lcfirst($propertyRepSubType) . 'Menu';
          $out .= "\t\t\t\t\t$menuName.DropDownItems.Add(item);\n";
        }
        else
        {
          $out .= "\t\t\t\t\tmenu.Items.Add(item);\n";
        }
        $out .= "\n";
      }
      $out .= "\t\t\t\t}\n";
    }
  }
  else
  {
    for $item (@{$itemsByParent{$parentClassName}})
    {
      GetItemInfo();
      
      $out .= "\t\t\t\titem = new ToolStripMenuItem(\"Add $displayNamePart\");\n";
      $out .= "\t\t\t\titem.Click += new EventHandler(this.Add${methodNamePart}To${parentClassName}_Click);\n";
      $out .= "\t\t\t\tmenu.Items.Add(item);\n";
      if ($isSingleProperty)
      {
        #$out .= "\t\t\t\tAdd${methodNamePart}To${parentClassName}MenuItem = item;\n";
        $out .= "\t\t\t\titem.Enabled = ((obj as $parentClassName).$propertyName == null);\n";
      }
      $out .= "\n";
    }
  }
  $out .= "\t\t\t}\n";
}

$out .= "\n";
$out .= "\t\t\treturn menu;\n";
$out .= "\t\t}\n";
$out .= "\n";

#### SyncTreeToProject


$out .= "        public void SyncTreeToProject(TreeNode syncNode)\n";
$out .= "        {\n";
$out .= "            if (syncNode != null)\n";
$out .= "            {\n";
#$out .= "                syncNode.Nodes.Clear();\n";
#$out .= "\n";
$out .= "                object obj = syncNode.Tag;\n";
#$out .= "                if (obj is ObjectWrapper)\n";
#$out .= "                {\n";
#$out .= "                    obj = (obj as ObjectWrapper).Object;\n";
#$out .= "                }\n";
$out .= "                obj = UnwrapObject(obj);\n";
$out .= "\n";

for $parentClassName (keys %itemsByParent)
{

  $out .= "                if (obj is $parentClassName)\n";
  $out .= "                {\n";
  $out .= "                    $parentClassName parent = obj as $parentClassName;\n";
  $out .= "                    TreeNode node2;\n";
  $out .= "\n";

  if ($parentClassName eq 'PropertyRepWrapperBase')
  {
    $out .= "                    if (parent.PropertyBase != null)\n";
    $out .= "                    {\n";
    $out .= "                        object prop = parent.PropertyBase;\n";
    $out .= "                        System.Type type = prop.GetType();\n";
    $out .= "\n";

    $i = 0;
    for $item (@{$itemsByParent{$parentClassName}})
    {
      GetItemInfo();
      
      next if length $propertyRepMenuHandler;
      
      $out .= "\t\t\t\t\t\t";
      
      if ($i > 0)
      {
        $out .= "else ";
      }
      else
      {
        $i = 1;
      }
      
      $out .= "if (type == typeof($childClassName))\n";
      $out .= "\t\t\t\t\t\t{\n";
      $out .= "                            node2 = Generate${childClassName}Node(prop as $childClassName);\n";
      $out .= "                            syncNode.Nodes.Add(node2);\n";
      $out .= "                            SyncTreeToProject(node2);\n";
      $out .= "                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);\n";
      $out .= "\t\t\t\t\t\t}\n";
      
    }

    $out .= "                    }\n";
  }
  else
  {
    %breakOutPropertyNames = ();
    %breakOutOnSyncItemsByPropertyName = ();
    
    for $item (@{$itemsByParent{$parentClassName}})
    {
      GetItemInfo();
      
      if ($breakOutOnSync)
      {
        $breakOutPropertyNames{$propertyName} = $breakOutOnSync;
        push @{$breakOutOnSyncItemsByPropertyName{$propertyName}}, $item;
      }
    }
    
    for $item (@{$itemsByParent{$parentClassName}})
    {
      GetItemInfo();
      
      next if $breakOutOnSync or exists $breakOutPropertyNames{$propertyName};
      
      if ($isSingleProperty)
      {
        $out .= "                    if (parent.$propertyName != null)\n";
        $out .= "                    {\n";
        $out .= "                        node2 = Generate${childClassName}Node(parent.$propertyName);\n";
        $out .= "                        syncNode.Nodes.Add(node2);\n";
        $out .= "                        SyncTreeToProject(node2);\n";
        $out .= "                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);\n";
        $out .= "                    }\n";
      }
      else
      {
        $out .= "                    foreach ($childClassName child in parent.$propertyName)\n";
        $out .= "                    {\n";
        $out .= "                        node2 = Generate${childClassName}Node(child);\n";
        if ($useWrapperNode)
        {
          $out .= "                        (syncNode.Tag as ${parentClassName}Wrapper).${propertyName}Node.Nodes.Add(node2);\n";
        }
        else
        {
          $out .= "                        syncNode.Nodes.Add(node2);\n";
        }
        $out .= "                        SyncTreeToProject(node2);\n";
        $out .= "                        (node2.Tag as ObjectWrapper).SyncExtraNodes(this);\n";
        $out .= "                    }\n";
      }
    }
    
    for $propertyName (keys %breakOutPropertyNames)
    {
      next unless exists $breakOutPropertyNames{$propertyName};
      
      $breakOutOnSync = $breakOutPropertyNames{$propertyName};

      $out .= "                    foreach ($breakOutOnSync child in parent.$propertyName)\n";
      $out .= "                    {\n";
      $ifcount = 0;
      for $item (@{$breakOutOnSyncItemsByPropertyName{$propertyName}})
      {
        GetItemInfo();

        $out .= "                        ";

        if ($ifcount > 0)
        {
          $out .= "else ";
        }
        else
        {
          $ifcount = 1;
        }
        
        $out .= "if (child is $childClassName)\n";
        $out .= "                        {\n";
        $out .= "                            $childClassName child2 = child as $childClassName;\n";
        $out .= "\n";
        $out .= "                            node2 = Generate${childClassName}Node(child2);\n";
        $out .= "                            syncNode.Nodes.Add(node2);\n";
        $out .= "                            SyncTreeToProject(node2);\n";
        $out .= "                            (node2.Tag as ObjectWrapper).SyncExtraNodes(this);\n";
        $out .= "                        }\n";
      }
      
      $out .= "                    }\n";
    }
  }
  
  $out .= "\n";
  $out .= "                    SortNodes(syncNode);\n";
  $out .= "                    syncNode.Expand();\n";
  $out .= "                }\n";
  $out .= "\n";
}

$out .= "            }\n";
$out .= "            else\n";
$out .= "            {\n";
$out .= "                this.treeView1.Nodes.Clear();\n";
$out .= "                NodeTags.Clear();\n";
$out .= "\n";
$out .= "                TreeNode    node = GenerateNamespaceNode(this.Project.GlobalNamespace);\n";
$out .= "                node.Text = \"[Global Namespace]\";\n";
$out .= "                treeView1.Nodes.Add(node);\n";
$out .= "\n";
$out .= "                this.SyncTreeToProject(node);\n";

$out .= "            }\n";
$out .= "        }\n";

#### end class 

$out .= "    }\n";
$out .= "}\n";
$out .= "\n\n";


open FILE, ">$outfile";
print FILE $out;
close FILE;


