# ..\..\Perl files\NodeTypes.txt

#note:	above list excludes interlinking ChildrenCollections and enums

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

$datafile = "..\\..\\Perl files\\NodeTypes.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\ZirconiaTreeControl.treeView1_AfterLabelEdit.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;

$out = '';

$out .= "//\n";
$out .= "// ZirconiaTreeControl.treeView1_AfterLabelEdit.cs\n";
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
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class ZirconiaTreeControl : UserControl//RichTextBox\n";
$out .= "    {\n";
$out .= "\n";
$out .= "        void treeView1_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)\n";
$out .= "        {\n";
$out .= "            TreeNode tn;\n";
$out .= "            NodeType nt;\n";
$out .= "\n";
$out .= "            if (e.Label == null) { return ; }\n";
$out .= "\n";
$out .= "            tn = e.Node;\n";
$out .= "            nt = this.CalcNodeType(tn);\n";
$out .= "\n";
$out .= "            switch (nt)\n";
$out .= "            {\n";
for $b (@a)
{
  next if ($b =~ /^\s*$/ or $b =~ /^\s*\#/);
  
  my $flags = '';
  $b =~ s/^(\w+)\?//;
  $flags = $1 || '';
  
  next if ($flags =~ /h/);
  
  $out .= "\t\t\t\tcase NodeType.$b:\n";
  if ($b eq 'Namespace')
  {
    $out .= "\n";
    $out .= "\t\t\t\t\tif ((tn.Tag as NamespaceWrapper).Namespace.ParentNamespace == null)\n";
    $out .= "\t\t\t\t\t{\n";
    $out .= "\t\t\t\t\t\tMessageBox.Show(\"Can't edit the name of the global namespace.\");\n";
    $out .= "\t\t\t\t\t\te.CancelEdit = true;\n";
    $out .= "\t\t\t\t\t\tbreak;\n";
    $out .= "\t\t\t\t\t}\n\n";
  }
  $out .= "\t\t\t\t\t//check for invalid ".(lc $b)." name here\n";
  if ($b =~ /(?:Automator|BaseClassInheritance|CodeFile|CodeRegion|Constructor|Destructor|EventAccessor|HeaderFile|HeaderInclude|IType|InterfaceInheritance|Interlinking|Interrelation|PropertyAccessor|RefClassType|SourceFile|Statement|StaticConstructor|ValueClassType|Project|Expression)/)
  {
    $out .= "\t\t\t\t\tMessageBox.Show(\"Can't edit the name of a".(($b=~/^[aeiou]/i)?'n':'')." $b.\");\n";
    $out .= "\t\t\t\t\te.CancelEdit = true;\n";
    $out .= "\t\t\t\t\t//(tn.Tag as ${b}Wrapper).Name = e.Label;\n";
  }
  else
  {
    $out .= "\t\t\t\t\t(tn.Tag as ${b}Wrapper).Name = e.Label;\n";
  }
  if ($b eq 'Interface')
  {
    $out .= "\n";
    $out .= "\t\t\t\t\tMetaphysicsIndustries.Build.Interface   i;\n";
    $out .= "\t\t\t\t\ti = (tn.Tag as InterfaceWrapper).Interface;\n";
    $out .= "\n";
    $out .= "\t\t\t\t\t//NodeTags[i.Header].Text = i.Header.Filename;\n";
  }
  elsif ($b eq 'Class')
  {
    $out .= "\n";
    $out .= "\t\t\t\t\tMetaphysicsIndustries.Build.Class c;\n";
#    $out .= "\t\t\t\t\tTreeNode nn;\n";
    $out .= "\n"; 
    $out .= "\t\t\t\t\tc = (tn.Tag as ClassWrapper).Class;\n";
#    $out .= "\t\t\t\t\tc.Name = e.Label;\n";
    $out .= "\t\t\t\t\t//NodeTags[c.Source].Text = c.Source.Filename;\n";
    $out .= "\t\t\t\t\t//NodeTags[c.Header].Text = c.Header.Filename;\n";
    $out .= "\t\t\t\t\tforeach (MetaphysicsIndustries.Build.Constructor cc in c.Constructors)\n";
    $out .= "\t\t\t\t\t{\n";
    $out .= "\t\t\t\t\t\tNodeTags[cc].Text = cc.Name;\n";
    $out .= "\t\t\t\t\t}\n";
    $out .= "\t\t\t\t\tif (c.StaticConstructor != null)\n";
    $out .= "\t\t\t\t\t{\n";
    $out .= "\t\t\t\t\t\tNodeTags[c.StaticConstructor].Text = c.StaticConstructor.Name;\n";
    $out .= "\t\t\t\t\t}\n";
    #$out .= "\t\t\t\t\tif (c.Destructor != null)\n";
    #$out .= "\t\t\t\t\t{\n";
    #$out .= "\t\t\t\t\t\tNodeTags[c.Destructor].Text = c.Destructor.Name;\n";
    #$out .= "\t\t\t\t\t}\n";
  }
  $out .= "\t\t\t\t\tbreak;\n\n";
}
$out .= "\t\t\t\tdefault:\n\t\t\t\t\tDebug.Fail(\"Unknown node type.\");\n";
$out .= "\t\t\t\t\tbreak;\n\n";
$out .= "            }\n";
$out .= "\n";
$out .= "            if (!e.CancelEdit && ParentPane.ProvidesExtendedServices)\n";
$out .= "            {\n";
$out .= "                IVsUIShell sh;\n";
$out .= "                sh = this.ParentPane.GetVsService(typeof(SVsUIShell)) as IVsUIShell;\n";
$out .= "                sh.RefreshPropertyBrowser(0);\n";
$out .= "                MarkAsDirty();\n";
$out .= "            }\n";
$out .= "        }\n";
$out .= "    }\n";
$out .= "}\n";


$out .= "\n\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;



