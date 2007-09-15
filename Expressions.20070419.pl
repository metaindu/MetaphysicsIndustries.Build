#
# Expression.pl - Automated Class Generator
# 13 April 2007
# by Richard Sartor
# Copyright © 2007 Metaphysics Industries, Inc.
#
# See Expression.pl.txt for a description of the input format.
#

BEGIN
{
  push @INC, 'C:\\Program Files\\Sambar63\\docs\\';
}

#die "skipping...\n";

use izrik;
use build;

#use strict;

print "expressions.pl --- \n";

$infile = shift @infiles || 'Expressions.pl.txt';

# begin buildclass2.pl/build::buildclass_compact code here

#%inheritedprops = ();#( Expression => [ ] );
#%virtualprops = ();#( Expression => [ ] );

#@classes = ();
#%baseclasses = ();
#@classnames = ();

$output_to_files = 0;

open FILE, $infile or die "Can't open \"$infile\": $!\n";
$lines = join '',(<FILE>);
close FILE;

#for $line ($lines)
#{
#  next if $line =~ /^\s*\#/ or $line =~ /^\s*$/;
#
#  chomp $line;
#
#  ($class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '');
#
#  $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
#  $classflags = $1 || '';
#  $classname = $2 || '';
#  $baseclass = $3 || '';#'Expression';
#
#  $baseclasses{$classname} = $baseclass;
#
#  push @classnames, $classname;
#
#  push @classes, $line;
#}
#
#%classdata = ();
#
#for $line (@classes)
#{  
#  ($class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '');
#  die "No class specified at " unless defined $class and length $class;
#
#  $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
#  $classflags = $1 || '';
#  $classname = $2 || '';
#  $baseclass = $3 || '';#'Expression';
#
#  $classdesc = $classname;
#  $classdesc =~ s/([A-Z])/' '.lc($1)/ge;
#  $classdesc =~ s/^\s+//;
#
#  #$classname .= 'Expression' if ($classname !~ /Expression$/i);
#  #$baseclass .= 'Expression' if ($baseclass !~ /Expression$/i);
#
#  @methods = ();
#
#  if (length $methods)
#  {
#    @meths = split/\@/,$methods;
#    for $method (@meths)
#    {
#      $method =~ /^(?:(.*)\?)?(.*?):(.*)\((.*)\)\s*\{(.*)\}\s*$/;
#      $flags = $1 || '';
#      $type = $2 || '';
#      $name = $3 || '';
#      $params = $4 || '';
#      $statements = $5 || '';
#
#      if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }
#
#      my @params = split/\!/,$params;
#      my @a = ();
#      for $param (@params)
#      {
#        $param =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#
#        my $paramflags = $1 || '';
#        my $paramtype = $2 || '';
#        my $paramname = $3 || '';
#
#        if ($paramtype =~ /^[A-Z].*[^\^]$/) { $paramtype .= "^" }
#
#        push @a, { flags => $paramflags, type => $paramtype, name => $paramname };
#      }
#      @params = @a;
#
#      #my @stmnts = split /\;/,$statements;
#
#      push @methods, { flags => $flags, type => $type, name => $name, params => [ @params ], statements => $statements };
#    }
#  }
#
#  $virtualprops{$classname} = [ ];
#
#  @properties = ();
#  if (length $properties)
#  {
#    @props = split/\@/,$properties;
#    for $prop (@props)
#    {
#      $prop =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#      my $propflags = $1 || '';
#      my $proptype = $2 || '';
#      my $propname = $3 || '';
#
#      if ($proptype =~ /^[A-Z].*[^\^]$/) { $proptype .= "^" }
#
#      if (length $proptype and length $propname)
#      {
#        $newprop = { flags => $propflags, type => $proptype, name => $propname };
#        push @properties, $newprop;
#        if ($propflags =~ /v/ and $propflags !~ /[apr]/)# and $flags =~ /Q/ and $flags =~ /S/)
#        {
#          push @{$virtualprops{$classname}}, $newprop;
#        }
#      }
#    }
#  }
#
#  @events = ();
#  if (length $events)
#  {
#    @evs = split/\@/,$events;
#    for $event (@evs)
#    {
#      $event =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#      $flags = $1 || '';
#      $type = $2 || '';
#      $name = $3 || '';
#
#      if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }
#
#      if (length $type and length $name)
#      {
#        $newevent = { flags => $flags, type => $type, name => $name };
#        push @events, $newevent;
#      }
#    }
#  }
#
#  @fields = ();
#  if (length $fields)
#  {
#    @fs = split/\@/,$fields;
#    for $field (@fs)
#    {
#      $field =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#      $flags = $1 || '';
#      $type = $2 || '';
#      $name = $3 || '';
#
#      if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }
#
#      if (length $type and length $name)
#      {
#        $newfield = { flags => $flags, type => $type, name => $name };
#        push @fields, $newfield;
#      }
#    }
#  }
#
#  $classdata{$classname} = { line => $line, flags => $classflags, methods => [ @methods ], properties => [ @properties ], events => [ @events ], fields => [ @fields ] };
#}
#
#for $classname (@classnames)
#{
#  $c = $classname;
#  @stack = ();
#  while (defined $c and length $c and exists $baseclasses{$c})
#  {
#    push @stack, $c;
#    $c = $baseclasses{$c};
#    #last if defined $c and length $c and exists $virtualprops{$c};
#  }
#  while (@stack > 0)
#  {
#    $c = pop @stack;
#    next if exists $inheritedprops{$c};
#    $c2 = $baseclasses{$c};
#    if (exists $virtualprops{$c2})
#    {
#      $inheritedprops{$c} = [ @{$virtualprops{$c2}} ];
#    }
#    else
#    {
#      $virtualprops{$c2} = [ ];
#    }
#    if (exists $inheritedprops{$c2} and@{$inheritedprops{$c2}} > 0)
#    {
#      push @{$inheritedprops{$c}}, @{$inheritedprops{$c2}};
#    }
#  }
#}

$inputs = build::buildclass2_parselines($lines);
  
  ########################################################################################
  ########################################################################################
  ########################################################################################
  ########################################################################################

