#
# Statement.pl - Automated Class Generator
# 19 May 2007
# by Richard Sartor
# Copyright © 2007 Metaphysics Industries, Inc.
#
# See build::buildclass2_getformat for a description of the input format.
#

BEGIN
{
  push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

#die "skipping...\n";

use izrik;
use build;

#use strict;

print "statements.pl --- \n";

$infile = shift @infiles || 'Statements.pl.txt';

$output_to_files = 1;

my $script = $script || $0;
$script =~ s/.*[\\\/]//;

$scripttime = (stat$script)[9];
$infiletime = (stat$infile)[9];
$autogentime = (-e 'autogen.pl' ? (stat 'autogen.pl')[9] : 0);



open FILE, $infile or die "Can't open \"$infile\": $!\n";
$lines = join '',(<FILE>);
close FILE;

# begin buildclass2.pl/build::buildclass_compact code here

$inputs = build::buildclass2_parselines($lines);				###########################

my %inputs = %{$inputs};
my %baseclasses = %{$inputs{'baseclasses'}};
my %classdata = %{$inputs{'classdata'}};
my %inheritedprops = %{$inputs{'inheritedprops'}};
my %virtualprops = %{$inputs{'virtualprops'}};
my @classnames = @{$inputs{'classnames'}};

%serializableclasses = map { ($_, 1) } (@classnames, qw(  Automator BaseClassInheritance Class 
                                                          CodeFile CodeRegion Constructor Destructor 
                                                          Event EventAccessor Field HeaderFile 
                                                          HeaderInclude Interface InterfaceInheritance
                                                          Interlinking Interrelation Method Namespace 
                                                          Parameter Project Property PropertyAccessor 
                                                          SourceFile Statement StaticConstructor Type 
                                                          Expression ) );
$serializableclasses{'Statement'} = 1;

for $classname (@classnames)
{
  $data = $classdata{$classname};
  
  $line = $data->{'line'};
  $classflags = $data->{'flags'};
  @methods = @{$data->{'methods'}};
  @properties = @{$data->{'properties'}};
  @events = @{$data->{'events'}};
  @fields = @{$data->{'fields'}};
  #$classdesc = $data->{'classdesc'};
  $baseclass = $baseclasses{$classname};
  
  %h = build::buildheader_initclass;

  $classdesc = $classname;
  $classdesc =~ s/statement$//i;
  if (length $baseclass)
  {
    $classdesc .= $baseclass;
    $classdesc =~ s/statement$//i;
  }
  $classdesc =~ s/([A-Z])/' '.lc($1)/ge;
  $classdesc =~ s/^\s+//;

  $h{'_keyorder'} = [ qw(filename date), 'Date Generated', 'Project', 'Written by', 'copyright' ];
  $h{'Date Generated'} = $h{'date'};
  $date = build::buildheader_date(1176384854);   # 12 April 2007
  $date =~ /(\d+)$/;
  $year = $1;
  $h{'date'} = $date;
  $h{'_year'} = $year;
  $h{'copyright'} = "Copyright © $year ";

  $h{'Written by'} .= "Richard Sartor";
  $h{'copyright'} .= "Metaphysics Industries, Inc.";
  $h{'Project'} = "MetaphysicsIndustries.Build";
  $h{'_desc'} = "A class that represents a".(($classdesc =~ /^[aeiou]/i) ? 'n' : '')." \"$classdesc\".";
  $h{'filename'} = "$classname.h";
  $h = build::buildheader(%h);
  $h{'filename'} = "$classname.cpp";
  $g = build::buildheader(%h);

  $data->{'headerheader'} = $h;
  $data->{'sourceheader'} = $g;
  
  #print join', ',(@{$virtualprops{$classname}});
  #print "\n";
  #print join', ',(@{$inheritedprops{$classname}});
  #print "\n";
  
  @virtualprops = @{$virtualprops{$classname}};
  @serializableprops = ();

  for $prop (@virtualprops)
  {
    $flags = $prop->{'flags'};
    if ($flags =~ /v/ and $flags !~ /o/)
    {
      push @serializableprops, $prop;
    }
  }
  
  @sstatements = ( );
  @dstatements = ( "StringEnumerator^\tlines = des->GetLines()" );
  
  if (@serializableprops > 0)
  {
    ##@sstatements = ( "$baseclass\:\:Serialize(ser)" );
    ##@dstatements = ( "$baseclass\:\:Deserialize(des)" );
    
    for $prop (@serializableprops)
    {
      my $flags = $prop->{'flags'};
      my $name  = $prop->{'name'};
      my $type  = $prop->{'type'};
      
      $isref = $type =~ /\^\s*$/;
      $arrow = $isref ? '->' : '.';
      
      $serializable = 0;
      study $type;
      for $classtest (keys %serializableclasses)
      {
        if ($type =~ /\b$classtest\b/i)
        {
          $serializable = 1;
          last;
        }
      }
      $needsindex = 0;
      if ($serializable)
      {
        if ($type =~ /^I?List/i or
            $type =~ /^ICollection|Set/i)
        {
          $type =~ /\<(.*)\>/;
          $innertype = $1;
          study $innertype;
          $innerserializable = 0;
          for $classtest (keys %serializableclasses)
          {
            if ($innertype =~ /\b$classtest\b/i)
            {
              $innerserializable = 1;
              last;
            }
          }
          $innerisref = $innertype =~ /\^\s*$/;
          $innerarrow = $innerisref ? '->' : '.';
          $needsindex = 1;
          push @sstatements, "ser->WriteLine(this->$name->Count.ToString())";
          push @sstatements, "for each ($innertype temp in this->$name)\r\n\t{"; 
          push @sstatements, "\tser->WriteLine(".($innerserializable?"ser->GetIdFromObject(temp).":"temp$innerarrow")."ToString())";
          push @sstatements, "}";
          push @dstatements, "count = int::Parse(lines->GetNext())";
          push @dstatements, "this->$name${arrow}Clear()";
          push @dstatements, "for (index = 0; index < count; index++)\r\n\t{";
          push @dstatements, "\tthis->$name${arrow}Add(($innertype)des->GetObjectFromId(int::Parse(des->ReadLine())))";
          push @dstatements, "}";
        }
        elsif ($type =~ /^I?Dictionary/i)
        {
          push @sstatements, "#pragma error $type $name ". __FILE__ . " at line " . __LINE__ ."\n";
          push @dstatements, "#pragma error $type $name ". __FILE__ . " at line " . __LINE__ ."\n";
        }
        else
        {
          push @sstatements, "ser->WriteLine(ser->GetIdFromObject(this->$name).ToString())";
          push @dstatements, "this->$name = ($type)des->GetObjectFromId(int::Parse(lines->GetNext()))";
        }
      }
      else
      {
        push @sstatements, "ser->WriteLine(this->$name${arrow}ToString())";
        push @dstatements, "this->$name = ".($type =~ /^\s*string\b/i?'':"$type\:\:Parse(")."lines->GetNext()".($type =~ /^\s*string\b/i?'':")");
      }
      unshift @dstatements,('int index', 'int count') if $needsindex;
    }
    
    $smethod = { flags => 'vop', type => 'void', name => 'InternalSerialize', params => [ { flags => '', type => 'SerializationContext^', name => 'ser' } ], statements => join";",@sstatements };
    $dmethod = { flags => 'vop', type => 'void', name => 'InternalDeserialize', params => [ { flags => '', type => 'DeserializationContext^', name => 'des' } ], statements => join";",@dstatements };
    push @{$data->{'methods'}}, $smethod, $dmethod;

  }
}

$outputs = build::buildclass2_constructoutputs($inputs);		###########################


#print out stuff to console or file

for $output (@$outputs)
{
  my $header = $output->{'header'};
  my $source = $output->{'source'};
  my $classname = $output->{'classname'};
  
  if ($output_to_files)
  {
    $skip = 1;
    if (-e "$classname.h" and (($filetime = (stat "$classname.h")[9]) > $scripttime and $filetime > $infiletime and $scripttime > $autogentime))
    {
    }
    else
    {
      $skip = 0;
      open FILE, ">$classname.h" or die "Can't open \">$classname.h\": $!\n";
      print FILE $header;
      close FILE;
    }
    
    if (-e "$classname.cpp" and (($filetime = (stat "$classname.cpp")[9]) > $scripttime and $filetime > $infiletime and $scripttime > $autogentime))
    {
    }
    else
    {
      $skip = 0;
      open FILE, ">$classname.cpp" or die "Can't open \">$classname.cpp\": $!\n";
      print FILE $source;
      close FILE;
    }

    print ($skip?'skipped':"generated");
    print " $classname.\n";
  }
  else
  {
    print "$header\n\n";
    print "$source\n\n";
    
    $classcount = 1 unless defined $classcount;
    $classcount--;
    last unless $classcount > 0;
  }
}

