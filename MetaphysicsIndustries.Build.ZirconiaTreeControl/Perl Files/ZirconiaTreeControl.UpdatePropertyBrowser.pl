# ..\..\Perl files\NodeTypes.txt

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

$datafile = "..\\..\\Perl files\\NodeTypes.txt";
$datatime = (stat $datafile)[9];
$infile = "..\\..\\Perl files\\$file";
$outfile = "..\\..\\ZirconiaTreeControl.UpdatePropertyBrowser.cs";
$intime = (stat $infile)[9];
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print "up to date.\n";
  return 1;
}

@a = split /[\r\n]+/,$a;
$out = '';

$out = '';
$out .= "//\n";
$out .= "// ZirconiaTreeControl.UpdatePropertyBrowser.cs\n";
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
$out .= "using Microsoft.VisualStudio.Shell;\n";
$out .= "\n";
$out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
$out .= "{\n";
$out .= "    /// <summary>\n";
$out .= "    /// Extension of a RichTextBox\n";
$out .= "    /// </summary>\n";
$out .= "    public partial class ZirconiaTreeControl : UserControl//RichTextBox\n";
$out .= "    {\n";
$out .= "        void UpdatePropertyBrowser()\n";
$out .= "        {\n";
$out .= "            //NodeType nt;\n";
$out .= "            //nt = this.CalcNodeType(treeView1.SelectedNode);\n";
$out .= "\n";
$out .= "                if (ParentPane.ProvidesExtendedServices)\n";
$out .= "                {\n";
$out .= "            ITrackSelection track;\n";
$out .= "                track = (this.ParentPane).GetVsService(typeof(STrackSelection)) as ITrackSelection;\n";
$out .= "                if (track != null)\n";
$out .= "                {\n";
$out .= "                    List<object> list = new List<object>();\n";
$out .= "                    list.Add(treeView1.SelectedNode.Tag);\n";
$out .= "\n";
$out .= "                    SelectionContainer  sel = new SelectionContainer();\n";
$out .= "                    sel.SelectableObjects = list;\n";
$out .= "                    sel.SelectedObjects = list;\n";
$out .= "                    track.OnSelectChange(sel);\n";
$out .= "                }\n";
$out .= "            }\n";
$out .= "        }\n";
$out .= "    }\n";
$out .= "}\n";
$out .= "\n";
$out .= "\n";
$out .= "\n";

open FILE, ">$outfile";
print FILE $out;
close FILE;