#shift @classnames;
#shift @classnames;


#sub buildclass2_parselines
#{
#  my $lines = shift;

#  my $baseclass;
#  my $c;
#  my $c2;
#  my $class;
#  my $classdesc;
#  my $classflags;
#  my $classname;
#  my $event;
#  my $events;
#  my $field;
#  my $fields;
#  my $flags;
#  my $line;
#  my $method;
#  my $methods;
#  my $name;
#  my $newevent;
#  my $newfield;
#  my $newprop;
#  my $param;
#  my $paramflags;
#  my $paramname;
#  my $params;
#  my $paramtype;
#  my $prop;
#  my $properties;
#  my $propflags;
#  my $propname;
#  my $proptype;
#  my $statements;
#  my $type;
#  my %baseclasses;
#  my %classdata;
#  my %inheritedprops;
#  my %virtualprops;
#  my @a;
#  my @classes;
#  my @classnames;
#  my @events;
#  my @evs;
#  my @fields;
#  my @fs;
#  my @methods;
#  my @meths;
#  my @params;
#  my @properties;
#  my @props;
#  my @stack;
#  my @stmnts;
#  my @classesout;
  
#  my $ret;

#  for $line (split/\s*[\r\n]+\s*/,$lines)
#  {
#    next if $line =~ /^\s*\#/ or $line =~ /^\s*$/;
    
#    chomp $line;
    
#    ($class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '');

#    $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
#    $classflags = $1 || '';
#    $classname = $2 || '';
#    $baseclass = $3 || '';

#    $baseclasses{$classname} = $baseclass;
    
#    push @classnames, $classname;
    
#    push @classes, $line;
#  }

#  %classdata = ();

#  for $line (@classes)
#  {  
#    ($class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '');
#    die "No class specified at " unless defined $class and length $class;
    
#    $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
#    $classflags = $1 || '';
#    $classname = $2 || '';
#    $baseclass = $3 || '';#'Expression';
    
#    $classdesc = $classname;
#    $classdesc =~ s/([A-Z])/' '.lc($1)/ge;
#    $classdesc =~ s/^\s+//;
    
#    #$classname .= 'Expression' if ($classname !~ /Expression$/i);
#    #$baseclass .= 'Expression' if ($baseclass !~ /Expression$/i);
    
#    @methods = ();
    
#    if (length $methods)
#    {
#      @meths = split/\@/,$methods;
#      for $method (@meths)
#      {
#        $method =~ /^(?:(.*)\?)?(.*?):(.*)\((.*)\)\s*\{(.*)\}\s*$/;
#        $flags = $1 || '';
#        $type = $2 || '';
#        $name = $3 || '';
#        $params = $4 || '';
#        $statements = $5 || '';
        
#        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }
        
#        my @params = split/\!/,$params;
#        my @a = ();
#        for $param (@params)
#        {
#          $param =~ /^(?:(.*)\?)?(.*)\:(.*)/;
          
#          my $paramflags = $1 || '';
#          my $paramtype = $2 || '';
#          my $paramname = $3 || '';
          
#          if ($paramtype =~ /^[A-Z].*[^\^]$/) { $paramtype .= "^" }
          
#          push @a, { flags => $paramflags, type => $paramtype, name => $paramname };
#        }
#        @params = @a;
        
#        #my @stmnts = split /\;/,$statements;
        
#        push @methods, { flags => $flags, type => $type, name => $name, params => [ @params ], statements => $statements };
#      }
#    }
    
#    $virtualprops{$classname} = [ ];
    
#    @properties = ();
#    if (length $properties)
#    {
#      @props = split/\@/,$properties;
#      for $prop (@props)
#      {
#        $prop =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#        my $propflags = $1 || '';
#        my $proptype = $2 || '';
#        my $propname = $3 || '';
        
#        if ($proptype =~ /^[A-Z].*[^\^]$/) { $proptype .= "^" }
        
#        if (length $proptype and length $propname)
#        {
#          $newprop = { flags => $propflags, type => $proptype, name => $propname };
#          push @properties, $newprop;
#          if ($propflags =~ /v/ and $propflags !~ /[apr]/)# and $flags =~ /Q/ and $flags =~ /S/)
#          {
#            push @{$virtualprops{$classname}}, $newprop;
#          }
#        }
#      }
#    }
    
#    @events = ();
#    if (length $events)
#    {
#      @evs = split/\@/,$events;
#      for $event (@evs)
#      {
#        $event =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#        $flags = $1 || '';
#        $type = $2 || '';
#        $name = $3 || '';

#        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }

#        if (length $type and length $name)
#        {
#          $newevent = { flags => $flags, type => $type, name => $name };
#          push @events, $newevent;
#        }
#      }
#    }
    
#    @fields = ();
#    if (length $fields)
#    {
#      @fs = split/\@/,$fields;
#      for $field (@fs)
#      {
#        $field =~ /^(?:(.*)\?)?(.*)\:(.*)/;
#        $flags = $1 || '';
#        $type = $2 || '';
#        $name = $3 || '';

#        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }

#        if (length $type and length $name)
#        {
#          $newfield = { flags => $flags, type => $type, name => $name };
#          push @fields, $newfield;
#        }
#      }
#    }
    
#    $classdata{$classname} =  {
                               
#                               line => $line,
#                               flags => $classflags,
#                               methods => [ @methods ],
#                               properties => [ @properties ],
#                               events => [ @events ],
#                               fields => [ @fields ],
#                               classdesc => $classdesc, 
                               
#                              };
#  }

