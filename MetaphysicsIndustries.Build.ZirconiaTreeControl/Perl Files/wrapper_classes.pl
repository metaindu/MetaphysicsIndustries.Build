# ..\..\Perl files\wrapper_classes.txt

BEGIN
{
	push @INC, '..\\..\\..\\PerlModules';
}

use build;

#### multiple outfiles

$datafile = "..\\..\\Perl files\\wrapper_classes.txt";
$infile = "..\\..\\Perl files\\$file"; 
$datatime = (stat $datafile)[9];
$intime = (stat $infile)[9];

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
for $t (@a)
{
  next if $t =~ /^\s*(\#|$)/;

  #print "$t\n";
  
  $uptodate = 0;
  
  $out = '';
  @t = split/`/,$t;
  $tt = shift @t;
  $tt =~ /(?:(.*)\?)?(.*)/;
  $classflags = $1 || '';
  $class      = $2 || '';
  if ($classflags =~ /I/)
  {
    $noinit = 1;
  }
  else
  {
    $noinit = 0;
  }
  
  print "  ${class}Wrapper.cs";
  $outfile = "..\\..\\${class}Wrapper.cs";
  $outtime = (stat $outfile)[9];
  if ($intime <= $outtime and $datatime <= $outtime)
  {
    print " up to date.\n";
    next;
  }
  else
  {
    print "\n";
  }
  
  %h2 = %h;
  $h2{'filename'} = "${class}Wrapper\.cs";
  $h2{'_desc'} = "A wrapper class for $class objects that exposes useful properties to the component model and the Property Browser window.";
  $hh = build::buildheader(%h2);
  $out .= "\n$hh\n";

  $membername = '_' . lc($class);
  if ($membername eq $class) { $membername = '_' . $membername }
  
  my %props = reverse @t; 
  my @keys = ();
  while (@t)
  {
    my $key = shift @t;
    $key = shift @t;
    push @keys, $key;
  }
  #print "props=".(join'`',@t)."\n";
  @extraNodes = ();


  %prophashes = ();
  for $prop (@keys)
  {
    my $type = $props{$prop};
    
    $flags = '';
    #$out .= "//prop = $prop\n";
    $prop =~ s/^(?:(.*)\?)?//;
    $flags = $1 || '';
    #$out .= "//flags = $flags\n";
    #$out .= "//\n";
    my $fieldname = lcfirst($prop);
    if ($fieldname eq $prop) { $fieldname = "_$fieldname"; }
    
    my $isCache = 0;
	my $isType = 0;
    my $isMagicBool = 0;
    my $isNormal = 0;
          
    if ($flags =~ /c/)
    {
      $isCache = 1;
    }
    elsif ($type eq 'Type' or $type eq 'Build.Type')
    {
	  $isType = 1;
    }
    elsif ($type eq 'bool' and $prop =~ /^Has/)
    {
      $isMagicBool = 1;
    }
    else
    {
	  $isNormal = 1;
	  
      my $extraNode = 0;
      if ($flags =~ /E/)
      {
        $extraNode = 1;
      }
      
      if ($extraNode)
      {
		push @extraNodes, $prop;
      }
    }

    $hash = {};
    $hash->{'type'} = $type;
    $hash->{'prop'} = $prop;
    $hash->{'fieldname'} = $fieldname;
    $hash->{'isCache'} = $isCache;
	$hash->{'isType'} = $isType;
    $hash->{'isMagicBool'} = $isMagicBool;
    $hash->{'isNormal'} = $isNormal;
    $hash->{'flags'} = $flags;
    $prophashes{$prop} = $hash;
  }
  

  $out .= "\n";
  $out .= "using System;\n";
  $out .= "using System.Collections.Generic;\n";
  $out .= "using System.Text;\n";
  $out .= "using MetaphysicsIndustries.Build;\n";
  $out .= "using System.ComponentModel;\n";
  $out .= "using System.Windows.Forms;\n";
  $out .= "\n";
  $out .= "namespace MetaphysicsIndustries.Build.ZirconiaTreeControl\n";
  $out .= "{\n";
  $out .= "    public partial class ${class}Wrapper : ObjectWrapper";
  if (@extraNodes > 0)
  {
    for $prop (@extraNodes)
    {
      $hash = $prophashes{$prop};
      $type = $hash->{'type'};
#      $prop = $hash->{'prop'};
      $fieldname = $hash->{'fieldname'};
      $isCache = $hash->{'isCache'};
      $isType = $hash->{'isType'};
      $isMagicBool = $hash->{'isMagicBool'};
      $isNormal = $hash->{'isNormal'};
      
      my $propout = $prop;
      $propout =~ s/\W+//g;
      $out .= ",\n        IPropertyRep<$type, ${class}Wrapper.${propout}DummyType>";
    }
  }
  $out .= "\n";
  $out .= "    {\n";
  $out .= "        private Build.$class $membername;\n";

  $out .= "        [BrowsableAttribute(false)]\n";
  $out .= "        public override ProjectElement ProjectElement\n";
  $out .= "        {\n";
  $out .= "            get { return $class; }\n";
  $out .= "        }\n";

  $out .= "        [BrowsableAttribute(false)]\n";
  $out .= "        public Build.$class $class\n";
  $out .= "        {\n";
  $out .= "            get { return $membername; }\n";
  $out .= "        }\n";
  $out .= "        public ${class}Wrapper(Build.$class _$membername, TreeNode node, Dictionary<NodeType, int> nodeImageIndexes)\n";
  $out .= "        {\n";
  $out .= "            if (_$membername == null) { throw new ArgumentNullException(\"_$membername\"); }\n";
  $out .= "            $membername = _$membername;\n";
  $out .= "            Node = node;\n";
  $out .= "            InitExtraNodes(node, nodeImageIndexes);\n";
  if ($classflags =~ /w/)
  {
    #$out .= "//prophashes = ".(join', ',keys%prophashes)."\n";
    for $prop (keys %prophashes)
    {
      $hash = $prophashes{$prop};
      #if ($hash->{'flags'} =~ /
      $out .= "            $prop = $membername.$prop;\n";
    }
  }
  $out .= "        }\n";
  $out .= "        public ${class}Wrapper()\n";
  $out .= "        {\n";
  
  if (!$noinit)
  {
	$out .= "            $membername = new Build.${class}();\n";
  }
  
  $out .= "        }\n";
  $out .= "\n";
#  $out .= "        protected System.Windows.Forms.TreeNode _node;\n";
#  $out .= "        [BrowsableAttribute(false)]\n";
#  $out .= "        public System.Windows.Forms.TreeNode Node\n";
#  $out .= "        {\n";
#  $out .= "            get { return _node; }\n";
#  $out .= "            set\n";
#  $out .= "            {\n";
#  $out .= "                if (_node != value)\n";
#  $out .= "                {\n";
#  $out .= "                    _node = value;\n";
#  $out .= "                    ((System.Windows.Forms.TreeNode)value).Tag = this;\n";
#  $out .= "                }\n";
#  $out .= "            }\n";
#  $out .= "        }\n";
#  $out .= "        protected virtual void OnNodeChanged(EventArgs e)\n";
#  $out .= "        {\n";
#  $out .= "            if (NodeChanged != null)\n";
#  $out .= "            {\n";
#  $out .= "                NodeChanged(this, e);\n";
#  $out .= "            }\n";
#  $out .= "        }\n";
#  $out .= "        public virtual event EventHandler NodeChanged;\n";



  for $prop (keys %prophashes)
  {
    $hash = $prophashes{$prop};
    $type = $hash->{'type'};
    $prop = $hash->{'prop'};
    $fieldname = $hash->{'fieldname'};
    $isCache = $hash->{'isCache'};
	$isType = $hash->{'isType'};
    $isMagicBool = $hash->{'isMagicBool'};
    $isNormal = $hash->{'isNormal'};
    $flags = $hash->{'flags'};
    
    if ($isCache)
    {
      #a cache
      
#	  $prop =~ 
      my $membername = '_' . lc($prop);
      my $prop2 = $prop;
      $prop2 =~ s/cache$//i;
      
      $out .= "\n";
      $out .= "        private $type $membername;\n";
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
    
    if ($isType)
    {
      #returns a MI::Ex06::Type object
      #$type = 'MetaphysicsIndustries.Build.ZirconiaTreeControl.Type';
      $type = 'Build.Type';
      
      $out .= "\n";

      my $nosetaccessor = 0;
      if ($flags =~ /R/)
      {
        $nosetaccessor = 1;
      }
      
      if ($flags =~ /A/ or $nosetaccessor)
      {
        $out .= "        [ReadOnlyAttribute(true)]\n";
      }
      
      $membername = '_' . lc($prop);
      $out .= "        private $type $membername;\n";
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
#      $out .= "                        $membername = new MetaphysicsIndustries.Build.ZirconiaTreeControl.Type(new TypeOfType($class.$prop));\n";
      $out .= "                        $membername = new TypeOfType($class.$prop);\n";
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
        $out .= "                if ($membername != value || $class.$prop != value/*.InternalType*/)\n";
        $out .= "                {\n";
        $out .= "                    $membername = value;\n";
        $out .= "                    $class.$prop = value/*.InternalType*/;\n";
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
    
    if ($isMagicBool)
    {
      # returns whether the property is set or not. also stores a cache value
      
      my $prop2 = $prop;
      $prop2 =~ s/^Has//;
      $cache = $prop2 . "Cache";
      
      $out .= "\n";

      my $nosetaccessor = 0;
      if ($flags =~ /R/)
      {
        $nosetaccessor = 1;
      }
      
      if ($flags =~ /A/ or $nosetaccessor)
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
    
    if ($isNormal)
    {
      #normal attribute
      
      $out .= "\n";

      my $flags = $hash->{'flags'};

      my $nosetaccessor = 0;
      if ($flags =~ /R/)
      {
        $nosetaccessor = 1;
      }
      my $propiswrapped = 0;
      if ($flags =~ /W/)
      {
        $propiswrapped = 1;
      }
      my $extraNode = 0;
      if ($flags =~ /E/)
      {
        $extraNode = 1;
      }
      
      #if ($extraNode)
      #{
      #  push @extraNodes, $prop;
      #}
      
      if ($flags =~ /A/ or $nosetaccessor)
      {
        $out .= "        [ReadOnlyAttribute(true)]\n";
      }
      
      $out .= "        public virtual $type $prop\n";
      $out .= "        {\n";
      #$out .= "            //propiswrapped = $propiswrapped\n";
      #$out .= "            //flags = $flags\n";
      #$out .= "            //type = $type\n";
      #$out .= "            //prop = $prop\n";
      $out .= "            get { return ".($propiswrapped?"new $type(":'')."$class.$prop".($propiswrapped?")":'')."; }\n";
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
  
  if (@extraNodes > 0)
  {
    $out .= "\n";
    for $prop (@extraNodes)
    {
      $hash = $prophashes{$prop};
      $type = $hash->{'type'};
#      $prop = $hash->{'prop'};
      $fieldname = $hash->{'fieldname'};
      $isCache = $hash->{'isCache'};
      $isType = $hash->{'isType'};
      $isMagicBool = $hash->{'isMagicBool'};
      $isNormal = $hash->{'isNormal'};
      $flags = $hash->{'flags'};

      my $nosetaccessor = 0;
      if ($flags =~ /R/)
      {
        $nosetaccessor = 1;
      }

      $name = '_'.lcfirst($prop);

      $out .= "        private TreeNode ${name}Node;\n";
      $out .= "        public TreeNode ${prop}Node\n";
      $out .= "        {\n";
      $out .= "            get { return ${name}Node; }\n";
      $out .= "        }\n";
      $out .= "        public class ${prop}DummyType { }\n";
      $out .= "        $type IPropertyRep<$type, ${class}Wrapper.${prop}DummyType>.Property\n";
      $out .= "        {\n";
      $out .= "            get { return $prop; }\n";
      $out .= "            set { ";
      if ($nosetaccessor)
      {
      }
      else
      {
        $out .= "$prop = value;";
      }
      $out .= " }\n";
      $out .= "        }\n";
      $out .= "        private PropertyRepWrapper<$type, ${class}Wrapper.${prop}DummyType> ${name}RepWrapper;\n";
      if ($flags =~ /T/)
      {
        $out .= "        public string Get${prop}NodeText()\n";
        $out .= "        {\n";
        $out .= "            if ($prop == null)\n";
        $out .= "            {\n";
        $out .= "                return \"$prop\";\n";
        $out .= "            }\n";
        $out .= "            else\n";
        $out .= "            {\n";
        $out .= "                return \"$prop: \" + $prop.Name;\n";
        $out .= "            }\n";
        $out .= "        }\n";
      }

      $out .= "\n";
    }
    
    $out .= "        public override void InitExtraNodes(TreeNode parentNode, Dictionary<NodeType, int> nodeImageIndexes)\n";
    $out .= "        {\n";
    for $prop (@extraNodes)
    {
      $hash = $prophashes{$prop};
      $type = $hash->{'type'};
#      $prop = $hash->{'prop'};
      $fieldname = $hash->{'fieldname'};
      $isCache = $hash->{'isCache'};
      $isType = $hash->{'isType'};
      $isMagicBool = $hash->{'isMagicBool'};
      $isNormal = $hash->{'isNormal'};
      $flags = $hash->{'flags'};
      
      #$prop =~ s/\W+//g;

      $name = '_'.lcfirst($prop);
      $out .= "            ${name}Node = GetNewTreeNode(";
      if ($flags =~ /T/)
      {
        $out .= "Get${prop}NodeText()";
      }
      else
      {
        $out .= "\"$prop\"";
      }
      $out .= ");\n";
      if ($flags =~ /N/)
      {
        $out .= "            if (nodeImageIndexes != null) { ${name}Node.ImageIndex = nodeImageIndexes[NodeType.ExtraNode]; }\n";
      }
      $out .= "            ${name}RepWrapper = new PropertyRepWrapper<$type, ${class}Wrapper.${prop}DummyType>(this);\n";
      $out .= "            ${name}Node.Tag = ${name}RepWrapper;\n";
      $out .= "            parentNode.Nodes.Add(${name}Node);\n";
      $out .= "\n";
    }
    $out .= "        }\n";
    
#    $out .= "        public override void SyncExtraNodes(ZirconiaTreeControl editor)\n";
#    $out .= "        {\n";
#    for $prop (@extraNodes)
#    {
#      $hash = $prophashes{$prop};
#      $type = $hash->{'type'};
##      $prop = $hash->{'prop'};
#      $fieldname = $hash->{'fieldname'};
#      $isCache = $hash->{'isCache'};
#      $isType = $hash->{'isType'};
#      $isMagicBool = $hash->{'isMagicBool'};
#      $isNormal = $hash->{'isNormal'};
#
#      $name = '_'.lcfirst($prop);
#      $out .= "            editor.SyncTreeToProject(${name}Node);\n";
#    }
#    $out .= "        }\n";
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