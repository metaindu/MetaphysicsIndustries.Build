# ..\..\Perl files\MyEditor.Menus.pl.txt

BEGIN
{
	push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build; 

$datafile = "..\\..\\Perl files\\MyEditor.Menus.pl.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\MyEditor.SetupMenus.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;

%infos = ();
for $b (@a)
{
  next if $b =~ /^\s*\#/;

  #list indexes:
  #1 - Child class name
  #2 - Parent class name
  #3 - IsUnique
  #4 - Menu text
  #5 - Parent's property

  @b = split/`/,$b;
  $parent = $b[0] || next;
  $child = $b[1] || next;

  $unique = ($child =~ /^\!/) || $b[2];
  
  $menutext = $b[3] || $child;
  if ((!(defined $menutext)) || length $menutext < 0)
  {
	$menutext = $child;
  }
  
  $parentproperty = $b[4] || ( $unique ? $child : build::build_pluralize($child) );
  if (0 and ((!(defined $parentproperty)) || length $parentproperty < 0))
  {
    if ($unique)
    {
      $parentproperty = $child;
    }
    else
    {
      $parentproperty = build::build_pluralize(($child eq 'Class')?('Interface'):($child));
    }
  }
  
  $itemdesc = $b[5] || $child;
  if ((!(defined $itemdesc)) || length $itemdesc < 0)
  {
    $itemdesc = $child;
  }

  $x = { };
  $x->{'child'} = $child;
  $x->{'parent'} = $parent;
  $x->{'unique'} = $unique;
  $x->{'menutext'} = $menutext;
  $x->{'parentproperty'} = $parentproperty;
  $x->{'itemdesc'} = $itemdesc;
  push @{$infos{$parent}}, $x;
}

print output_tree2(\%infos);

$out = '';

$out .= "//\n";
$out .= "// MyEditor.SetupMenus.cs\n";
$out .= "//\n\n";
$out .= "using System;\n";
$out .= "//using System.Collections;\n";
$out .= "using System.ComponentModel;\n";
$out .= "using System.Drawing;\n";
$out .= "using System.Windows.Forms;\n";
$out .= "using System.Runtime.InteropServices;\n";
$out .= "using Microsoft.VisualStudio.Shell.Interop;\n";
$out .= "//using MetaphysicsIndustries.Collections;\n";
$out .= "using System.Collections.Generic;\n";
$out .= "using System.Diagnostics;\n";
$out .= "using System.Resources;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.Plugin\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class MyEditor : UserControl//RichTextBox\n";
$out .= "    {\n";
#print "80\n";
for $parent (keys %infos)
{
  $out .= "\t\tContextMenuStrip ${parent}Menu;\n";
  #print "100\n";
  for $b (@{$infos{$parent}})
  {
    #$out .= "begining run.\n";
    #print "child=" . $b->{'child'} . "\n";
    #print "parent=" . $b->{'parent'} . "\n";
    #print "unique=" . $b->{'unique'} . "\n";
    #print "menutext=" . $b->{'menutext'} . "\n";
    #print "parentproperty=" . $b->{'parentproperty'} . "\n";
    #print "itemdesc=" . $b->{'itemdesc'} . "\n";
    if ($b->{'unique'})
    {
      $itemdesc = $b->{'itemdesc'};
      $out .= "\t\tToolStripMenuItem Add${itemdesc}To${parent}MenuItem;\n";
    }
  }
}
$out .= "\n";
$out .= "        private void SetupMenus()\n";
$out .= "        {\n";
$out .= "            ContextMenuStrip menu;\n";
$out .= "            ToolStripMenuItem item;\n";
$out .= "\n";
for $parent (keys %infos)
{
  $out .= "\t\t\tmenu = ${parent}Menu = new ContextMenuStrip();\n\n";
  for $b (@{$infos{$parent}})
  {
    $child = $b->{'child'};
    $unique = $b->{'unique'};
    $menutext = $b->{'menutext'};
    $parentproperty = $b->{'parentproperty'};
    $itemdesc = $b->{'itemdesc'};

    $out .= "\t\t\titem = new ToolStripMenuItem(\"Add $menutext\");\n";
    $out .= "\t\t\titem.Click += new EventHandler(this.Add${itemdesc}To${parent}_Click);\n";
    $out .= "\t\t\tmenu.Items.Add(item);\n";
    if ($unique)
    {
      $out .= "\t\t\tAdd${itemdesc}To${parent}MenuItem = item;\n";
    }
    $out .= "\n";
  }
  
  $out .= "\t\t\tmenu.Items.Add(new ToolStripSeparator());\n";
  $out .= "\n";
  $out .= "\t\t\titem = new ToolStripMenuItem(\"Delete\");\n";
  $out .= "\t\t\t//item.Click += new EventHandler(this.Delete${itemdesc}_Click);\n";
  $out .= "\t\t\tmenu.Items.Add(item);\n";
  $out .= "\n";

  $out .= "\t\t\t////////\n\n";
}
$out .= "\n";
$out .= "        }\n";
$out .= "\n";

#UpdateXXXMenu()
for $parent (keys %infos)
{
  $out .= "\t\tvoid Update${parent}Menu()\n";
  $out .= "\t\t{\n";
  for $b (@{$infos{$parent}})
  {
    $child = $b->{'child'};
    $unique = $b->{'unique'};
    $menutext = $b->{'menutext'};
    $parentproperty = $b->{'parentproperty'};
    $itemdesc = $b->{'itemdesc'};

    if ($unique)
    {
      $out .= "\t\t\tif ((treeView1.SelectedNode.Tag as ${parent}Wrapper).$parent.$parentproperty == null)\n";
      $out .= "\t\t\t{\n";
      $out .= "\t\t\t\tAdd${itemdesc}To${parent}MenuItem.Enabled = true;\n";
      $out .= "\t\t\t}\n";
      $out .= "\t\t\telse\n";
      $out .= "\t\t\t{\n";
      $out .= "\t\t\t\tAdd${itemdesc}To${parent}MenuItem.Enabled = false;\n";
      $out .= "\t\t\t}\n";
    }
  }
  $out .= "\t\t}\n";
  $out .= "\n";
}

#DeleteXXX_Click
for $parent (keys %infos)
{last;
  $out .= "\t\tvoid Delete${parent}_Click(object sender, EventArgs e)\n";
  $out .= "\t\t{\n";
  $out .= "\t\t\t(treeView1.SelectedNode.Tag as ${parent}Wrapper).$parent.Dispose();\n";
  $out .= "\t\t\t(treeView1.SelectedNode.Tag as ${parent}Wrapper).$parent = null;\n";
  $out .= "\t\t\t(treeView1.SelectedNode.Tag as ${parent}Wrapper).Dispose();\n";
  $out .= "\t\t\ttreeView1.SelectedNode.Tag = null;\n";
  $out .= "\t\t\ttreeView1.SelectedNode.Parent.ChildNodes.Remove(treeView1.SelectedNode);\n";
  $out .= "\t\t\ttreeView1.SelectedNode = null;\n";
  $out .= "\t\t}\n";
  $out .= "\n";
}

$out .= "    }\n";
$out .= "}\n";
$out .= "\n\n\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;