#  for $classname (@classnames)
#  {
#    $c = $classname;
#    @stack = ();
#    while (defined $c and length $c and exists $baseclasses{$c})
#    {
#      push @stack, $c;
#      $c = $baseclasses{$c};
#      #last if defined $c and length $c and exists $virtualprops{$c};
#    }
#    while (@stack > 0)
#    {
#      $c = pop @stack;
#      next if exists $inheritedprops{$c};
#      $c2 = $baseclasses{$c};
#      if (exists $virtualprops{$c2})
#      {
#        $inheritedprops{$c} = [ @{$virtualprops{$c2}} ];
#      }
#      else
#      {
#        $inheritedprops{$c} = [ ];
#        $virtualprops{$c2} = [ ];
#      }
#      if (exists $inheritedprops{$c2} and@{$inheritedprops{$c2}} > 0)
#      {
#        push @{$inheritedprops{$c}}, @{$inheritedprops{$c2}};
#      }
#    }
#  }
  
#  for $classname (@classnames)
#  {
#  }
  
#  $ret =  {

#           classdata => \%classdata, 
#           baseclasses => \%baseclasses, 
#           classnames => \@classnames, 
#           virtualprops => \%virtualprops,
#           inheritedprops => \%inheritedprops

#          };
  
#  return $ret;
#}

#sub buildclass2_constructoutputs
#{
#  my $inputs = shift;
#  #print "inputs=$inputs\n";
#  my %inputs = %{$inputs};

#  my $abstract;
#  my $access;
#  my $baseclass;
#  my $classdesc;
#  my $classflags;
#  my $classname;
#  my $constructorprops;
#  my $data;
#  my $date;
#  my $event;
#  my $field;
#  my $fieldinits;
#  my $fielduninits;
#  my $flags;
#  my $g;
#  my $h;
#  my $header;
#  my $hidden;
#  my $i;
#  my $line;
#  my $method;
#  my $name;
#  my $name2;
#  my $newparam;
#  my $param;
#  my $paramlist;
#  my $paramname;
#  my $params;
#  my $processed;
#  my $prop;
#  my $propinits;
#  my $source;
#  my $statement;
#  my $statements;
#  my $type;
#  my $year;
  
#  my %baseclasses = %{$inputs{'baseclasses'}};
#  my %classdata = %{$inputs{'classdata'}};
  
#  my %h;
  
#  my %inheritedprops = %{$inputs{'inheritedprops'}};
#  my %virtualprops = %{$inputs{'virtualprops'}};
#  my @classnames = @{$inputs{'classnames'}};
  
#  my @events;
#  my @fields;
#  my @inheritedprops;
#  my @methods;
#  my @outputs;
#  my @paramprops;
#  my @properties;
#  my @statements;
#  my @virtualprops;

#  for $classname (@classnames)
#  {
#    $data = $classdata{$classname};
    
#    #print "classname=$classname\n";
#    #print "data=$data\n";
#    #print "data=".(join', ',%{$data})."\n";
    
#    $line = $data->{'line'};
#    $classflags = $data->{'flags'};
#    @methods = @{$data->{'methods'}};
#    @properties = @{$data->{'properties'}};
#    @events = @{$data->{'events'}};
#    @fields = @{$data->{'fields'}};
#    $classdesc = $data->{'classdesc'};
    
#    $baseclass = $baseclasses{$classname};
    
#    %h = build::buildheader_initclass;

#    $h{'_keyorder'} = [ qw(filename date), 'Date Generated', 'Project', 'Written by', 'copyright' ];
#    $h{'Date Generated'} = $h{'date'};
#    $date = build::buildheader_date(1176384854);   # 12 April 2007
#    $date =~ /(\d+)$/;
#    $year = $1;
#    $h{'date'} = $date;
#    $h{'_year'} = $year;
#    $h{'copyright'} = "Copyright © $year ";

#    $h{'Written by'} .= "Richard Sartor";
#    $h{'copyright'} .= "Metaphysics Industries, Inc.";
#    $h{'Project'} = "MetaphysicsIndustries.Build";
#    $h{'_desc'} = "A class that represents a".(($classdesc =~ /^[aeiou]/i) ? 'n' : '')." \"$classdesc\".";
#    $h{'filename'} = "$classname.h";
#    $h = build::buildheader(%h);
#    $h{'filename'} = "$classname.cpp";
#    $g = build::buildheader(%h);

#    $header = '';#"//$line\n";
#    $source = '';
    
#    $header .= $h;
#    $source .= $g;
    
#    $header .= "\n\n\n\n#pragma once\n\n#include \"$baseclass.h\"\n";
#    for $method (@methods)
#    {
#      $flags = $method->{'flags'};
#      next unless $flags =~ /u/;
#      $type = $method->{'type'};
#      next unless $type =~ /\^$/;
#      $type =~ s/\^$//;
#      $header .= "#include \"$type.h\"\n";
#    }
#    for $prop (@properties)
#    {
#      $flags = $prop->{'flags'};
#      next unless $flags =~ /u/;
#      $type = $prop->{'type'};
#      next unless $type =~ /\^$/;
#      $type =~ s/\^$//;
#      $header .= "#include \"$type.h\"\n";
#    }
#    for $event (@events)
#    {
#      $flags = $event->{'flags'};
#      next unless $flags =~ /u/;
#      $type = $event->{'type'};
#      next unless $type =~ /\^$/;
#      $type =~ s/\^$//;
#      $header .= "#include \"$type.h\"\n";
#    }
#    for $field (@fields)
#    {
#      $flags = $field->{'flags'};
#      next unless $flags =~ /u/;
#      $type = $field->{'type'};
#      next unless $type =~ /\^$/;
#      $type =~ s/\^$//;
#      $header .= "#include \"$type.h\"\n";
#    }
#    $header .= "\nusing namespace System;\n\n\n\nnamespace MetaphysicsIndustries { namespace Build {\n";
#    $header .= ";\n\n\n\npublic ref class $classname".(($classflags=~/a/)?' abstract':'')." : $baseclass\n{\n\n";
#    $header .= "public:\n\n\t$classname(void);\n";
    
