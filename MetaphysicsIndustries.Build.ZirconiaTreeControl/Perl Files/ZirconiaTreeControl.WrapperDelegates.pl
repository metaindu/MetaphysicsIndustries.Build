# ..\..\Perl files\wrapper_classes.txt
 
BEGIN
{
    push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

use build;

#### multiple outfiles

$datafile = "..\\..\\Perl files\\wrapper_classes.txt";
$infile = "..\\..\\Perl files\\$file"; 
$datatime = (stat $datafile)[9];
$intime = (stat $infile)[9];
$outfile = "..\\..\\ZirconiaTreeControl.WrapperDelegates.cs";
$outtime = (stat $outfile)[9];
if ($intime <= $outtime and $datatime <= $outtime)
{
  print " up to date.\n";
  return 1;
}

$out = '';

$uptodate = 1;

%h = build::buildheader_initclass();

$h{'_keyorder'} = [ qw(filename date), 'Date Generated', 'Project', 'Written by', 'copyright' ];
$h{'Date Generated'} = $h{'date'};
$date = build::buildheader_date(1171733821);   # 17 February 2007
$date =~ /(\d+)$/;
$year = $1;
$h{'date'} = $date;
$h{'_year'} = $year;
$h{'copyright'} = "Copyright © $year ";

$h{'Project'} = 'MetaphysicsIndustries.Build.ZirconiaTreeControl';
$h{'Written by'} = 'Richard Sartor';
$h{'copyright'} .= 'Metaphysics Industries';

#print "beginning\n";

@a = split /[\r\n]+/,$a;

%h2 = %h;
$h2{'filename'} = "ZirconiaTreeControl\.WrapperDelegates\.cs";
$h2{'_desc'} = "Methods that respond to changes to the wrappers and their underlying objects, to update the ui and so forth.";
$hh = build::buildheader(%h2);
$out .= "$hh\n";

$out .= "\n";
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

for $t (@a)
{
  next if $t =~ /^\s*(\#|$)/;

  @t = split/`/,$t;
  $class = shift @t;
  

  $out .= "        \n";

  $out .= "        [BrowsableAttribute(false)]\n";
  $out .= "        public Build.$class $class\n";
  $out .= "        {\n";
  $out .= "            get { return $membername; }\n";
  $out .= "        }\n";
  $out .= "        public ${class}Wrapper(Build.$class _$membername)\n";
  $out .= "        {\n";
  $out .= "            if (_$membername == null) { throw new ArgumentNullException(\"_$membername\"); }\n";
  $out .= "            $membername = _$membername;\n";
  $out .= "        }\n";
  $out .= "\n";
  $out .= "        private System.Windows.Forms.TreeNode _node;\n";
  $out .= "        public System.Windows.Forms.TreeNode Node\n";
  $out .= "        {\n";
  $out .= "            get { return _node; }\n";
  $out .= "            set\n";
  $out .= "            {\n";
  $out .= "                if (_node != value)\n";
  $out .= "                {\n";
  $out .= "                    _node = value;\n";
  $out .= "                    ((System.Windows.Forms.TreeNode)value).Tag = this;\n";
  $out .= "                }\n";
  $out .= "            }\n";
  $out .= "        }\n";
  $out .= "        protected virtual void OnNodeChanged(EventArgs e)\n";
  $out .= "        {\n";
  $out .= "            if (NodeChanged != null)\n";
  $out .= "            {\n";
  $out .= "                NodeChanged(this, e);\n";
  $out .= "            }\n";
  $out .= "        }\n";
  $out .= "        public virtual event EventHandler NodeChanged;\n";




  my %props = reverse @t; 
  my @keys = ();
  while (@t)
  {
    my $key = shift @t;
    $key = shift @t;
    push @keys, $key;
  }
  #print "props=".(join'`',@t)."\n";
  for $prop (@keys)
  {
    my $type = $props{$prop};
    my $fieldname = lc($prop);
    if ($fieldname eq $prop) { $fieldname = "_$fieldname"; }
    
    if ($prop =~ s/^\@//)
    {
      #a cache
      
#	  $prop =~ 
      my $membername = '_' . lc($prop);
      my $prop2 = $prop;
      $prop2 =~ s/cache$//i;
      
      $out .= "\n";
      $out .= "        protected $type $membername;\n";
      $out .= "        protected $type $prop\n";
      $out .= "        {\n";
      $out .= "            get\n";
      $out .= "            {\n";
      $out .= "                if ($membername == null) { $membername = $class.$prop2; }\n";
      $out .= "                if ($membername == null) { $membername = new $type(); }\n";
      $out .= "                return $membername;\n";
      $out .= "            }\n";
      $out .= "            set { $membername = value; }\n";
      $out .= "        }\n";
    }
    elsif ($type eq 'Type' or $type eq 'Build.Type')
    {
      #returns a MI::Ex06::Type object
      #$type = 'MetaphysicsIndustries.Build.ZirconiaTreeControl.Type';
      $type = 'Build.Type';
      
      $out .= "\n";

      my $nosetaccessor = 0;
      if ($prop =~ s/^\#//)
      {
        $nosetaccessor = 1;
      }
      
      if ($prop =~ s/^\!// or $nosetaccessor)
      {
        $out .= "        [ReadOnlyAttribute(true)]\n";
      }
      
      $membername = '_' . lc($prop);
      $out .= "        protected $type $membername;\n";
      $out .= "        public virtual $type $prop\n";
      $out .= "        {\n";
      #$out .= "            get { return $membername; }\n";
      $out .= "            get\n";
      $out .= "            {\n";
      $out .= "                if ($membername == null)\n";
      $out .= "                {\n";
      $out .= "                    if ($class.$prop is Build.Type)\n";
      $out .= "                    {\n";
#      $out .= "                        $membername = new MetaphysicsIndustries.Build.ZirconiaTreeControl.Type($class.$prop as Build.Type);\n";
      $out .= "                        $membername = ($class.$prop as Build.Type);\n";
      $out .= "                    }\n";
      $out .= "                    else\n";
      $out .= "                    {\n";
#      $out .= "                        $membername = new MetaphysicsIndustries.Build.ZirconiaTreeControl.Type(new Build.Type($class.$prop));\n";
      $out .= "                        $membername = new Build.Type($class.$prop);\n";
      $out .= "                    }\n";
      $out .= "                }\n";
      $out .= "                \n";
      $out .= "                return $membername;\n";
      $out .= "            }\n";

      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "            set\n";
        $out .= "            {\n";
        $out .= "                if ($membername != value || $class.$prop != value.InternalType)\n";
        $out .= "                {\n";
        $out .= "                    $membername = value;\n";
        $out .= "                    $class.$prop = value.InternalType;\n";
        $out .= "\n";
        $out .= "                    On${prop}Changed(new EventArgs());\n";
        $out .= "                }\n";
        $out .= "            }\n";
      }
      $out .= "        }\n";
      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "        protected virtual void On${prop}Changed(EventArgs e)\n";
        $out .= "        {\n";
        $out .= "            if (${prop}Changed != null)\n";
        $out .= "            {\n";
        $out .= "                ${prop}Changed(this, e);\n";
        $out .= "            }\n";
        $out .= "        }\n";
        $out .= "        public virtual event EventHandler ${prop}Changed;\n";
      }
    }
    elsif ($type eq 'bool' and $prop =~ /^Has/)
    {
      # returns whether the property is set or not. also stores a cache value
      
      my $prop2 = $prop;
      $prop2 =~ s/^Has//;
      $cache = $prop2 . "Cache";
      
      $out .= "\n";

      my $nosetaccessor = 0;
      if ($prop =~ s/^\#//)
      {
        $nosetaccessor = 1;
      }
      
      if ($prop =~ s/^\!// or $nosetaccessor)
      {
        $out .= "        [ReadOnlyAttribute(true)]\n";
      }
      
      $out .= "        public virtual $type $prop\n";
      $out .= "        {\n";
      $out .= "            get { return $class.$prop2 != null; }\n";
      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "            set\n";
        $out .= "            {\n";
        $out .= "                if (($class.$prop2 != null) == value)\n";
        $out .= "                {\n";
        $out .= "                    $class.$prop2 = $cache;\n";
        #$out .= "                    if ($class.$prop2 == null)\n";
        #$out .= "                    {\n";
        #$out .= "                        $cache = $class.$prop2 = new $prop2();\n";
        #$out .= "                    }\n";
        $out .= "\n";
        $out .= "                    On${prop}Changed(new EventArgs());\n";
        $out .= "                }\n";
        $out .= "            }\n";
      }
      $out .= "        }\n";
      #$out .= "        protected $type $fieldname;\n";
      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "        protected virtual void On${prop}Changed(EventArgs e)\n";
        $out .= "        {\n";
        $out .= "            if (${prop}Changed != null)\n";
        $out .= "            {\n";
        $out .= "                ${prop}Changed(this, e);\n";
        $out .= "            }\n";
        $out .= "        }\n";
        $out .= "        public virtual event EventHandler ${prop}Changed;\n";
      }
    }
    else
    {
      #normal attribute
      
      $out .= "\n";

      my $nosetaccessor = 0;
      if ($prop =~ s/^\#//)
      {
        $nosetaccessor = 1;
      }
      
      if ($prop =~ s/^\!// or $nosetaccessor)
      {
        $out .= "        [ReadOnlyAttribute(true)]\n";
      }
      
      $out .= "        public virtual $type $prop\n";
      $out .= "        {\n";
      $out .= "            get { return $class.$prop; }\n";
      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "            set\n";
        $out .= "            {\n";
        $out .= "                if ($class.$prop != value)\n";
        $out .= "                {\n";
        $out .= "                    $class.$prop = value;\n";
        $out .= "\n";
        $out .= "                    On${prop}Changed(new EventArgs());\n";
        $out .= "                }\n";
        $out .= "            }\n";
      }
      $out .= "        }\n";
      #$out .= "        protected $type $fieldname;\n";
      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "        protected virtual void On${prop}Changed(EventArgs e)\n";
        $out .= "        {\n";
        $out .= "            if (${prop}Changed != null)\n";
        $out .= "            {\n";
        $out .= "                ${prop}Changed(this, e);\n";
        $out .= "            }\n";
        $out .= "        }\n";
        $out .= "        public virtual event EventHandler ${prop}Changed;\n";
      }
    }
  }  
  
  $out .= "    }\n";
  $out .= "}\n";
  $out .= "\n";
  $out .= "\n";
  $out .= "\n";

  open FILE, ">$outfile" or next;#die "Can't open \">$outfile\": $!\n";
  print FILE $out;
  close FILE;
}

1;