#    $source .= "\n\n\n\n#include \"StdAfx.h\"\n#include \"$classname.h\"\n\n\n\n";
#    $source .= "namespace MetaphysicsIndustries { namespace Build {\n";
#    $source .= ";\n\n\n\n$classname\:\:$classname\(void)\n{\n";
#    $fieldinits = '';
#    $fielduninits = '';
#    for $field (@fields)
#    {
#      $flags = $field->{'flags'};
#      next unless $flags =~ /i/;
#      $name = $field->{'name'};
#      $type = $field->{'type'};
#      $fieldinits .= "\tthis->$name = gcnew $type\();\n";
#      $fielduninits .= "\n" if length $fielduninits;
#      $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
#      $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
#      $fielduninits .= "\tthis->$name = nullptr;\n";
#    }
#    for $prop (@properties)
#    {
#	    $flags = $prop->{'flags'};
#	    next unless $flags =~ /i/ and $flags =~ /Q/;
#      $name = $prop->{'name'};
#      $type = $prop->{'type'};
#      $name =~ s/^([A-Z])/lc($1)/e;
#      $type =~ s/\^$//;
#      $name = "_$name";
#      $fieldinits .= "\tthis->$name = gcnew $type\();\n";
#      $fielduninits .= "\n" if length $fielduninits;
#      $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
#      $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
#      $fielduninits .= "\tthis->$name = nullptr;\n";
#    }
#    $source .= $fieldinits;
#    $source .= "}\n\n";
    
#    my $constructorprops = 0;
#    #print "classname=$classname\n";
#    #print join"\n",sort keys %inheritedprops;
#    @inheritedprops = @{$inheritedprops{$classname}};
#    @virtualprops = @{$virtualprops{$classname}};
#    @paramprops = ( @virtualprops, @inheritedprops );
#    for $prop (@paramprops)
#    {
#      $flags = $prop->{'flags'};
#      next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#      $constructorprops++
#    }
#    if ($constructorprops > 0)
#    {
#      $header .= "\t$classname(";
#      $source .= "$classname\:\:$classname(";
      
#      $propinits = '';
#      for $i (0..@paramprops-1)
#      {
#        $prop = $paramprops[$i];
#        $flags = $prop->{'flags'};
#        next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#        $name = $prop->{'name'};
#        $type = $prop->{'type'};
        
#        $constructorprops--;
#        $paramname = "initial$name";
        
#        $newparam = "$type $paramname";
#        $newparam .= ', ' if $constructorprops > 0;
#        $header .= $newparam;
#        $source .= $newparam;
#        $propinits .= "\tthis->$name = $paramname;\n";
#      }
#      $header .= ");\n";
#      $source .= ")";
#      if (@inheritedprops > 0)
#      {
#        $source .= " : ".$baseclasses{$classname}."(";
#        for $i (0..@inheritedprops-1)
#        {
#          $prop = $paramprops[$i];
#          $flags = $prop->{'flags'};
#          next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#          $name = $prop->{'name'};
#          $type = $prop->{'type'};
          
#          $paramname = "initial$name";
#          $source .= $paramname;
#          $source .= ', ' if $i < @inheritedprops-1;
#        }
#        $source .= ")";
#      }
#      $source .= "\n{\n$fieldinits";
#      if (@virtualprops > 0)
#      {
#        for $i (0..@virtualprops-1)
#        {
#          $prop = $paramprops[$i];
#          $flags = $prop->{'flags'};
#          next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#          $name = $prop->{'name'};
#          $type = $prop->{'type'};
          
#          $paramname = "initial$name";
          
#          $name2 = $name;
#          $name2 =~ s/^([A-Z])/lc($1)/e;
#          $name2 = "_$name2";

#          $source .= "\tthis->$name2 = $paramname;\n";
#        }
#      }
#      #$source .= "$propinits";
#      $source .= "}\n\n";
#    }
#    $header .= "\tvirtual ~$classname(void);\n\n";
#    $source .= "$classname\:\:~$classname(void)\n{\n$fielduninits}\n\n";

#    for $access ('public', 'protected', 'private')
#    {
#      if ($access ne 'public')
#      {
#        $header .= "$access:\n\n";
#      }
      
#      #methods
#      $processed = 0;
#      for $method (@methods)
#      {
#        $flags = $method->{'flags'};
        
#        $hidden = ( $flags =~ /h/ ? 1 : 0 );
        
#        if ($access eq 'public') { next if $flags =~ /[pr]/ }
#        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
#        $type = $method->{'type'};
#        $name = $method->{'name'};
#        $params = $method->{'params'};
#        $statements = $method->{'statements'};
        
#        $header .= "\t";
        
#        if ($flags =~ /v/) { $header .= 'virtual ' }
#        elsif ($flags =~ /s/) { $header .= 'static ' }
        
#        $header .= "$type $name(" unless $hidden;
#        $source .= "$type $classname\:\:$name(";
        
#        $paramlist = '';
#        for $i (0..@{$params}-1)
#        {
#          my $param = $params->[$i];
#          $type = $param->{'type'};
#          $name = $param->{'name'};
#          $paramlist .= "$type $name";
#          $paramlist .= ', ' if ($i < (@{$params} - 1));
#        }
#        if (@{$params} < 1)
#        {
#          $paramlist = 'void';
#        }
        
#        $header .= $paramlist unless $hidden;
#        $source .= $paramlist;
        
#        unless ($hidden)
#        {      
#          $header .= ")";
#          if ($flags =~ /a/) { $header .= ' abstract' }
#          elsif ($flags =~ /o/) { $header .= ' override' }
#          elsif ($flags =~ /n/) { $header .= ' new' }
#          $header .= ";\n";
#        }

#        $source .= ")\n{\n";
        
#        #process the statements.
#        #for now, we'll be lazy, and split on semicolon.
#        #later, we need to make it indent properly.
        
#        @statements = split/\;/,$statements;
        
#        for $statement (@statements)
#        {
#          next unless length $statement;
#          $source .= "\t$statement;\n";
#        }
        
#        $source .= "}\n\n";
        
#        $processed++;
#      }
#      if ($access eq 'protected')
#      {
#        for $prop (@properties)
#        {
#          $flags = $prop->{'flags'};
          
#          next if $flags =~ /[pr]/;
#          next unless $flags =~ /[CD]/;
          
#          $abstract = ( $flags =~ /a/ ? 1 : 0 );

#          $name = $prop->{'name'};
#          $type = $prop->{'type'};
          
#          if ($flags =~ /C/)
#          {
#            $header .= "\t";
#            if ($flags =~ /v/) { $header .= 'virtual ' }
#            elsif ($flags =~ /s/) { $header .= 'static ' }
#            $header .= "void On${name}Changing(EventArgs^ e);\n";  #CancelEventArgs?
#            $source .= "void $classname\:\:On${name}Changing(EventArgs^ e)\n{\n" unless $abstract;
#            $source .= "\tthis->${name}Changing(this, e);\n}\n\n" unless $abstract;
#          }
#          if ($flags =~ /D/)
#          {
#            $header .= "\t";
#            if ($flags =~ /v/) { $header .= 'virtual ' }
#            elsif ($flags =~ /s/) { $header .= 'static ' }
#            $header .= "void On${name}Changed(EventArgs^ e);\n";
#            $source .= "void $classname\:\:On${name}Changed(EventArgs^ e)\n{\n" unless $abstract;
#            $source .= "\tthis->${name}Changed(this, e);\n}\n\n" unless $abstract;
#          }
#          $processed++;
#        }
#      }
#      $header .= "\n" if ($processed > 0);
        
#      #properties
#      $processed = 0;
#      for $prop (@properties)
#      {
#        $flags = $prop->{'flags'};
        
#        $hidden = ( $flags =~ /h/ ? 1 : 0 );
        
#        if ($access eq 'public') { next if $flags =~ /[pr]/ }
#        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
#        $type = $prop->{'type'};
#        $name = $prop->{'name'};
        
#        $name2 = $name;
#        $name2 =~ s/^([A-Z])/lc($1)/e;
#        $name2 = "_$name2";

#        $header .= "\t";
        
#        if ($flags =~ /v/) { $header .= 'virtual ' }
#        elsif ($flags =~ /s/) { $header .= 'static ' }
        
#        $header .= "property $type $name";
        
#        if ($flags =~ /[GS]/)
#        {
#          $header .= "\n\t{\n";
#          if ($flags =~ /G/)
#          {
#            $header .= "\t\t$type get(void)";
#            $header .= " abstract" if ($flags =~ /a/);
#            $header .= " override" if ($flags =~ /o/);
#            $header .= " new" if ($flags =~ /n/);
#            $header .= ";\n";
#            if ($flags !~ /a/ and not $hidden)
#            {
#              $source .= "$type $classname\:\:$name\:\:get(void)\n{\n";
#              $source .= "\treturn this->$name2;\n" if ($flags =~ /Q/);
#              $source .= "}\n\n";
#            }
#          }
#          if ($flags =~ /S/)
#          {
#            $header .= "\t\tvoid set($type new$name)";
#            $header .= " abstract" if ($flags =~ /a/);
#            $header .= " override" if ($flags =~ /o/);
#            $header .= " new" if ($flags =~ /n/);
#            $header .= ";\n";
#            if ($flags !~ /a/ and not $hidden)
#            {
#              $source .= "void $classname\:\:$name\:\:set($type new$name)\n{\n";
#              if ($flags =~ /Q/)
#              {
#                $source .= "\tif (this->$name2 != new$name)\n\t{\n";
#                $source .= "\t\tthis->On${name}Changing(gcnew EventArgs());\n\n" if $flags =~ /C/;
#                $source .= "\t\tthis->$name2 = new$name;\n";
#                $source .= "\n\t\tthis->On${name}Changed(gcnew EventArgs());\n" if $flags =~ /D/;
#                $source .= "\t}\n";
#              }
#              $source .= "}\n\n";
#            }
#          }
#          $header .= "\t}";
#        }
#        else
#        {
#          $header .= ';';
#        }
#        $header .= "\n";
#        $processed++;
#      }
#      $header .= "\n" if ($processed > 0);
      
#      #events
#      $processed = 0;
#      for $event (@events)
#      {
#        $flags = $event->{'flags'};
        
#        if ($access eq 'public') { next if $flags =~ /[pr]/ }
#        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
#        $type = $prop->{'type'};
#        $name = $prop->{'name'};
        
#        $header .= "\t";
        
#        if ($flags =~ /v/) { $header .= 'virtual ' }
#        elsif ($flags =~ /s/) { $header .= 'static ' }
        
#        $header .= "event $type $name;\n";
#        $processed++;
#      }
#      if ($access eq 'public')
#      {
#        for $prop (@properties)
#        {
#          $flags = $prop->{'flags'};
          
#          next if $flags =~ /[pr]/;
#          next unless $flags =~ /[CD]/;

#          $name = $prop->{'name'};
          
#          if ($flags =~ /C/)
#          {
#            $header .= "\t";
#            if ($flags =~ /v/) { $header .= 'virtual ' }
#            elsif ($flags =~ /s/) { $header .= 'static ' }
#            $header .= "event EventHandler^ ${name}Changing;\n"; #CancelEventHandler?
#          }
#          if ($flags =~ /D/)
#          {
#            $header .= "\t";
#            if ($flags =~ /v/) { $header .= 'virtual ' }
#            elsif ($flags =~ /s/) { $header .= 'static ' }
#            $header .= "event EventHandler^ ${name}Changed;\n";
#          }
#          $processed++;
#        }
#      }
#      $header .= "\n" if ($processed > 0);
        
#      #fields
#      $processed = 0;
#      for $field (@fields)
#      {
#        $flags = $field->{'flags'};
        
#        if ($access eq 'public') { next if $flags =~ /[pr]/ }
#        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
#        $type = $prop->{'type'};
#        $name = $prop->{'name'};
        
#        $header .= "\t";
        
#        if ($flags =~ /v/) { $header .= 'virtual ' }
#        elsif ($flags =~ /s/) { $header .= 'static ' }
        
#        $header .= "$type $name;\n";
#        $processed++;
#      }
#      if ($access eq 'private')
#      {
#        for $prop (@properties)
#        {
#          $flags = $prop->{'flags'};
          
#          next if $flags =~ /[pr]/;
#          next unless $flags =~ /Q/;

#          $name = $prop->{'name'};
#          $type = $prop->{'type'};
#          $name2 = $name;
#          $name2 =~ s/^([A-Z])/lc($1)/e;
#          $name2 = "_$name2";

#          $header .= "\t$type\t$name2;\n";        
#          $processed++;
#        }
#      }
#      $header .= "\n" if ($processed > 0);
#    }

#    $header .= "};\n\n\n\n} }\n\n\n\n";
#    $source .= "} }\n\n\n\n";
    
#    push @outputs, { header => $header, source =>$source, classname => $classname };
#  }
  
#  return \@outputs;
#}

$outputs = build::buildclass2_constructoutputs($inputs);

#for $classname (@classnames)
#{
#  $data = $classdata{$classname};
#  
#  #print "classname=$classname\n";
#  #print "data=$data\n";
#  #print "data=".(join', ',%{$data})."\n";
#  
#  $line = $data->{'line'};
#  $classflags = $data->{'flags'};
#  @methods = @{$data->{'methods'}};
#  @properties = @{$data->{'properties'}};
#  @events = @{$data->{'events'}};
#  @fields = @{$data->{'fields'}};
#  
#  $baseclass = $baseclasses{$classname};
#  
#  %h = build::buildheader_initclass;
#
#  $h{'_keyorder'} = [ qw(filename date), 'Date Generated', 'Project', 'Written by', 'copyright' ];
#  $h{'Date Generated'} = $h{'date'};
#  $date = build::buildheader_date(1176384854);   # 12 April 2007
#  $date =~ /(\d+)$/;
#  $year = $1;
#  $h{'date'} = $date;
#  $h{'_year'} = $year;
#  $h{'copyright'} = "Copyright © $year ";
#
#  $h{'Written by'} .= "Richard Sartor";
#  $h{'copyright'} .= "Metaphysics Industries, Inc.";
#  $h{'Project'} = "MetaphysicsIndustries.Build";
#  $h{'_desc'} = "A class that represents a".(($classdesc =~ /^[aeiou]/i) ? 'n' : '')." \"$classdesc\".";
#  $h{'filename'} = "$classname.h";
#  $h = build::buildheader(%h);
#  $h{'filename'} = "$classname.cpp";
#  $g = build::buildheader(%h);
#
#  $header = '';#"//$line\n";
#  $source = '';
#  
#  $header .= $h;
#  $source .= $g;
#  
#  $header .= "\n\n\n\n#pragma once\n\n#include \"$baseclass.h\"\n";
#  for $method (@methods)
#  {
#    $flags = $method->{'flags'};
#    next unless $flags =~ /u/;
#    $type = $method->{'type'};
#    next unless $type =~ /\^$/;
#    $type =~ s/\^$//;
#    $header .= "#include \"$type.h\"\n";
#  }
#  for $prop (@properties)
#  {
#    $flags = $prop->{'flags'};
#    next unless $flags =~ /u/;
#    $type = $prop->{'type'};
#    next unless $type =~ /\^$/;
#    $type =~ s/\^$//;
#    $header .= "#include \"$type.h\"\n";
#  }
#  for $event (@events)
#  {
#    $flags = $event->{'flags'};
#    next unless $flags =~ /u/;
#    $type = $event->{'type'};
#    next unless $type =~ /\^$/;
#    $type =~ s/\^$//;
#    $header .= "#include \"$type.h\"\n";
#  }
#  for $field (@fields)
#  {
#    $flags = $field->{'flags'};
#    next unless $flags =~ /u/;
#    $type = $field->{'type'};
#    next unless $type =~ /\^$/;
#    $type =~ s/\^$//;
#    $header .= "#include \"$type.h\"\n";
#  }
#  $header .= "\nusing namespace System;\n\n\n\nnamespace MetaphysicsIndustries { namespace Build {\n";
#  $header .= ";\n\n\n\npublic ref class $classname".(($classflags=~/a/)?' abstract':'')." : $baseclass\n{\n\n";
#  $header .= "public:\n\n\t$classname(void);\n";
#  
#  $source .= "\n\n\n\n#include \"StdAfx.h\"\n#include \"$classname.h\"\n\n\n\n";
#  $source .= "namespace MetaphysicsIndustries { namespace Build {\n";
#  $source .= ";\n\n\n\n$classname\:\:$classname\(void)\n{\n";
#  $fieldinits = '';
#  $fielduninits = '';
#  for $field (@fields)
#  {
#    $flags = $field->{'flags'};
#    next unless $flags =~ /i/;
#    $name = $field->{'name'};
#    $type = $field->{'type'};
#    $fieldinits .= "\tthis->$name = gcnew $type\();\n";
#    $fielduninits .= "\n" if length $fielduninits;
#    $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
#    $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
#    $fielduninits .= "\tthis->$name = nullptr;\n";
#  }
#  for $prop (@properties)
#  {
#    $flags = $prop->{'flags'};
#    next unless $flags =~ /i/ and $flags =~ /Q/;
#    $name = $prop->{'name'};
#    $type = $prop->{'type'};
#    $name =~ s/^([A-Z])/lc($1)/e;
#    $type =~ s/\^$//;
#    $name = "_$name";
#    $fieldinits .= "\tthis->$name = gcnew $type\();\n";
#    $fielduninits .= "\n" if length $fielduninits;
#    $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
#    $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
#    $fielduninits .= "\tthis->$name = nullptr;\n";
#  }
#  $source .= $fieldinits;
#  $source .= "}\n\n";
#  
#  my $constructorprops = 0;
#  @inheritedprops = @{$inheritedprops{$classname}};
#  @virtualprops = @{$virtualprops{$classname}};
#  @paramprops = ( @virtualprops, @inheritedprops );
#  for $prop (@paramprops)
#  {
#    $flags = $prop->{'flags'};
#    next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#    $constructorprops++
#  }
#  if ($constructorprops > 0)
#  {
#    $header .= "\t$classname(";
#    $source .= "$classname\:\:$classname(";
#    
#    $propinits = '';
#    for $i (0..@paramprops-1)
#    {
#      $prop = $paramprops[$i];
#      $flags = $prop->{'flags'};
#      next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#      $name = $prop->{'name'};
#      $type = $prop->{'type'};
#      
#      $constructorprops--;
#      $paramname = "initial$name";
#      
#      $newparam = "$type $paramname";
#      $newparam .= ', ' if $constructorprops > 0;
#      $header .= $newparam;
#      $source .= $newparam;
#      $propinits .= "\tthis->$name = $paramname;\n";
#    }
#    $header .= ");\n";
#    $source .= ")";
#    if (@inheritedprops > 0)
#    {
#      $source .= " : ".$baseclasses{$classname}."(";
#      for $i (0..@inheritedprops-1)
#      {
#        $prop = $paramprops[$i];
#        $flags = $prop->{'flags'};
#        next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#        $name = $prop->{'name'};
#        $type = $prop->{'type'};
#        
#        $paramname = "initial$name";
#        $source .= $paramname;
#        $source .= ', ' if $i < @inheritedprops-1;
#      }
#      $source .= ")";
#    }
#    $source .= "\n{\n$fieldinits";
#    if (@virtualprops > 0)
#    {
#      for $i (0..@virtualprops-1)
#      {
#        $prop = $paramprops[$i];
#        $flags = $prop->{'flags'};
#        next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
#        $name = $prop->{'name'};
#        $type = $prop->{'type'};
#        
#        $paramname = "initial$name";
#        
#        $name2 = $name;
#        $name2 =~ s/^([A-Z])/lc($1)/e;
#        $name2 = "_$name2";
#
#        $source .= "\tthis->$name2 = $paramname;\n";
#      }
#    }
#    #$source .= "$propinits";
#    $source .= "}\n\n";
#  }
#  $header .= "\tvirtual ~$classname(void);\n\n";
#  $source .= "$classname\:\:~$classname(void)\n{\n$fielduninits}\n\n";
#
#  for $access ('public', 'protected', 'private')
#  {
#    if ($access ne 'public')
#    {
#      $header .= "$access:\n\n";
#    }
#    
#    #methods
#    $processed = 0;
#    for $method (@methods)
#    {
#      $flags = $method->{'flags'};
#      
#      $hidden = ( $flags =~ /h/ ? 1 : 0 );
#      
#      if ($access eq 'public') { next if $flags =~ /[pr]/ }
#      elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#      elsif ($access eq 'private') { next if $flags !~ /r/ }
#      
#      $type = $method->{'type'};
#      $name = $method->{'name'};
#      $params = $method->{'params'};
#      $statements = $method->{'statements'};
#      
#      $header .= "\t";
#      
#      if ($flags =~ /v/) { $header .= 'virtual ' }
#      elsif ($flags =~ /s/) { $header .= 'static ' }
#      
#      $header .= "$type $name(" unless $hidden;
#      $source .= "$type $classname\:\:$name(";
#      
#      $paramlist = '';
#      for $i (0..@{$params}-1)
#      {
#        my $param = $params->[$i];
#        $type = $param->{'type'};
#        $name = $param->{'name'};
#        $paramlist .= "$type $name";
#        $paramlist .= ', ' if ($i < (@{$params} - 1));
#      }
#      if (@{$params} < 1)
#      {
#        $paramlist = 'void';
#      }
#      
#      $header .= $paramlist unless $hidden;
#      $source .= $paramlist;
#      
#      unless ($hidden)
#      {      
#        $header .= ")";
#        if ($flags =~ /a/) { $header .= ' abstract' }
#        elsif ($flags =~ /o/) { $header .= ' override' }
#        elsif ($flags =~ /n/) { $header .= ' new' }
#        $header .= ";\n";
#      }
#
#      $source .= ")\n{\n";
#      
#      #process the statements.
#      #for now, we'll be lazy, and split on semicolon.
#      #later, we need to make it indent properly.
#      
#      @statements = split/\;/,$statements;
#      
#      for $statement (@statements)
#      {
#        next unless length $statement;
#        $source .= "\t$statement;\n";
#      }
#      
#      $source .= "}\n\n";
#      
#      $processed++;
#    }
#    if ($access eq 'protected')
#    {
#      for $prop (@properties)
#      {
#        $flags = $prop->{'flags'};
#        
#        next if $flags =~ /[pr]/;
#        next unless $flags =~ /[CD]/;
#        
#        $abstract = ( $flags =~ /a/ ? 1 : 0 );
#
#        $name = $prop->{'name'};
#        $type = $prop->{'type'};
#        
#        if ($flags =~ /C/)
#        {
#          $header .= "\t";
#          if ($flags =~ /v/) { $header .= 'virtual ' }
#          elsif ($flags =~ /s/) { $header .= 'static ' }
#          $header .= "void On${name}Changing(EventArgs^ e);\n";  #CancelEventArgs?
#          $source .= "void $classname\:\:On${name}Changing(EventArgs^ e)\n{\n" unless $abstract;
#          $source .= "\tthis->${name}Changing(this, e);\n}\n\n" unless $abstract;
#        }
#        if ($flags =~ /D/)
#        {
#          $header .= "\t";
#          if ($flags =~ /v/) { $header .= 'virtual ' }
#          elsif ($flags =~ /s/) { $header .= 'static ' }
#          $header .= "void On${name}Changed(EventArgs^ e);\n";
#          $source .= "void $classname\:\:On${name}Changed(EventArgs^ e)\n{\n" unless $abstract;
#          $source .= "\tthis->${name}Changed(this, e);\n}\n\n" unless $abstract;
#        }
#        $processed++;
#      }
#    }
#    $header .= "\n" if ($processed > 0);
#      
#    #properties
#    $processed = 0;
#    for $prop (@properties)
#    {
#      $flags = $prop->{'flags'};
#      
#      $hidden = ( $flags =~ /h/ ? 1 : 0 );
#      
#      if ($access eq 'public') { next if $flags =~ /[pr]/ }
#      elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#      elsif ($access eq 'private') { next if $flags !~ /r/ }
#      
#      $type = $prop->{'type'};
#      $name = $prop->{'name'};
#      
#      $name2 = $name;
#      $name2 =~ s/^([A-Z])/lc($1)/e;
#      $name2 = "_$name2";
#
#      $header .= "\t";
#      
#      if ($flags =~ /v/) { $header .= 'virtual ' }
#      elsif ($flags =~ /s/) { $header .= 'static ' }
#      
#      $header .= "property $type $name";
#      
#      if ($flags =~ /[GS]/)
#      {
#        $header .= "\n\t{\n";
#        if ($flags =~ /G/)
#        {
#          $header .= "\t\t$type get(void)";
#          $header .= " abstract" if ($flags =~ /a/);
#          $header .= " override" if ($flags =~ /o/);
#          $header .= " new" if ($flags =~ /n/);
#          $header .= ";\n";
#          if ($flags !~ /a/ and not $hidden)
#          {
#            $source .= "$type $classname\:\:$name\:\:get(void)\n{\n";
#            $source .= "\treturn this->$name2;\n" if ($flags =~ /Q/);
#            $source .= "}\n\n";
#          }
#        }
#        if ($flags =~ /S/)
#        {
#          $header .= "\t\tvoid set($type new$name)";
#          $header .= " abstract" if ($flags =~ /a/);
#          $header .= " override" if ($flags =~ /o/);
#          $header .= " new" if ($flags =~ /n/);
#          $header .= ";\n";
#          if ($flags !~ /a/ and not $hidden)
#          {
#            $source .= "void $classname\:\:$name\:\:set($type new$name)\n{\n";
#            if ($flags =~ /Q/)
#            {
#              $source .= "\tif (this->$name2 != new$name)\n\t{\n";
#              $source .= "\t\tthis->On${name}Changing(gcnew EventArgs());\n\n" if $flags =~ /C/;
#              $source .= "\t\tthis->$name2 = new$name;\n";
#              $source .= "\n\t\tthis->On${name}Changed(gcnew EventArgs());\n" if $flags =~ /D/;
#              $source .= "\t}\n";
#            }
#            $source .= "}\n\n";
#          }
#        }
#        $header .= "\t}";
#      }
#      else
#      {
#        $header .= ';';
#      }
#      $header .= "\n";
#      $processed++;
#    }
#    $header .= "\n" if ($processed > 0);
#    
#    #events
#    $processed = 0;
#    for $event (@events)
#    {
#      $flags = $event->{'flags'};
#      
#      if ($access eq 'public') { next if $flags =~ /[pr]/ }
#      elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#      elsif ($access eq 'private') { next if $flags !~ /r/ }
#      
#      $type = $prop->{'type'};
#      $name = $prop->{'name'};
#      
#      $header .= "\t";
#      
#      if ($flags =~ /v/) { $header .= 'virtual ' }
#      elsif ($flags =~ /s/) { $header .= 'static ' }
#      
#      $header .= "event $type $name;\n";
#      $processed++;
#    }
#    if ($access eq 'public')
#    {
#      for $prop (@properties)
#      {
#        $flags = $prop->{'flags'};
#        
#        next if $flags =~ /[pr]/;
#        next unless $flags =~ /[CD]/;
#
#        $name = $prop->{'name'};
#        
#        if ($flags =~ /C/)
#        {
#          $header .= "\t";
#          if ($flags =~ /v/) { $header .= 'virtual ' }
#          elsif ($flags =~ /s/) { $header .= 'static ' }
#          $header .= "event EventHandler^ ${name}Changing;\n"; #CancelEventHandler?
#        }
#        if ($flags =~ /D/)
#        {
#          $header .= "\t";
#          if ($flags =~ /v/) { $header .= 'virtual ' }
#          elsif ($flags =~ /s/) { $header .= 'static ' }
#          $header .= "event EventHandler^ ${name}Changed;\n";
#        }
#        $processed++;
#      }
#    }
#    $header .= "\n" if ($processed > 0);
#      
#    #fields
#    $processed = 0;
#    for $field (@fields)
#    {
#      $flags = $field->{'flags'};
#      
#      if ($access eq 'public') { next if $flags =~ /[pr]/ }
#      elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
#      elsif ($access eq 'private') { next if $flags !~ /r/ }
#      
#      $type = $prop->{'type'};
#      $name = $prop->{'name'};
#      
#      $header .= "\t";
#      
#      if ($flags =~ /v/) { $header .= 'virtual ' }
#      elsif ($flags =~ /s/) { $header .= 'static ' }
#      
#      $header .= "$type $name;\n";
#      $processed++;
#    }
#    if ($access eq 'private')
#    {
#      for $prop (@properties)
#      {
#        $flags = $prop->{'flags'};
#
#        next if $flags =~ /[pr]/;
#        next unless $flags =~ /Q/;
#
#        $name = $prop->{'name'};
#        $type = $prop->{'type'};
#        $name2 = $name;
#        $name2 =~ s/^([A-Z])/lc($1)/e;
#        $name2 = "_$name2";
#
#        $header .= "\t$type\t$name2;\n";        
#        $processed++;
#      }
#    }
#    $header .= "\n" if ($processed > 0);
#  }
#
#  $header .= "};\n\n\n\n} }\n\n\n\n";
#  $source .= "} }\n\n\n\n";
#  
#  push @outputs, { header => $header, source =>$source };
#}

#print "outputs=$outputs\n";
for $output (@$outputs)
{
  my $header = $output->{'header'};
  my $source = $output->{'source'};
  my $classname = $output->{'classname'};
  
  if ($output_to_files)
  {
    open FILE, ">$classname.h" or die "Can't open \">$classname.h\": $!\n";
    print FILE $header;
    close FILE;
    
    open FILE, ">$classname.cpp" or die "Can't open \">$classname.cpp\": $!\n";
    print FILE $source;
    close FILE;

    print "generated $classname.\n";
  }
  else
  {
    print "$header\n\n";
    print "$source\n\n";
    
    $classcount = 2 unless defined $classcount;
    $classcount--;
    last unless $classcount > 0;
  }
}