#!/usr/bin/perl
# by Richard Sartor

use CGI;
#use izrik;

package build;

# special keys:
#  _noname => [ list_of strings ]
#  _keyorder => [ list_of_keys ]    other keys are printed in arbitrary order
#  _clean => true, 1, non-zero, etc. to CGI::escapeHTML the data such that additional HTML characters don't affect character counts
#
#  _desc => description (special formatting)
#
# typical no-name keys
#  copyright => string (usually company name and year from builderheader_date)
#  date => string (usually returned from builderheader_date)
#
# other keys matching the format /^[ a-zA-Z]+$/ are printed as $key: $value

sub buildheader
{
  my %hash = @_;
  my $out = '';
  my @nonames = (@{$hash{'_noname'}});
  my @keyorder = (@{$hash{'_keyorder'}});
  my @keys = ();
  my @b = keys %hash;
  my $clean = $hash{'_clean'} || '';
  %keyhash = ();
  for my $x (@b)
  {
    $keyhash{$x} = 1 if $x =~ /^[ a-zA-Z]+$/;
  }
  for $x (@keyorder)
  {
    if (exists $keyhash{$x})
    {
      delete $keyhash{$x};
      push @keys, $x;
    }
  }
  push @keys, keys %keyhash;
  %keyhash = ();
  for $x (@nonames)
  {
    $keyhash{$x} = 1;
  }

  $out .= "/".('*'x77)."\n";
  $out .= sprintf(" *  %-73s*\n", '');
  if ($clean) { $out = CGI::escapeHTML($out) }  #  I don't think HTML worries about the asterisk, but just in case...
  my $prefix = ' *  ';
  my $suffix = "*\n";
  if ($clean) { $prefix = CGI::escapeHTML($prefix); $suffix = CGI::escapeHTML($suffix); }
  my $s;
  for my $key (@keys)
  {
    if (exists $keyhash{$key})
    {
      # no-name format
      $s = sprintf('%-73s', $hash{$key});
    }
    else
    {
      # default format
      my $c;
      my $s2;
      $c = 73;
      $s2 = "$key\: ";
      $c -= length $s2;
      $s = $s2 . sprintf("\%-${c}s", $hash{$key});
    }

    if ($clean) { $s = CGI::escapeHTML($s) }

    $s = $prefix . $s . $suffix;

    $out .= $s;
  }

  if (exists $hash{'_desc'} and length $hash{'_desc'} and $hash{'_desc'} !~ /^\s*$/)
  {
    my $desc;
    my @words;
    my $firstline;
    my $lines;

    $out .= $prefix . (sprintf('%-73s', ' ')) . $suffix;

    $desc = $hash{'_desc'};
    $desc =~ s/^\s+//g;
    $desc =~ s/\s+$//g;
    @words = split/\s+/, $desc;

    #$firstline = substr($prefix, 0, 3);#' * ';
    $firstline = '';
    while (scalar(@words) and length($firstline.' '.$words[0]) < 72)
    {
      $firstline .= ' ';
      $firstline .= shift(@words);
    }
    if (scalar(@words) and $firstline eq '' and length($firstline.' '.$words[0]) >= 72)
    {
      $firstline .= ' ';
      $firstline .= shift(@words);
    }
    $firstline = sprintf('%-73s ', $firstline);

    if ($clean) { $firstline = CGI::escapeHTML($firstline); }

    $lines = substr($prefix, 0, -1) . $firstline . $suffix;

    while (scalar(@words))
    {
      #my $line = ' *   ';
      my $line;
      $line = ' ';
      while (scalar(@words) and length($line.' '.$words[0]) < 70)
      {
        $line .= ' ';
        $line .= shift @words;
      }
      if (scalar(@words) and $line eq ' ' and length($line.' '.$words[0]) >= 70)
      {
        $line .= ' ';
        $line .= shift @words;
      }
      $line = sprintf("%-72s ", $line);

      if ($clean) { $line = CGI::escapeHTML($line); }

      $lines .= $prefix . $line . $suffix;
    }

    $out .= $lines;

  }

  $out .= $prefix . (sprintf('%-73s', ' ')) . $suffix;

  $s = " ".('*'x77)."\/";

  if ($clean) { $s = CGI::escapeHTML($s); }

  $out .= $s;
}

sub buildheader_init
{
}

sub buildheader_initclass
{
  my %hash;
  $hash{'_noname'} = [ qw(filename date copyright) ];
  $hash{'_keyorder'} = [ qw(filename date Project), 'Written by', 'copyright' ];
  my $date;
  $date = buildheader_date();
  my $year;
  $date =~ /(\d+)$/;
  $year = $1;
  $hash{'date'} = $date;
  $hash{'_year'} = $year;
  $hash{'copyright'} = "Copyright © $year ";

  return %hash;
}

sub buildheader_date
{
  my @b = localtime(shift || time);
  my @months = qw(January February March April May June July August September October November December);
  return "$b[3] $months[$b[4]] ".($b[5]+1900);
}

sub buildproperty
{
  my %hash = @_;
  my $name = $hash{'name'};
  my $type = $hash{'type'};
  my $class = $hash{'class'};
  my $tabindent = $hash{'tabindent'} || 1;
  my $virtual = $hash{'virtual'} || '';
  my $get = $hash{'get'} || '';
  my $getvirtual = $hash{'getvirtual'} || '';
  my $getabstract = $hash{'getabstract'} || '';
  my $getsealed = $hash{'getsealed'} || '';
  my $set = $hash{'set'} || '';
  my $setvirtual = $hash{'setvirtual'} || '';
  my $setabstract = $hash{'setabstract'} || '';
  my $setsealed = $hash{'setsealed'} || '';
  my $addchangeevent = $hash{'addchangeevent'} || '';
  my $populate = $hash{'populate'} || '';
  my $clean = $hash{'_clean'} || '';
  my $htmlformat = $hash{'_htmlformat'} || '';
  my $returnhash = $hash{'_returnhash'} || '';

  my $cleanname = CGI::escapeHTML($name);
  my $cleantype = CGI::escapeHTML($type);
  my $cleanclass = CGI::escapeHTML($class);
  
  my $formattype = build_formatidentifiers($type);
  my $formatcleantype = build_formatidentifiers($cleantype);
  
  my $nameout;
  my $typeout;
  my $classout;
  
  if ($clean and $htmlformat) { $typeout = $formatcleantype }
  elsif ($clean) { $typeout = $cleantype }
  elsif ($htmlformat) { $typeout = $formattype }
  else { $typeout = $type }

  if ($clean) { $nameout = $cleanname }
  else { $nameout = $name }

  if ($clean) { $classout = $cleanclass }
  else { $classout = $class }
  
  my $indent;
  my $lessindent;
  
  $tabindent =~ /^\D*(\d+)/;
  $indent = int($1) || 0;
  $lessindent = ($indent > 0 ? $indent-1 : 0);
  $indent = "\t"x$indent;
  $lessindent = "\t"x$lessindent;
  
  my $memberdecl = '';
  my $propdecl = '';
  my @propbodies = ();
  my $chevent = '';
  my $chmethoddecl = '';
  my $chmethodbody = '';
  
  my $public = '';
  my $protected = '';
  my $methods = '';
  
  my $keyword = "<span class=\"keyword\">";
  my $keywordout = '';
  if ($htmlformat) { $keywordout = $keyword }
  my $simpletype = "<span class=\"simpletype\">";
  my $simpletypeout = '';
  if ($htmlformat) { $simpletypeout = $simpletype }
  my $endspan = "</span>";
  my $endspanout = '';
  if ($htmlformat) { $endspanout = $endspan }
  
  my $membername = '';
  my $cleanmembername = '';
  my $membernameout = '';

  $membername = lc($name);
  $membername =~ /([\t \w]+)$/;
  $membername = $1;
  $membername =~ s/\W//g;
  if ($membername eq $name) { $membername = "_$membername" }
  $cleanmembername = CGI::escapeHTML($membername);
  if ($clean) { $membernameout .= $cleanmembername }
  else { $membernameout .= $membername }
  
  #### memberdecl ####
  
  if ($populate)
  {
    $memberdecl .= $indent;
    $memberdecl .= $typeout;
    $memberdecl .= "\t";
    $memberdecl .= $membernameout;    
    $memberdecl .= ";";
  }

  #### propdecl ####
  
  $propdecl .= $indent;
  
  if ($virtual)
  {
    if ($htmlformat) { $propdecl .= $keyword }
    $propdecl .= 'virtual';
    if ($htmlformat) { $propdecl .= $endspan }
    $propdecl .= ' ';
  }
  if ($htmlformat) { $propdecl .= $keyword }
  $propdecl .= 'property';
  if ($htmlformat) { $propdecl .= $endspan }
  $propdecl .= ' ';
  $propdecl .= $typeout;
  $propdecl .= ' ';
  $propdecl .= $nameout;
  
  if ($get or $set) { $propdecl .= "\n$indent\{\n"; }
  if ($get)
  {
    $propdecl .= "$indent\t";
    if ($getvirtual)
    {
      if ($htmlformat) { $propdecl .= $keyword }
      $propdecl .= "virtual";
      if ($htmlformat) { $propdecl .= $endspan }
      $propdecl .= " ";
    }
    $propdecl .= $typeout;
    $propdecl .= " get(";
    if ($htmlformat) { $propdecl .= $simpletype }
    $propdecl .= "void";
    if ($htmlformat) { $propdecl .= $endspan }
    $propdecl .= ")";
    if ($getabstract)
    {
      $propdecl .= " ";
      if ($htmlformat) { $propdecl .= $keyword }
      $propdecl .= "abstract";
      if ($htmlformat) { $propdecl .= $endspan }
    }
    if ($getsealed)
    {
      $propdecl .= " ";
      if ($htmlformat) { $propdecl .= $keyword }
      $propdecl .= "sealed";
      if ($htmlformat) { $propdecl .= $endspan }
    }
    $propdecl .= ";\n";
  }
  if ($set)
  {
    $propdecl .= "$indent\t";
    if ($setvirtual)
    {
      if ($htmlformat) { $propdecl .= $keyword }
      $propdecl .= "virtual";
      if ($htmlformat) { $propdecl .= $endspan }
      $propdecl .= " ";
    }
    if ($htmlformat) { $propdecl .= $simpletype }
    $propdecl .= "void";
    if ($htmlformat) { $propdecl .= $endspan }
    $propdecl .= " set(";
    $propdecl .= $typeout;
    $propdecl .= ")";
    if ($setabstract)
    {
      $propdecl .= " ";
      if ($htmlformat) { $propdecl .= $keyword }
      $propdecl .= "abstract";
      if ($htmlformat) { $propdecl .= $endspan }
    }
    if ($setsealed)
    {
      $propdecl .= " ";
      if ($htmlformat) { $propdecl .= $keyword }
      $propdecl .= "sealed";
      if ($htmlformat) { $propdecl .= $endspan }
    }
    $propdecl .= ";\n";
  }
  if ($get or $set) { $propdecl .= "$indent}"; }
  else { $propdecl .= ";"; }

  #### propbodies ####
  
  my %hash2;
  my $getbody;
  my $setbody;
  
  if ($get and !$getabstract)
  {
    %hash2 =
      (
        type => $type,
        name => $class . '::' . $name . '::get',
        virtual => $getvirtual,
        abstract => $getabstract,
        sealed => $getsealed,
        _clean => $clean,
        _htmlformat => $htmlformat,
        _dodeclaration => 0,
        _dofulldef => 1,
        _docompounddeclfull => 0,
      );
      
    $getbody = build::buildfunction(%hash2);
    
    if ($populate)
    {
      $getbody =~ s/\s+\}\s*$//;
      $getbody .= "\n\t" . $keywordout . 'return' . $endspanout . ' ' . $keywordout . (CGI::escapeHTML('this->')) . $endspanout . "$membernameout;\n}";
    }
    
    push @propbodies, $getbody;
  }
  
  my $setparamname;
  if ($set and !$setabstract)
  {
    my $param = '';
    my $param2 = '';
    my $cleanparam;
    my $paramout;
    $param = "_$membername";
    $setparamname = $param;
    $param2 .= $type;
    $param2 .= " $param";
    $cleanparam = CGI::escapeHTML($param);
    my $formatparam = build_formatidentifiers($param);
    my $formatcleanparam = build_formatidentifiers($cleanparam);
    if ($clean and $htmlformat) { $paramout = $formatcleanparam }
    elsif ($clean) { $paramout = $cleanparam }
    elsif ($htmlformat) { $paramout = $formatparam }
    else { $paramout = $param }
    
    %hash2 =
      (
        type => 'void',
        name => $class . '::' . $name . '::set',
        virtual => $setvirtual,
        abstract => $setabstract,
        sealed => $setsealed,
        params => [ $param2 ],
        _clean => $clean,
        _htmlformat => $htmlformat,
        _dodeclaration => 0,
        _dofulldef => 1,
        _docompounddeclfull => 0,
      );
    
    $setbody = build::buildfunction(%hash2);
    
    if ($populate)
    {
      $setbody =~ s/\s+\}\s*$//;
      $setbody .= "\n\t" . $keywordout . 'if' . $endspanout . " (";
      $setbody .= $keywordout . 'this' .$endspanout;
      $setbody .= "->$membernameout != $paramout)\n";
      $setbody .= "\t{\n\t\t" . $keywordout . 'this' . $endspanout;
      $setbody .= "->$membernameout = $paramout;\n";
      if ($addchangeevent)
      {
        $setbody .= "\n\t\t" . $keywordout . 'this' . $endspanout;
        $setbody .= "->On${nameout}Changed(" . $keywordout . 'gcnew' . $endspanout;
        $setbody .= " EventArgs);\n";
      }
      
      $setbody .= "\t}\n}";
    }
    
    push @propbodies, $setbody;
  }
  
  #### chevent ####
  
  if ($set and $addchangeevent)
  {  
    $chevent .= "$indent";
    if ($htmlformat) { $chevent .= $keyword }
    $chevent .= 'event';
    if ($htmlformat) { $chevent .= $endspan }
    $chevent .= " EventHandler^\t";
    $chevent .= $nameout;
    $chevent .= "Changed;";
  }
  
  #### chmethoddecl ####
  
  if ($set and $addchangeevent)
  {
    $chmethoddecl .= "$indent";
    if ($htmlformat) { $chmethoddecl .= $keyword }
    $chmethoddecl .= "virtual";
    if ($htmlformat) { $chmethoddecl .= $endspan }
    $chmethoddecl .= " ";
    if ($htmlformat) { $chmethoddecl .= $simpletype }
    $chmethoddecl .= "void";
    if ($htmlformat) { $chmethoddecl .= $endspan }
    $chmethoddecl .= " On";
    $chmethoddecl .= $nameout;
    $chmethoddecl .= "Changed(EventArgs^);";
  }

  #### chmethodbody ####
  
  if ($set and $addchangeevent)
  {
    $chmethodbody .= $simpletypeout . "void" . $endspanout . " $classout\:\:On${nameout}Changed(EventArgs^ e)\n";
    $chmethodbody .= "{\n\t" . $keywordout . 'this' . $endspanout . "->${nameout}Changed(";
    $chmethodbody .= $keywordout . 'this' . $endspanout . ", e);\n}";
  }

  if ($returnhash)
  {
    my %ret = 
      (
         memberdecl => $memberdecl,
         propdecl => $propdecl,
         propbodies => \@propbodies,
         chevent => $chevent,
         chmethoddecl => $chmethoddecl,
         chmethodbody => $chmethodbody,
         
         membername => $membername,
         setparamname => $setparamname,
      );
    return \%ret;
  }

  return ( $memberdecl, $propdecl, \@propbodies, $chevent, $chmethoddecl, $chmethodbody   ,   $membername, $setparamname);
}

sub buildfunction
{
  my %hash = @_;
  
  my $type = $hash{'type'};
  my $name = $hash{'name'};
  
  $type =~ s/^\s+//g;
  $type =~ s/\s*$//g;
  $name =~ s/^\s+//g;
  $name =~ s/\s+$//g;
  
  my $cleantype = CGI::escapeHTML($type);
  my $cleanname = CGI::escapeHTML($name);
  
  my $tabindent = $hash{'tabindent'} || 0;
  my $indent;
  $tabindent =~ /^\D*(\d+)/;
  $indent = int($1) || 0;
  $indent = "\t"x$indent;

  my $virtual = $hash{'virtual'} || '';
  my $static = $hash{'static'} || '';
  my $new = $hash{'new'} || '';
  my $override = $hash{'override'} || '';
  my $eoverride = $hash{'eoverride'} || '';
  my $sealed = $hash{'sealed'} || '';
  my $abstract = $hash{'abstract'} || '';
  
  $eoverride =~ s/^\s+//g;
  $eoverride =~ s/\s+$//g;
  
  my $clean = $hash{'_clean'} || '';
  my $htmlformat = $hash{'_htmlformat'} || '';
  my $fixmodifiers = $hash{'_fixmodifiers'} || '';
  # these are for later:
  my $dodeclaration = $hash{'_dodeclaration'} || '';
  my $dofulldef = $hash{'_dofulldef'} || '';
  my $docompounddeclfull = $hash{'_docompounddeclfull'} || '';
  
  my @params;
  if (exists $hash{'params'} and length $hash{'params'} and scalar(@{$hash{'params'}}))
  {
    @params = @{$hash{'params'}};
  }
  else
  {
    @params = ( 'void' );
  }
  
  if ($fixmodifiers)
  {
    if ($eoverride) { $override = 1 }
    if ($override) { $new = 0; $virtual = 1 }
    if ($new) { $static = 0 }
    if ($abstract) { $virtual = 1 }
    if ($virtual) { $static = 0; $sealed = 0 }
  }
  
  my $declaration = '';
  my $fulldef = '';
  
  my $keyword = "<span class=\"keyword\">";
  my $simpletype = "<span class=\"simpletype\">";
  my $endspan = "</span>";

  #### declaration ####
  
  $declaration .= $indent;
  if ($virtual)
  {
    if ($htmlformat) { $declaration .= $keyword }
    $declaration .= 'virtual';
    if ($htmlformat) { $declaration .= $endspan }
    $declaration .= ' ';
  }
  if ($static)
  {
    if ($htmlformat) { $declaration .= $keyword }
    $declaration .= 'static';
    if ($htmlformat) { $declaration .= $endspan }
    $declaration .= ' ';
  }
  my $typeout;
  if ($clean) { $typeout = $cleantype }
  else { $typeout = $type }
  $typeout =~ s/\b(const|volatile)\b/$keyword$1$endspan/g;
  $typeout =~ s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
  $declaration .= $typeout;
  if (length $type) { $declaration .= ' ' }
  if ($clean) { $declaration .= $cleanname }
  else { $declaration .= $name }
  $declaration .= '(';
  my $param;
  my $popparam = pop @params;
  for my $x (@params)
  {
    $param = $x;
    if ($clean) { $param = CGI::escapeHTML($param) }
    if ($htmlformat)
    {
      $param =~ s/\b(const|volatile)\b/$keyword$1$endspan/g;
      $param =~ s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
    }
    $declaration .= $param . ', ';
  }
  push @params, $popparam;
  $param = $popparam;
  if ($clean) { $param = CGI::escapeHTML($param) }
  if ($htmlformat)
  {
    $param =~ s/\b(const|volatile)\b/$keyword$1$endspan/g;
    $param =~ s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
  }
  $declaration .= $param;
  $declaration .= ')';
  
  if ($abstract)
  {
    $declaration .= ' ';
    if ($htmlformat) { $declaration .= $keyword }
    $declaration .= 'abstract';
    if ($htmlformat) { $declaration .= $endspan }
  }
  if ($sealed)
  {
    $declaration .= ' ';
    if ($htmlformat) { $declaration .= $keyword }
    $declaration .= 'sealed';
    if ($htmlformat) { $declaration .= $endspan }
  }
  if ($new)
  {
    $declaration .= ' ';
    if ($htmlformat) { $declaration .= $keyword }
    $declaration .= 'new';
    if ($htmlformat) { $declaration .= $endspan }
  }
  if ($override)
  {
    if ($eoverride)
    {
      $declaration .= ' = ';
      if ($clean) { $declaration .= CGI::escapeHTML($eoverride) }
      else { $declaration .= $eoverride }
    }
    else
    {
      $declaration .= ' ';
      if ($htmlformat) { $declaration .= $keyword }
      $declaration .= 'override';
      if ($htmlformat) { $declaration .= $endspan }
    }
  }
  $declaration .= ";";
  
  #### fulldef ####
  
  #my $typeout;
  if ($clean) { $typeout = $cleantype }
  else { $typeout = $type }
  $typeout =~ s/\b(const|volatile)\b/$keyword$1$endspan/g;
  #$typeout =~ s/\b(signed|unsigned|bool|char|wchar_t|short|long|int|__int8|__int16|__int32|__int64|float|double|void)\b/$simpletype$1$endspan/g;
  $typeout =~ s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
  if (length $type) { $fulldef .= "$typeout " }
  if ($clean) { $fulldef .= $cleanname }
  else { $fulldef .= $name }
  $fulldef .= '(';
  #my $param;
  #my $popparam = pop @params;
  $popparam = pop @params;
  for my $x (@params)
  {
    $param = $x;
    if ($clean) { $param = CGI::escapeHTML($param) }
    if ($htmlformat)
    {
      $param =~ s/\b(const|volatile)\b/$keyword$1$endspan/g;
      $param =~ s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
    }
    $fulldef .= $param . ', ';
  }
  push @params, $popparam;
  $param = $popparam;
  if ($clean) { $param = CGI::escapeHTML($param) }
  if ($htmlformat)
  {
    $param =~ s/\b(const|volatile)\b/$keyword$1$endspan/g;
    $param =~ s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
  }
  $fulldef .= $param;
  $fulldef .= ')';
  $fulldef .= "\n{\n\t\n}";

  return ($declaration, $fulldef)
}

sub buildmethod
{
  my %hash = @_;
  my $decl = '';
  my $fulldef = '';

  $decl = (build::buildfunction(%hash))[0];
  
  my $name = $hash{'name'};
  my $class = $hash{'class'};
  $hash{'name'} = $class . '::' . $name;
  $hash{'tabindent'}++;
  
  $fulldef = (build::buildfunction(%hash))[1];
  
  return ($decl, $fulldef);
}

sub build_formatidentifiers
{
  my $keyword = "<span class=\"keyword\">";
  my $simpletype = "<span class=\"simpletype\">";
  my $endspan = "</span>";

  #for (@_)
  $_ = shift;
  if (1)
  {
    s/\b(const|volatile)\b/$keyword$1$endspan/g;
    #s/\b(signed|unsigned|bool|char|wchar_t|short|long|int|__int8|__int16|__int32|__int64|float|double|void)\b/$simpletype$1$endspan/g;
    s/\b(int|float|short|unsigned|signed|long|__int64|__int32|__int16|__int8|char|wchar_t|bool|double|void)\b/$simpletype$1$endspan/g;
  }

  #return @_
  return $_;
}

sub build_colorizecode
{
  my $code = shift;

#  $code =~ s/

#  return 
}

sub buildbitmapheader
{
  my $width = shift || 1;
  my $height = shift || 1;
  
  my $out = 'BM';
  my $filesize = $width * $height * 3 + 54;
  my $a;
  my $b;
  my $c;
  my $d;
  $d = chr(($filesize & 0xff000000) >> 24);
  $a = chr(($filesize & 0xff0000) >> 16);
  $b = chr(($filesize & 0xff00) >> 8);
  $c = chr($filesize & 0xff);
  $out .= "$c$b$a$d" . "\0\0\0\0" . "\x36\0\0\0" . "\x28\0\0\0";
  $d = chr(($width & 0xff000000) >> 24);
  $a = chr(($width & 0xff0000) >> 16);
  $b = chr(($width & 0xff00) >> 8);
  $c = chr($width & 0xff);
  $out .= "$c$b$a$d";
  $d = chr(($height & 0xff000000) >> 24);
  $a = chr(($height & 0xff0000) >> 16);
  $b = chr(($height & 0xff00) >> 8);
  $c = chr($height & 0xff);
  $out .= "$c$b$a$d" . "\x01\0" . "\x18\0" . "\0\0\0\0";
  $filesize = $width * $height * 3;
  $d = chr(($filesize & 0xff000000) >> 24);
  $a = chr(($filesize & 0xff0000) >> 16);
  $b = chr(($filesize & 0xff00) >> 8);
  $c = chr($filesize & 0xff);
  $out .= "$c$b$a$d" . "\xc4\x0e\0\0" . "\xc4\x0e\0\0" . "\0\0\0\0" . "\0\0\0\0";

  return $out;
}

sub buildbitmap
{
  my $width = shift || 1;
  my $height = shift || 1;
  my @pixels = splice @_;
  
  my $i;
  my $j;
  my $v;
  
  my $out = build::buildbitmapheader($width, $height);
  
  my $r;
  my $g;
  my $b;
  
  for ($j = 0; $j < $height; $j++)
  {
    for ($i = 0; $i < $width; $i++)
    {
      $v = shift @pixels;
      $v &= 0xffffff;
      $r = chr(($v & 0xff0000) >> 16);
      $g = chr(($v & 0xff00) >> 8);
      $b = chr($v & 0xff);
      $out .= "$r$g$b";
    }
  }

  return $out;
}

sub buildfunction_generateparameternames
{
  my @params = splice @_;
  my $x;
  my %types = ();
  my @types;
  
  for $x (@params)
  {
    $x =~ /^\s*(?:(?-i:const|voloatile|class|struct|ref|enum|interface)\s*)*(\w+)\s*[\*\^\&\%]*\s*\w*/i;
    push @types, $1;
  }
  
  my @names;
  
  for $x (@types)
  {
    my $y;
    if ($x =~ /^I[A-Z]/)
    {
      $x =~ s/^.//;
    }
    if ($x =~ /.+collection(?:\W*)$/i)
    {
      $x =~ s/collection(\W*)$//i;
      $x = build_pluralize($x);
      $x .= $1;
    }
    if ($x eq lc($x) or $x eq uc($x))
    {
      $y = lc($x);
      $y =~ s/[^A-Z]//gi;
      $y =~ /^(.)/;
      $y = $1;
      #$y = "_$y";
    }
    else
    {
      $y = $x;
      $y =~ s/[^A-Z]+//g;
      if (length($y) > 1)
      {
        $y = lc($y);
      }
      else
      {
        $y = lc($x);
      }
    }
    if ($y =~ /^(?:const|voloatile|class|struct|ref|enum|interface|event|property|namespace|is)$/)
    {
      $y = "_$y";
    }
    push @names, $y;
  }

  my %counts = ();
  for $x (@names)
  {
    $counts{$x}++;
  }
  my %counts2 = ();
  my @out = ();
  for $x (@names)
  {
    if ($counts{$x} > 1)
    {
      $counts2{$x}++;
      $x .= ($counts2{$x} - 1);
    }
    push @out, $x;
  }
  
  return @out;
}

sub build_pluralize
{
  $_ = shift;
  
  my $end;
  
  if (lc eq 'child') { $end = 'ren' }
  elsif (/[sxz]$/i) { $end = 'es' }
  elsif (/[^aeioudgkprt]h$/i) { $end = 'es' }
  elsif (/[^aeiou]y$/i) { s/y$//i; $end = 'ies' }
  elsif (/[^aeiou]o$/i) { $end = 'es' }
  else { $end = 's' }
  
  if ($_ eq uc($_)) { $end = uc($end) }
  
  return "$_$end"
}

sub formatmethods
{
  my $methods = shift || '';
  my $class = shift || '';
  my @lines;
  my $line;
  my $out = '';
  
  @lines = split/[\r\n]+/,$methods;

  while (defined($line = shift @lines))
  {
    #cull the useless lines
    next if $line eq '';
    next if $line =~ /^\s*$/;
    next if $line =~ /^\s*\/\//g;

    #remove comments
    $line =~ s/\/\/.*$//g;
    $line =~ s/\/\*.*?\*\///g;

    if ($line =~ /^\s*(?:\w+\:\s*)?(?:(?:static|virtual)\s*)*\s*((?:[\w\<\>\^]+\:\:)*[\w\<\>\^]+(?:\%|))\s*((?:\w+\:\:)*\w+)\s*([^\s\(\w]*)?\s*(\([^\)]*\))\s*(?:(?:\b(?:override|abstract|new|sealed)\s*)*|(?:\=\s*[ \t\w\d\:\<\>\^\,\%\*\&]+))\s*\;\s*?$/)
#    if ($line =~ /^\s*(\w+)\s*(\w+)\s*(\([^\)]*\))\s*/)
    {
      my $type = $1 || '';
      my $name = $2 || '';
      my $oper = $3 || '';
      my $params = $4 || '';

      $params =~ s/([^\s])\,/$1\,/g;
      $params =~ s/([^\s])\)/$1\)/ if $params ne '(void)';

      if (length($oper) and $name ne 'operator')
      {
        $out .= "<font color=red>invalid line (1): </font>";
        $out .= CGI::escapeHTML($line);
        $out .= "\n";
        next;
      }
      $out .= CGI::escapeHTML("$type $class\:\:$name$oper$params\n{\n\t\n}\n\n");
    }
    elsif ($line =~ /^\s*(?:(?:virtual|static)\s*)?property\s*(.*?)\s*(?:(\w+)\s*(\[.*\])?)\s*(\;)?\s*$/i)
    {
      my $type = $1 || '';
      my $name = $2 || '';
      my $index = $3 || '';
      my $trivial = $4 || '';
      
      #print CGI::escapeHTML("type=$type\n");
      #print CGI::escapeHTML("name=$name\n");
      #print CGI::escapeHTML("index=$index\n");
      #print CGI::escapeHTML("trivial=$trivial\n");
      
      if ($trivial)
      {
        #trivial property, no function bodies, skip to the next one
        next;
      }

      my $line2;
      $line2 = shift @lines || '';
      if ($line2 !~ /^\s*\{\s*$/)
      {
        $out .= "<font coloer=red>invalid line (3): </font>";
        $out .= CGI::escapeHTML($line);
        $out .= "<font coloer=red>invalid line (3): </font>";
        $out .= CGI::escapeHTML($line2);
        next;
      }
      
      $line2 = shift @lines || '';
      $line2 =~ s/\b([gs]et\()/$name\:\:$1/i;
      $line2 = formatmethods($line2, $class);
      $out .= $line2;
      
      $line2 = shift @lines || '';
      if ($line2 !~ /^\s*\}\s*$/)
      {
        $line2 =~ s/\b([gs]et\()/$name\:\:$1/i;
        $line2 = formatmethods($line2, $class);
        $out .= $line2;
        
        $line2 = shift @lines || '';
        if ($line2 !~ /^\s*\}\s*$/)
        {
          unshift @lines, $line2;
        }
      }
    }
    else
    {
      $out .= "<font color=red>invalid line (2): </font>";
      $out .= CGI::escapeHTML($line);
      $out .= "\n";
      next;
    }
  }
  
  return $out;
}

sub buildclass2_parselines
{
  my $lines = shift;

  my $baseclass;
  my $c;
  my $c2;
  my $class;
  #my $classdesc;
  my $classflags;
  my $classname;
  my $event;
  my $events;
  my $field;
  my $fields;
  my $flags;
  my $line;
  my $method;
  my $methods;
  my $name;
  my $newevent;
  my $newfield;
  my $newprop;
  my $param;
  my $paramflags;
  my $paramname;
  my $params;
  my $paramtype;
  my $prop;
  my $properties;
  my $propflags;
  my $propname;
  my $proptype;
  my $statements;
  my $type;
  my %baseclasses;
  my %classdata;
  my %inheritedprops;
  my %virtualprops;
  my @a;
  my @classes;
  my @classnames;
  my @events;
  my @evs;
  my @fields;
  my @fs;
  my @methods;
  my @meths;
  my @params;
  my @properties;
  my @props;
  my @stack;
  my @stmnts;
  my @classesout;
  my $namespaces;
  my @namespaces;
  
  my $ret;

#  warn "namespace should impact classname lookups. \n";
#  warn "the code is effectively assuming that all classes are in the same namespace.\n";

  for $line (split/\s*[\r\n]+\s*/,$lines)
  {
    next if $line =~ /^\s*\#/ or $line =~ /^\s*$/;
    
    chomp $line;
    
    ($namespaces, $class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '', '');

    $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
    $classflags = $1 || '';
    $classname = $2 || '';
    $baseclass = $3 || '';

    $baseclasses{$classname} = $baseclass;
    
    push @classnames, $classname;
    
    push @classes, $line;
  }

  %classdata = ();

  for $line (@classes)
  {  
    ($namespaces, $class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '', '');
    die "No class specified at " unless defined $class and length $class;
    
    $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
    $classflags = $1 || '';
    $classname = $2 || '';
    $baseclass = $3 || '';
    
    #$classdesc = $classname;
    #$classdesc =~ s/([A-Z])/' '.lc($1)/ge;
    #$classdesc =~ s/^\s+//;
    
    my @b = ();
    @namespaces = split/\W+/,$namespaces;
    @b = ();
    for (@namespaces) { push @b, $_ if (length $_) and $_ ne 'namespace'; }
    @namespaces = splice @b;
    
    
    @methods = ();
    
    if (length $methods)
    {
      @meths = split/\@/,$methods;
      for $method (@meths)
      {
        $method =~ /^(?:(.*)\?)?(.*?):(.*?)\((.*?)\)\s*\{(.*)\}\s*$/;
        $flags = $1 || '';
        $type = $2 || '';
        $name = $3 || '';
        $params = $4 || '';
        $statements = $5 || '';
        
        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }
        
        my @params = split/\!/,$params;
        my @a = ();
        for $param (@params)
        {
          $param =~ /^(?:(.*)\?)?(.*)\:(.*)/;
          
          my $paramflags = $1 || '';
          my $paramtype = $2 || '';
          my $paramname = $3 || '';
          
          if ($paramtype =~ /^[A-Z].*[^\^]$/) { $paramtype .= "^" }
          
          push @a, { flags => $paramflags, type => $paramtype, name => $paramname };
        }
        @params = @a;
        
        #my @stmnts = split /\;/,$statements;
        
        push @methods, { flags => $flags, type => $type, name => $name, params => [ @params ], statements => $statements };
      }
    }
    
    $virtualprops{$classname} = [ ];
    
    @properties = ();
    if (length $properties)
    {
      @props = split/\@/,$properties;
      for $prop (@props)
      {
        $prop =~ /^(?:(.*)\?)?(.*)\:(.*)/;
        my $propflags = $1 || '';
        my $proptype = $2 || '';
        my $propname = $3 || '';
        
        if ($proptype =~ /^[A-Z].*[^\^]$/) { $proptype .= "^" }
        
        if (length $proptype and length $propname)
        {
          $newprop = { flags => $propflags, type => $proptype, name => $propname };
          push @properties, $newprop;
          if ($propflags =~ /v/ and $propflags !~ /[apr]/)# and $flags =~ /Q/ and $flags =~ /S/)
          {
            push @{$virtualprops{$classname}}, $newprop;
          }
        }
      }
    }
    
    @events = ();
    if (length $events)
    {
      @evs = split/\@/,$events;
      for $event (@evs)
      {
        $event =~ /^(?:(.*)\?)?(.*)\:(.*)/;
        $flags = $1 || '';
        $type = $2 || '';
        $name = $3 || '';

        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }

        if (length $type and length $name)
        {
          $newevent = { flags => $flags, type => $type, name => $name };
          push @events, $newevent;
        }
      }
    }
    
    @fields = ();
    if (length $fields)
    {
      @fs = split/\@/,$fields;
      for $field (@fs)
      {
        $field =~ /^(?:(.*)\?)?(.*)\:(.*)/;
        $flags = $1 || '';
        $type = $2 || '';
        $name = $3 || '';

        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }

        if (length $type and length $name)
        {
          $newfield = { flags => $flags, type => $type, name => $name };
          push @fields, $newfield;
        }
      }
    }
    
    $classdata{$classname} =  {
                               
                               line => $line,
                               namespaces => [ @namespaces ], 
                               flags => $classflags,
                               methods => [ @methods ],
                               properties => [ @properties ],
                               events => [ @events ],
                               fields => [ @fields ],
                               #classdesc => $classdesc, 
                               headerheader => '',
                               sourceheader => '',
                               
                              };
  }

  for $classname (@classnames)
  {
    $c = $classname;
    @stack = ();
    while (defined $c and length $c and exists $baseclasses{$c})
    {
      push @stack, $c;
      $c = $baseclasses{$c};
      #last if defined $c and length $c and exists $virtualprops{$c};
    }
    while (@stack > 0)
    {
      $c = pop @stack;
      next if exists $inheritedprops{$c};
      $c2 = $baseclasses{$c};
      if (exists $virtualprops{$c2})
      {
        $inheritedprops{$c} = [ @{$virtualprops{$c2}} ];
      }
      else
      {
        $inheritedprops{$c} = [ ];
        $virtualprops{$c2} = [ ];
      }
      if (exists $inheritedprops{$c2} and@{$inheritedprops{$c2}} > 0)
      {
        push @{$inheritedprops{$c}}, @{$inheritedprops{$c2}};
      }
    }
  }
  
  for $classname (@classnames)
  {
  }
  
  $ret =  {

           classdata => \%classdata, 
           baseclasses => \%baseclasses, 
           classnames => \@classnames, 
           virtualprops => \%virtualprops,
           inheritedprops => \%inheritedprops

          };
  
  return $ret;

}

sub buildclass2_constructoutputs
{
  my $inputs = shift;
  my %inputs = %{$inputs};

  my %baseclasses = %{$inputs{'baseclasses'}};
  my %classdata = %{$inputs{'classdata'}};
  my %inheritedprops = %{$inputs{'inheritedprops'}};
  my %virtualprops = %{$inputs{'virtualprops'}};
  my @classnames = @{$inputs{'classnames'}};

  my $abstract;
  my $access;
  my $baseclass;
  #my $classdesc;
  my $classflags;
  my $classname;
  my $constructorprops;
  my $data;
  my $date;
  my $event;
  my $field;
  my $fieldinits;
  my $fielduninits;
  my $flags;
  my $g;
  my $h;
  my $header;
  my $hidden;
  my $i;
  my $line;
  my $method;
  my $name;
  my $name2;
  my $newparam;
  my $param;
  my $paramlist;
  my $paramname;
  my $params;
  my $processed;
  my $prop;
  my $propinits;
  my $source;
  my $statement;
  my $statements;
  my $type;
  my $year;
  my %h;
  my @events;
  my @fields;
  my @inheritedprops;
  my @methods;
  my @outputs;
  my @paramprops;
  my @properties;
  my @statements;
  my @virtualprops;
  my $namespace;
  my @namespaces;

  for $classname (@classnames)
  {
    $data = $classdata{$classname};
    
    $line = $data->{'line'};
    $classflags = $data->{'flags'};
    @methods = @{$data->{'methods'}};
    @properties = @{$data->{'properties'}};
    @events = @{$data->{'events'}};
    @fields = @{$data->{'fields'}};
    @namespaces = @{$data->{'namespaces'}};
    #$classdesc = $data->{'classdesc'};
    $baseclass = $baseclasses{$classname};
    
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
    
    $h = $data->{'headerheader'};
    $g = $data->{'sourceheader'};

    $header = '';#"//$line\n";
    $source = '';
    
    $header .= $h;
    $source .= $g;
    
    $header .= "\n\n\n\n#pragma once\n\n#include \"$baseclass.h\"\n";
    for $method (@methods)
    {
      $flags = $method->{'flags'};
      next unless $flags =~ /u/;
      $type = $method->{'type'};
      next unless $type =~ /\^$/;
      $type =~ s/\^$//;
      $header .= "#include \"$type.h\"\n";
    }
    for $prop (@properties)
    {
      $flags = $prop->{'flags'};
      next unless $flags =~ /u/;
      $type = $prop->{'type'};
      next unless $type =~ /\^$/;
      $type =~ s/\^$//;
      $header .= "#include \"$type.h\"\n";
    }
    for $event (@events)
    {
      $flags = $event->{'flags'};
      next unless $flags =~ /u/;
      $type = $event->{'type'};
      next unless $type =~ /\^$/;
      $type =~ s/\^$//;
      $header .= "#include \"$type.h\"\n";
    }
    for $field (@fields)
    {
      $flags = $field->{'flags'};
      next unless $flags =~ /u/;
      $type = $field->{'type'};
      next unless $type =~ /\^$/;
      $type =~ s/\^$//;
      $header .= "#include \"$type.h\"\n";
    }
    
    #warn "namespace is hard-coded at " . __FILE__ . ", line " . __LINE__ . "\n";
    
    $header .= "\nusing namespace System;\n\n\n\n";
    $source .= "\n\n\n\n#include \"StdAfx.h\"\n#include \"$classname.h\"\n\n\n\n";
    for $namespace (@namespaces)
    {
      $header .= "namespace $namespace { ";
      $source .= "namespace $namespace { ";
    }
    $header .= "\n";
    $header .= ";\n\n\n\npublic ref class $classname".(($classflags=~/a/)?' abstract':'')." : $baseclass\n{\n\n";
    $header .= "public:\n\n";
    $source .= "\n";
    $source .= ";\n\n\n\n";

    $fieldinits = '';
    $fielduninits = '';
    for $field (@fields)
    {
      $flags = $field->{'flags'};
      next unless $flags =~ /i/;
      $name = $field->{'name'};
      $type = $field->{'type'};
      $fieldinits .= "\tthis->$name = gcnew $type\();\n";
      $fielduninits .= "\n" if length $fielduninits;
      $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
      $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
      $fielduninits .= "\tthis->$name = nullptr;\n";
    }
    for $prop (@properties)
    {
	    $flags = $prop->{'flags'};
	    next unless $flags =~ /i/ and $flags =~ /Q/;
      $name = $prop->{'name'};
      $type = $prop->{'type'};
      $name =~ s/^([A-Z])/lc($1)/e;
      $type =~ s/\^$//;
      $name = "_$name";
      $fieldinits .= "\tthis->$name = gcnew $type\();\n";
      $fielduninits .= "\n" if length $fielduninits;
      $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
      $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
      $fielduninits .= "\tthis->$name = nullptr;\n";
    }
    
    if ($classflags !~ /z/)
    {
      $header .= "\t$classname(void);\n";
      $source .= "$classname\:\:$classname\(void)\n{\n";
      
      $source .= $fieldinits;
      $source .= "}\n\n";
    }
    
    my $constructorprops = 0;
    #print "classname=$classname\n";
    #print join"\n",sort keys %inheritedprops;
    @inheritedprops = @{$inheritedprops{$classname}};
    @virtualprops = @{$virtualprops{$classname}};
    @paramprops = ( @virtualprops, @inheritedprops );
    for $prop (@paramprops)
    {
      $flags = $prop->{'flags'};
      next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
      $constructorprops++
    }
    if ($constructorprops > 0)
    {
      $header .= "\t$classname(";
      $source .= "$classname\:\:$classname(";
      
      $propinits = '';
      for $i (0..@paramprops-1)
      {
        $prop = $paramprops[$i];
        $flags = $prop->{'flags'};
        next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
        $name = $prop->{'name'};
        $type = $prop->{'type'};
        
        $constructorprops--;
        $paramname = "initial$name";
        
        $newparam = "$type $paramname";
        $newparam .= ', ' if $constructorprops > 0;
        $header .= $newparam;
        $source .= $newparam;
        $propinits .= "\tthis->$name = $paramname;\n";
      }
      $header .= ");\n";
      $source .= ")";
      if (@inheritedprops > 0)
      {
        $source .= " : ".$baseclasses{$classname}."(";
        for $i (0..@inheritedprops-1)
        {
          $prop = $paramprops[$i];
          $flags = $prop->{'flags'};
          next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
          $name = $prop->{'name'};
          $type = $prop->{'type'};
          
          $paramname = "initial$name";
          $source .= $paramname;
          $source .= ', ' if $i < @inheritedprops-1;
        }
        $source .= ")";
      }
      $source .= "\n{\n$fieldinits";
      if (@virtualprops > 0)
      {
        for $i (0..@virtualprops-1)
        {
          $prop = $paramprops[$i];
          $flags = $prop->{'flags'};
          next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
          $name = $prop->{'name'};
          $type = $prop->{'type'};
          
          $paramname = "initial$name";
          
          $name2 = $name;
          $name2 =~ s/^([A-Z])/lc($1)/e;
          $name2 = "_$name2";

          $source .= "\tthis->$name2 = $paramname;\n";
        }
      }
      #$source .= "$propinits";
      $source .= "}\n\n";
    }
    
    if ($classflags !~ /x/)
    {
      $header .= "\tvirtual ~$classname(void);\n";
      $source .= "$classname\:\:~$classname(void)\n{\n$fielduninits}\n";
    }
    $header .= "\n";
    $source .= "\n";

    for $access ('public', 'protected', 'private')
    {
      if ($access ne 'public')
      {
        $header .= "$access:\n\n";
      }
      
      #methods
      $processed = 0;
      for $method (@methods)
      {
        $flags = $method->{'flags'};
        
        $hidden = ( $flags =~ /h/ ? 1 : 0 );
        my $abstract = ( $flags =~ /a/ ? 1 : 0 );
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $method->{'type'};
        $name = $method->{'name'};
        $params = $method->{'params'};
        $statements = $method->{'statements'};
        
        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        $header .= (length$type?"$type ":'')."$name(" unless $hidden;
        $source .= (length$type?"$type ":'')."$classname\:\:$name(" unless $abstract;
        
        $paramlist = '';
        for $i (0..@{$params}-1)
        {
          my $param = $params->[$i];
          $type = $param->{'type'};
          $name = $param->{'name'};
          $paramlist .= "$type $name";
          $paramlist .= ', ' if ($i < (@{$params} - 1));
        }
        if (@{$params} < 1)
        {
          $paramlist = 'void';
        }
        
        $header .= $paramlist unless $hidden;
        $source .= $paramlist unless $abstract;
        
        unless ($hidden)
        {      
          $header .= ")";
          if ($flags =~ /a/) { $header .= ' abstract' }
          elsif ($flags =~ /o/) { $header .= ' override' }
          elsif ($flags =~ /n/) { $header .= ' new' }
          $header .= ";\n";
        }

        unless ($abstract)
        {
          $source .= ")\n{\n";
        
          #process the statements.
          #for now, we'll be lazy, and split on semicolon.
          #later, we need to make it indent properly.
          
          @statements = split/\;/,$statements;
          
          for $statement (@statements)
          {
            next unless length $statement;
            $source .= "\t$statement;\n";
          }
          
          $source .= "}\n\n";
        }
        
        $processed++;
      }
      if ($access eq 'protected')
      {
        for $prop (@properties)
        {
          $flags = $prop->{'flags'};
          
          next if $flags =~ /[pr]/;
          next unless $flags =~ /[CD]/;
          
          $abstract = ( $flags =~ /a/ ? 1 : 0 );

          $name = $prop->{'name'};
          $type = $prop->{'type'};
          
          if ($flags =~ /C/)
          {
            $header .= "\t";
            if ($flags =~ /v/) { $header .= 'virtual ' }
            elsif ($flags =~ /s/) { $header .= 'static ' }
            $header .= "void On${name}Changing(EventArgs^ e);\n";  #CancelEventArgs?
            $source .= "void $classname\:\:On${name}Changing(EventArgs^ e)\n{\n" unless $abstract;
            $source .= "\tthis->${name}Changing(this, e);\n}\n\n" unless $abstract;
          }
          if ($flags =~ /D/)
          {
            $header .= "\t";
            if ($flags =~ /v/) { $header .= 'virtual ' }
            elsif ($flags =~ /s/) { $header .= 'static ' }
            $header .= "void On${name}Changed(EventArgs^ e);\n";
            $source .= "void $classname\:\:On${name}Changed(EventArgs^ e)\n{\n" unless $abstract;
            $source .= "\tthis->${name}Changed(this, e);\n}\n\n" unless $abstract;
          }
          $processed++;
        }
      }
      $header .= "\n" if ($processed > 0);
        
      #properties
      $processed = 0;
      for $prop (@properties)
      {
        $flags = $prop->{'flags'};
        
        $hidden = ( $flags =~ /h/ ? 1 : 0 );
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $prop->{'type'};
        $name = $prop->{'name'};
        
        $name2 = $name;
        $name2 =~ s/^([A-Z])/lc($1)/e;
        $name2 = "_$name2";

        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        $header .= "property $type $name";
        
        if ($flags =~ /[GS]/)
        {
          $header .= "\n\t{\n";
          if ($flags =~ /G/)
          {
            $header .= "\t\t$type get(void)";
            $header .= " abstract" if ($flags =~ /a/);
            $header .= " override" if ($flags =~ /o/);
            $header .= " new" if ($flags =~ /n/);
            $header .= ";\n";
            if ($flags !~ /a/ and not $hidden)
            {
              $source .= "$type $classname\:\:$name\:\:get(void)\n{\n";
              $source .= "\treturn this->$name2;\n" if ($flags =~ /Q/);
              $source .= "}\n\n";
            }
          }
          if ($flags =~ /S/)
          {
            $header .= "\t\tvoid set($type new$name)";
            $header .= " abstract" if ($flags =~ /a/);
            $header .= " override" if ($flags =~ /o/);
            $header .= " new" if ($flags =~ /n/);
            $header .= ";\n";
            if ($flags !~ /a/ and not $hidden)
            {
              $source .= "void $classname\:\:$name\:\:set($type new$name)\n{\n";
              if ($flags =~ /Q/)
              {
                $source .= "\tif (this->$name2 != new$name)\n\t{\n";
                $source .= "\t\tthis->On${name}Changing(gcnew EventArgs());\n\n" if $flags =~ /C/;
                $source .= "\t\tthis->$name2 = new$name;\n";
                $source .= "\n\t\tthis->On${name}Changed(gcnew EventArgs());\n" if $flags =~ /D/;
                $source .= "\t}\n";
              }
              $source .= "}\n\n";
            }
          }
          $header .= "\t}";
        }
        else
        {
          $header .= ';';
        }
        $header .= "\n";
        $processed++;
      }
      $header .= "\n" if ($processed > 0);
      
      #events
      $processed = 0;
      for $event (@events)
      {
        $flags = $event->{'flags'};
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $prop->{'type'};
        $name = $prop->{'name'};
        
        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        $header .= "event $type $name;\n";
        $processed++;
      }
      if ($access eq 'public')
      {
        for $prop (@properties)
        {
          $flags = $prop->{'flags'};
          
          next if $flags =~ /[pr]/;
          next unless $flags =~ /[CD]/;

          $name = $prop->{'name'};
          
          if ($flags =~ /C/)
          {
            $header .= "\t";
            if ($flags =~ /v/) { $header .= 'virtual ' }
            elsif ($flags =~ /s/) { $header .= 'static ' }
            $header .= "event EventHandler^ ${name}Changing;\n"; #CancelEventHandler?
          }
          if ($flags =~ /D/)
          {
            $header .= "\t";
            if ($flags =~ /v/) { $header .= 'virtual ' }
            elsif ($flags =~ /s/) { $header .= 'static ' }
            $header .= "event EventHandler^ ${name}Changed;\n";
          }
          $processed++;
        }
      }
      $header .= "\n" if ($processed > 0);
        
      #fields
      $processed = 0;
      for $field (@fields)
      {
        $flags = $field->{'flags'};
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $field->{'type'};
        $name = $field->{'name'};
        
        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        $header .= "$type $name;\n";
        $processed++;
      }
      if ($access eq 'private')
      {
        for $prop (@properties)
        {
          $flags = $prop->{'flags'};
          
          next if $flags =~ /[pr]/;
          next unless $flags =~ /Q/;

          $name = $prop->{'name'};
          $type = $prop->{'type'};
          $name2 = $name;
          $name2 =~ s/^([A-Z])/lc($1)/e;
          $name2 = "_$name2";

          $header .= "\t$type\t$name2;\n";        
          $processed++;
        }
      }
      $header .= "\n" if ($processed > 0);
    }

    $header .= "};\n\n\n\n";
    $source .= "\n\n\n\n";
    for (@namespaces)
    {
      $header .= "} ";
      $source .= "} ";
    }
    $header .= "\n\n\n\n";
    
    push @outputs, { header => $header, source =>$source, classname => $classname };
  }
  
  return \@outputs;
}

sub buildclass2_cs_parselines
{
  my $lines = shift;

  my $baseclass;
  my $c;
  my $c2;
  my $class;
  #my $classdesc;
  my $classflags;
  my $classname;
  my $event;
  my $events;
  my $field;
  my $fields;
  my $flags;
  my $line;
  my $method;
  my $methods;
  my $name;
  my $newevent;
  my $newfield;
  my $newprop;
  my $param;
  my $paramflags;
  my $paramname;
  my $params;
  my $paramtype;
  my $prop;
  my $properties;
  my $propflags;
  my $propname;
  my $proptype;
  my $statements;
  my $type;
  my %baseclasses;
  my %classdata;
  my %inheritedprops;
  my %virtualprops;
  my @a;
  my @classes;
  my @classnames;
  my @events;
  my @evs;
  my @fields;
  my @fs;
  my @methods;
  my @meths;
  my @params;
  my @properties;
  my @props;
  my @stack;
  my @stmnts;
  my @classesout;
  my $namespaces;
  my @namespaces;
  #my @usings = ();
  
  my $ret;

#  warn "namespace should impact classname lookups. \n";
#  warn "the code is effectively assuming that all classes are in the same namespace.\n";

  for $line (split/\s*[\r\n]+\s*/,$lines)
  {
    next if $line =~ /^\s*\#/ or $line =~ /^\s*$/;
    
    chomp $line;
    
    ($namespaces, $class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '', '');

    $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
    $classflags = $1 || '';
    $classname = $2 || '';
    $baseclass = $3 || '';

    $baseclasses{$classname} = $baseclass;
    
    push @classnames, $classname;
    
    push @classes, $line;
  }

  %classdata = ();

  for $line (@classes)
  {  
    ($namespaces, $class, $methods, $properties, $events, $fields) = ((split /\`/,$line), '', '', '', '', '', '');
    die "No class specified at " unless defined $class and length $class;
    
    $class =~ /^(?:(.*)\?)?\s*(.*?)\s*(?:\:\s*(.+))?$/;
    $classflags = $1 || '';
    $classname = $2 || '';
    $baseclass = $3 || '';
    
    #$classdesc = $classname;
    #$classdesc =~ s/([A-Z])/' '.lc($1)/ge;
    #$classdesc =~ s/^\s+//;
    
    my @b = ();
    @namespaces = split/\W+/,$namespaces;
    @b = ();
    for (@namespaces) { push @b, $_ if (length $_) and $_ ne 'namespace'; }
    @namespaces = splice @b;
    
    
    @methods = ();
    
    if (length $methods)
    {
      @meths = split/\@/,$methods;
      for $method (@meths)
      {
        $method =~ /^(?:(.*)\?)?(.*?):(.*?)\((.*?)\)\s*\{(.*)\}\s*$/;
        $flags = $1 || '';
        $type = $2 || '';
        $name = $3 || '';
        $params = $4 || '';
        $statements = $5 || '';
        
        #if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }
        
        my @params = split/\!/,$params;
        my @a = ();
        for $param (@params)
        {
          $param =~ /^(?:(.*)\?)?(.*)\:(.*)/;
          
          my $paramflags = $1 || '';
          my $paramtype = $2 || '';
          my $paramname = $3 || '';
          
          if ($paramtype =~ /^[A-Z].*[^\^]$/) { $paramtype .= "^" }
          
          push @a, { flags => $paramflags, type => $paramtype, name => $paramname };
        }
        @params = @a;
        
        #my @stmnts = split /\;/,$statements;
        
        push @methods, { flags => $flags, type => $type, name => $name, params => [ @params ], statements => $statements };
      }
    }
    
    $virtualprops{$classname} = [ ];
    
    @properties = ();
    if (length $properties)
    {
      @props = split/\@/,$properties;
      for $prop (@props)
      {
        $prop =~ /^(?:(.*)\?)?(.*)\:([^\{\}]*)(?:\{(.*)\})?/;
        my $propflags = $1 || '';
        my $proptype = $2 || '';
        my $propname = $3 || '';
        my $accessors = $4 || '';
        
        my $accs = { };
        if (length $accessors)
        {
          for my $acc (split /\$/, $accessors)
          {
            $acc =~ /^\s*(\w+)\s*\{(.*)\}\s*$/;
            my $accname = $1 || '';
            my $accstatements = $2 || '';
            if (length $accname)
            {
              $accs->{$accname} = $accstatements;
              $accs->{'acc'} = $acc;
              $accs->{'accessors'} = $accessors;
            }
          }
        }
        
#        if ($proptype =~ /^[A-Z].*[^\^]$/) { $proptype .= "^" }
        
        if (length $proptype and length $propname)
        {
          $newprop = { flags => $propflags, type => $proptype, name => $propname, accessors => $accs };
          push @properties, $newprop;
          if ($propflags =~ /v/ and $propflags !~ /[apr]/)# and $flags =~ /Q/ and $flags =~ /S/)
          {
            push @{$virtualprops{$classname}}, $newprop;
          }
        }
      }
    }
    
    @events = ();
    if (length $events)
    {
      @evs = split/\@/,$events;
      for $event (@evs)
      {
        $event =~ /^(?:(.*)\?)?(.*)\:(.*)/;
        $flags = $1 || '';
        $type = $2 || '';
        $name = $3 || '';

        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }

        if (length $type and length $name)
        {
          $newevent = { flags => $flags, type => $type, name => $name };
          push @events, $newevent;
        }
      }
    }
    
    @fields = ();
    if (length $fields)
    {
      @fs = split/\@/,$fields;
      for $field (@fs)
      {
        $field =~ /^(?:(.*)\?)?(.*)\:(.*)/;
        $flags = $1 || '';
        $type = $2 || '';
        $name = $3 || '';

        if ($type =~ /^[A-Z].*[^\^]$/) { $type .= "^" }

        if (length $type and length $name)
        {
          $newfield = { flags => $flags, type => $type, name => $name };
          push @fields, $newfield;
        }
      }
    }
    
    $classdata{$classname} =  {
                               
                               line => $line,
                               namespaces => [ @namespaces ], 
                               flags => $classflags,
                               methods => [ @methods ],
                               properties => [ @properties ],
                               events => [ @events ],
                               fields => [ @fields ],
                               #classdesc => $classdesc, 
                               headerheader => '',
                               sourceheader => '',
                               usings => '',
                               
                              };
  }

  for $classname (@classnames)
  {
    $derivedClass = $classname;
    @stack = ();
    while (defined $derivedClass and length $derivedClass and exists $baseclasses{$derivedClass})
    {
      push @stack, $derivedClass;
      $derivedClass = $baseclasses{$derivedClass};
      #last if defined $derivedClass and length $derivedClass and exists $virtualprops{$derivedClass};
    }
    while (@stack > 0)
    {
      $derivedClass = pop @stack;
      next if exists $inheritedprops{$derivedClass};
      $baseClass = $baseclasses{$derivedClass};
      if (exists $virtualprops{$baseClass})
      {
        $inheritedprops{$derivedClass} = [ @{$virtualprops{$baseClass}} ];
      }
      else
      {
        $inheritedprops{$derivedClass} = [ ];
        $virtualprops{$baseClass} = [ ];
      }
      if (exists $inheritedprops{$baseClass} and @{$inheritedprops{$baseClass}} > 0)
      {
        push @{$inheritedprops{$derivedClass}}, @{$inheritedprops{$baseClass}};
      }
    }
  }
  
  for $classname (@classnames)
  {
  }
  
  $ret =  {

           classdata => \%classdata, 
           baseclasses => \%baseclasses, 
           classnames => \@classnames, 
           virtualprops => \%virtualprops,
           inheritedprops => \%inheritedprops

          };
  
  return $ret;

}

sub buildclass2_cs_constructoutputs
{
  my $inputs = shift;
  my %inputs = %{$inputs};

  my %baseclasses = %{$inputs{'baseclasses'}};
  my %classdata = %{$inputs{'classdata'}};
  my %inheritedprops = %{$inputs{'inheritedprops'}};
  my %virtualprops = %{$inputs{'virtualprops'}};
  my @classnames = @{$inputs{'classnames'}};

  my $abstract;
  my $access;
  my $baseclass;
  #my $classdesc;
  my $classflags;
  my $classname;
  my $constructorprops;
  my $data;
  my $date;
  my $event;
  my $field;
  my $fieldinits;
  my $fielduninits;
  my $filename;
  my $flags;
  my $g;
  my $h;
  my $header;
  my $hidden;
  my $i;
  my $line;
  my $method;
  my $name;
  my $name2;
  my $newparam;
  my $param;
  my $paramlist;
  my $paramname;
  my $params;
  my $processed;
  my $prop;
  my $propinits;
  my $source;
  my $statement;
  my $statements;
  my $type;
  my $year;
  my %h;
  my @events;
  my @fields;
  my @inheritedprops;
  my @methods;
  my @outputs;
  my @paramprops;
  my @properties;
  my @statements;
  my @virtualprops;
  my $namespace;
  my @namespaces;

  for $classname (@classnames)
  {
    $data = $classdata{$classname};
    
    $line = $data->{'line'};
    $classflags = $data->{'flags'};
    @methods = @{$data->{'methods'}};
    @properties = @{$data->{'properties'}};
    @events = @{$data->{'events'}};
    @fields = @{$data->{'fields'}};
    @namespaces = @{$data->{'namespaces'}};
    #$classdesc = $data->{'classdesc'};
    $baseclass = $baseclasses{$classname} || '';
    $filename = $data->{'filename'};
    $usings = $data->{'usings'} || '';
    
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
    
    $hcs = $data->{'csheader'};

    $cssource = '';
    
    $cssource .= "\n";
    $cssource .= $hcs;

    $cssource .= "\n\n\n\n";
    $cssource .= "using System;\n";
    $cssource .= "using System.Collections.Generic;\n";
    
    for $using (split /`/,$usings)
    {
      $cssource .= "using $using;\n" if $using;
    }
    print "$classname: $usings\n";
    
    $cssource .= "\n\n\n";
    
    $cssource .= "namespace ";
    $cssource .= join'.',@namespaces;
    $cssource .= "\n{\n\n";
    
    $cssource .= "\tpublic ";
    if ($classflags =~ /a/)
    {
      $cssource .= 'abstract ';
    }
    if ($classflags =~ /P/)
    {
      $cssource .= 'partial ';
    }
    $cssource .= "class $classname";
    if (length $baseclass)
    {
      $cssource .= " : $baseclass";
    }
    $cssource .= "\n\t{\n";

########

    $fieldinits = '';
    $fielduninits = '';
    $csfielduninits = '';
    for $field (@fields)
    {
      $flags = $field->{'flags'};
      next unless $flags =~ /i/;
      $name = $field->{'name'};
      $type = $field->{'type'};
      $fieldinits .= "\tthis->$name = gcnew $type\();\n";
      $fielduninits .= "\n" if length $fielduninits;
      $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
      $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
      $fielduninits .= "\tthis->$name = nullptr;\n";
      
      $csfielduninits .= "\n" if length $csfielduninits;
      $csfielduninits .= "\t\t\t$name.Clear();\n" if $flags =~ /L/;
      #$csfielduninits .= "\t\t\t$name.Dispose();\n" if $flags =~ /l/;
      $csfielduninits .= "\t\t\t$name = null;\n";
    }
    for $prop (@properties)
    {
	    $flags = $prop->{'flags'};
	    next unless $flags =~ /i/ and $flags =~ /Q/;
      $name = $prop->{'name'};
      $type = $prop->{'type'};
      $name =~ s/^([A-Z])/lc($1)/e;
      $type =~ s/\^$//;
      $name = "_$name";
      $fieldinits .= "\tthis->$name = gcnew $type\();\n";
      $fielduninits .= "\n" if length $fielduninits;
      $fielduninits .= "\tthis->$name->Clear();\n" if $flags =~ /L/;
      $fielduninits .= "\tdelete this->$name;\n" if $flags =~ /l/;
      $fielduninits .= "\tthis->$name = nullptr;\n";
      
      $csfielduninits .= "\n" if length $csfielduninits;
      $csfielduninits .= "\t\t\t$name.Clear();\n" if $flags =~ /L/;
      #$csfielduninits .= "\t\t\t$name.Dispose();\n" if $flags =~ /l/;
      $csfielduninits .= "\t\t\t$name = null;\n";
    }
    
    if ($classflags !~ /z/)
    {
      $header .= "\t$classname(void);\n";
      $source .= "$classname\:\:$classname\(void)\n{\n";
      
      #$source .= $fieldinits;
      $source .= "}\n\n";
      
      $cssource .= "\t\tpublic $classname()\n";
      $cssource .= "\t\t{\n";
      $cssource .= "\t\t}\n\n";
    }
    
    my $constructorprops = 0;
    #print "classname=$classname\n";
    #print join"\n",sort keys %inheritedprops;
    @inheritedprops = @{$inheritedprops{$classname}};
    @virtualprops = @{$virtualprops{$classname}};
    #print "props --> $classname\n";
    @paramprops = ( @virtualprops, @inheritedprops );
    for $prop (@paramprops)
    {
      $flags = $prop->{'flags'};
      next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
      $constructorprops++
    }
    if ($constructorprops > 0)
    {
      $header .= "\t$classname(";
      $source .= "$classname\:\:$classname(";
      $cssource .= "\t\tpublic $classname(";
      
      $propinits = '';
      my @newparams = ();
      for $i (0..@paramprops-1)
      {
        $prop = $paramprops[$i];
        $flags = $prop->{'flags'};
        next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
        $name = $prop->{'name'};
        $type = $prop->{'type'};
        $type =~ s/\^$//;
        
        $constructorprops--;
        $paramname = "initial$name";
        
        $newparam = "$type $paramname";
        push @newparams, $newparam;
        $propinits .= "\t\t\t$name = $paramname;\n";
      }
      $newparam = join', ',@newparams;
      $header .= $newparam;
      $source .= $newparam;
      $cssource .= $newparam;
        
      $header .= ");\n";
      $source .= ")";
      $cssource .= ")";
      
      my $baseableprops = 0;
      for $i (0..@inheritedprops-1)
      {
        $prop = $inheritedprops[$i];
        $flags = $prop->{'flags'};
        next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
        $baseableprops++;
      }
      
      if ($baseableprops > 0)
      {
        $source .= " : ".$baseclasses{$classname}."(";
        $cssource .= " : base(";
        my @paramnames = ();
        for $i (0..@inheritedprops-1)
        {
          $prop = $inheritedprops[$i];
          $flags = $prop->{'flags'};
          next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
          $name = $prop->{'name'};
          $type = $prop->{'type'};
          
          $paramname = "initial$name";
          push @paramnames, $paramname;
        }
        
        $paramname = join', ', @paramnames;
        $source .= $paramname;
        $cssource .= $paramname;

        $source .= ")";
        $cssource .= ")";
      }
      #$source .= "\n{\n$fieldinits";
      $cssource .= "\n\t\t{\n";
      if (@virtualprops > 0)
      {
        for $i (0..@virtualprops-1)
        {
          $prop = $paramprops[$i];
          $flags = $prop->{'flags'};
          next unless $flags =~ /Q/ and $flags =~ /S/ and $flags !~ /[pr]/;
          $name = $prop->{'name'};
          $type = $prop->{'type'};
          
          $paramname = "initial$name";
          
          $name2 = $name;
          $name2 =~ s/^([A-Z])/lc($1)/e;
          $name2 = "_$name2";

          $source .= "\tthis->$name2 = $paramname;\n";
          $cssource .= "\t\t\t$name2 = $paramname;\n";
        }
      }
      #$source .= "$propinits";
      $source .= "}\n\n";
      $cssource .= "\t\t}\n\n";
    }
    
    if ($classflags !~ /x/)
    {
      $header .= "\tvirtual ~$classname(void);\n";
      $source .= "$classname\:\:~$classname(void)\n{\n$fielduninits}\n";
      $cssource .= "\t\tpublic ";
      if ($baseclass =~ /(?:^|\W)\b[^I]/)
      {
        $cssource .= "override"
      }
      else 
      {
        $cssource .= "virtual"
      }
      $cssource .= " void Dispose()\n\t\t{\n$csfielduninits\t\t}\n";
    }
    $header .= "\n";
    $source .= "\n";
    $cssource .= "\n";

    for $access ('public', 'protected', 'private')
    {
      if ($access ne 'public')
      {
        $header .= "$access:\n\n";
      }
      
      #methods
      $processed = 0;
      for $method (@methods)
      {
        $flags = $method->{'flags'};
        
        $hidden = ( $flags =~ /h/ ? 1 : 0 );
        my $abstract = ( $flags =~ /a/ ? 1 : 0 );
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $method->{'type'};
        $name = $method->{'name'};
        $params = $method->{'params'};
        $statements = $method->{'statements'};
        my $type2 = $type;
        $type2 =~ s/\^//g;
        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        my $prefix = '';
        if ($abstract) { $prefix = 'abstract' }
        elsif ($flags =~ /o/) { $prefix = 'override' }
        elsif ($flags =~ /n/) { $prefix = 'new' }
        elsif ($flags =~ /v/) { $prefix = 'virtual' }
        elsif ($flags =~ /s/) { $prefix = 'static' }
        
        $header .= (length$type?"$type ":'')."$name(" unless $hidden;
        $source .= (length$type?"$type ":'')."$classname\:\:$name(" unless $abstract;
        $cssource .= "\t\t$access $prefix ";
        $cssource .= (length$type?"$type2 ":'')."$name(";# unless $abstract;
        
        $paramlist = '';
        for $i (0..@{$params}-1)
        {
          my $param = $params->[$i];
          $type = $param->{'type'};
          my $type2 = $type;
          $type2 =~ s/\^//g;
          $name = $param->{'name'};
          $paramlist .= "$type2 $name";
          $paramlist .= ', ' if ($i < (@{$params} - 1));
        }
        if (@{$params} < 1)
        {
          $paramlist = '';
        }
        
        $header .= $paramlist unless $hidden;
        $source .= $paramlist unless $abstract;
        $cssource .= $paramlist;
        
        unless ($hidden)
        {      
          $header .= ")";
          if ($flags =~ /a/) { $header .= ' abstract' }
          elsif ($flags =~ /o/) { $header .= ' override' }
          elsif ($flags =~ /n/) { $header .= ' new' }
          $header .= ";\n";
        }

        if ($abstract)
        {
          $cssource .= ");\n";
        }
        else
        {
          $source .= ")\n{\n";
          $cssource .= ")\n\t\t{\n";
        
          #process the statements.
          #for now, we'll be lazy, and split on semicolon.
          #later, we need to make it indent properly.
          
          @statements = split/\;/,$statements;
          
          for $statement (@statements)
          {
            next unless length $statement;
            $source .= "\t$statement;\n";
            $cssource .= "\t\t\t$statement;\n";
          }
          
          $source .= "}\n\n";
          $cssource .= "\t\t}\n\n";
        }
        
        $processed++;
      }
      if ($access eq 'protected')
      {
        for $prop (@properties)
        {
          $flags = $prop->{'flags'};
          
          next if $flags =~ /[pr]/;
          next unless $flags =~ /[CD]/;
          
          $abstract = ( $flags =~ /a/ ? 1 : 0 );

          $name = $prop->{'name'};
          $type = $prop->{'type'};
          
          if ($flags =~ /C/)
          {
            $header .= "\t";
            my $prefix = '';
            if ($flags =~ /v/) { $prefix = 'virtual ' }
            elsif ($flags =~ /s/) { $prefix = 'static ' }
            $header .= $prefix;
            $header .= "void On${name}Changing(EventArgs^ e);\n";  #CancelEventArgs?
            $source .= "void $classname\:\:On${name}Changing(EventArgs^ e)\n{\n" unless $abstract;
            $source .= "\tthis->${name}Changing(this, e);\n}\n\n" unless $abstract;
            $cssource .= "\t\t$access $prefix";
            $cssource .= 'abstract ' if $abstract;
            $cssource .= "void On${name}Changing(EventArgs e)";
            if ($abstract)
            {
              $cssource .= ";\n";
            }
            else
            {
              $cssource .= "\n";
              $cssource .= "\t\t{\n";
              $cssource .= "\t\t\tif (${name}Changing != null)\n";
              $cssource .= "\t\t\t{\n";
              $cssource .= "\t\t\t\t${name}Changing(this, e);\n";
              $cssource .= "\t\t\t}\n";
              $cssource .= "\t\t}\n";
            }
          }
          if ($flags =~ /D/)
          {
            $header .= "\t";
            my $prefix = '';
            if ($flags =~ /v/) { $prefix = 'virtual ' }
            elsif ($flags =~ /s/) { $prefix = 'static ' }
            $header .= $prefix;
            $header .= "void On${name}Changed(EventArgs^ e);\n";
            $source .= "void $classname\:\:On${name}Changed(EventArgs^ e)\n{\n" unless $abstract;
            $source .= "\tthis->${name}Changed(this, e);\n}\n\n" unless $abstract;
            $cssource .= "\t\t$access ";
               if ($flags =~ /s/) { $cssource .= 'static ' }
            elsif ($flags =~ /o/) { $cssource .= 'override ' }
            elsif ($flags =~ /a/) { $cssource .= 'abstract ' }
            elsif ($flags =~ /n/) { $cssource .= 'new ' }
            elsif ($flags =~ /v/) { $cssource .= 'virtual ' }
            $cssource .= "void On${name}Changed(EventArgs e)";
            if ($abstract)
            {
              $cssource .= ";\n";
            }
            else
            {
              $cssource .= "\n";
              $cssource .= "\t\t{\n";
              $cssource .= "\t\t\tif (${name}Changed != null)\n";
              $cssource .= "\t\t\t{\n";
              $cssource .= "\t\t\t\t${name}Changed(this, e);\n";
              $cssource .= "\t\t\t}\n";
              $cssource .= "\t\t}\n";
            }
          }
          $processed++;
        }
      }
      $header .= "\n" if ($processed > 0);
        
      #properties
      $processed = 0;
      for $prop (@properties)
      {
        $flags = $prop->{'flags'};
        
        $hidden = ( $flags =~ /h/ ? 1 : 0 );
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $prop->{'type'};
        $name = $prop->{'name'};
        my $accessors = $prop->{'accessors'};
        
        $type =~ s/\^+\s*$//g;
        
        $name2 = $name;
        $name2 =~ s/^([A-Z])/lc($1)/e;
        $name2 = "_$name2";

        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        $header .= "property $type $name";
        $cssource .= "\t\t$access ";
            if ($flags =~ /s/) { $cssource .= 'static ' }
        elsif ($flags =~ /o/) { $cssource .= 'override ' }
        elsif ($flags =~ /a/) { $cssource .= 'abstract ' }
        elsif ($flags =~ /n/) { $cssource .= 'new ' }
        elsif ($flags =~ /v/) { $cssource .= 'virtual ' }
        $cssource .= "$type $name";
        #$cssource 
        
        if ($flags =~ /[GS]/)
        {
          $header .= "\n\t{\n";
          $cssource .= "\n\t\t{\n";
          if ($flags =~ /G/)
          {
            $header .= "\t\t$type get(void)";
            $header .= " abstract" if ($flags =~ /a/);
            $header .= " override" if ($flags =~ /o/);
            $header .= " new" if ($flags =~ /n/);
            $header .= ";\n";
            if ($flags !~ /a/ and not $hidden)
            {
              $source .= "$type $classname\:\:$name\:\:get(void)\n{\n";
              $source .= "\treturn this->$name2;\n" if ($flags =~ /Q/);
              $source .= "}\n\n";
            }
            $cssource .= "\t\t\tget";
            if ($flags =~ /a/)
            {
              $cssource .= ";\n";
            }
            else
            {
              $cssource .= "\n\t\t\t{\n";
              #$cssource .= izrik::output_tree2({ accessors => $accessors }) . "\n";
              if (exists $accessors->{'get'})
              {
                $cssource .= "\t\t\t\t".(join";\n\t\t\t\t",(split/\s*\;\s*/,$accessors->{'get'})).";\n";
              }
              elsif ($flags =~ /Q/)
              {
                $cssource .= "\t\t\t\treturn $name2;\n";
              }
              $cssource .= "\t\t\t}\n";
            }
          }
          if ($flags =~ /G/ and $flags =~ /S/)
          {
            $cssource .= "\n";
          }
          if ($flags =~ /S/)
          {
            $header .= "\t\tvoid set($type new$name)";
            $header .= " abstract" if ($flags =~ /a/);
            $header .= " override" if ($flags =~ /o/);
            $header .= " new" if ($flags =~ /n/);
            $header .= ";\n";
            if ($flags !~ /a/ and not $hidden)
            {
              $source .= "void $classname\:\:$name\:\:set($type new$name)\n{\n";
              if ($flags =~ /Q/)
              {
                $source .= "\tif (this->$name2 != new$name)\n\t{\n";
                $source .= "\t\tthis->On${name}Changing(gcnew EventArgs());\n\n" if $flags =~ /C/;
                $source .= "\t\tthis->$name2 = new$name;\n";
                $source .= "\n\t\tthis->On${name}Changed(gcnew EventArgs());\n" if $flags =~ /D/;
                $source .= "\t}\n";
              }
              $source .= "}\n\n";
            }
            $cssource .= "\t\t\tset";
            if ($flags =~ /a/)
            {
              $cssource .= ";\n";
            }
            else
            {
              $cssource .= "\n\t\t\t{\n";
              if (exists $accessors->{'set'})
              {
                $cssource .= "\t\t\t\t".(join";\n\t\t\t\t",(split/\s*\;\s*/,$accessors->{'set'})).";\n";
              }
              elsif ($flags =~ /Q/)
              {
                $cssource .= "\t\t\t\tif ($name2 != value)\n";
                $cssource .= "\t\t\t\t{\n";
                $cssource .= "\t\t\t\t\tOn${name}Changing(new EventArgs());\n\n" if $flags =~ /C/;
                $cssource .= "\t\t\t\t\t$name2 = value;\n";
                $cssource .= "\n\t\t\t\t\tOn${name}Changed(new EventArgs());\n" if $flags =~ /D/;
                $cssource .= "\t\t\t\t}\n";
              }
              $cssource .= "\t\t\t}\n";
            }
          }
          $header .= "\t}";
          $cssource .= "\t\t}";
        }
        else
        {
          $header .= ';';
          $cssource .= ';';
        }
        $header .= "\n";
        $cssource .= "\n";
        $processed++;
      }
      $header .= "\n" if ($processed > 0);
      $cssource .= "\n" if ($processed > 0);
      
      #events
      $processed = 0;
      for $event (@events)
      {
        $flags = $event->{'flags'};
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $prop->{'type'};
        $name = $prop->{'name'};
        $type =~ s/\^+\s*$//g;
        
        $header .= "\t";
        $cssource .= "\t\t$access ";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
           if ($flags =~ /a/) { $cssource .= 'abstract ' }
        elsif ($flags =~ /o/) { $cssource .= 'override ' }
        elsif ($flags =~ /n/) { $cssource .= 'new ' }
        elsif ($flags =~ /v/) { $cssource .= 'virtual ' }
        elsif ($flags =~ /s/) { $cssource .= 'static ' }

        $header .= "event $type $name;\n";
        $cssource .= "event $type $name;\n";
        $processed++;
      }
      if ($access eq 'public')
      {
        for $prop (@properties)
        {
          $flags = $prop->{'flags'};
          
          next if $flags =~ /[pr]/;
          next unless $flags =~ /[CD]/;

          $name = $prop->{'name'};
          
          if ($flags =~ /C/)
          {
            $header .= "\t";
            if ($flags =~ /v/) { $header .= 'virtual ' }
            elsif ($flags =~ /s/) { $header .= 'static ' }
            $header .= "event EventHandler^ ${name}Changing;\n"; #CancelEventHandler?

            $cssource .= "\t\t$access ";
              if ($flags =~ /a/) { $cssource .= 'abstract ' }
            elsif ($flags =~ /o/) { $cssource .= 'override ' }
            elsif ($flags =~ /n/) { $cssource .= 'new ' }
            elsif ($flags =~ /v/) { $cssource .= 'virtual ' }
            elsif ($flags =~ /s/) { $cssource .= 'static ' }
            $cssource .= "event EventHandler ${name}Changing;\n";
          }
          if ($flags =~ /D/)
          {
            $header .= "\t";
            if ($flags =~ /v/) { $header .= 'virtual ' }
            elsif ($flags =~ /s/) { $header .= 'static ' }
            $header .= "event EventHandler^ ${name}Changed;\n";

            $cssource .= "\t\t$access ";
              if ($flags =~ /a/) { $cssource .= 'abstract ' }
            elsif ($flags =~ /o/) { $cssource .= 'override ' }
            elsif ($flags =~ /n/) { $cssource .= 'new ' }
            elsif ($flags =~ /v/) { $cssource .= 'virtual ' }
            elsif ($flags =~ /s/) { $cssource .= 'static ' }
            $cssource .= "event EventHandler ${name}Changed;\n";
          }
          $processed++;
        }
      }
      $header .= "\n" if ($processed > 0);
      $cssource .= "\n" if ($processed > 0);
        
      #fields
      $processed = 0;
      for $field (@fields)
      {
        $flags = $field->{'flags'};
        
        if ($access eq 'public') { next if $flags =~ /[pr]/ }
        elsif ($access eq 'protected') { next if $flags =~ /[r]/ or $flags !~ /p/ }
        elsif ($access eq 'private') { next if $flags !~ /r/ }
        
        $type = $field->{'type'};
        $name = $field->{'name'};
        $type =~ s/\^+\s*$//g;
        
        $header .= "\t";
        
        if ($flags =~ /v/) { $header .= 'virtual ' }
        elsif ($flags =~ /s/) { $header .= 'static ' }
        
        $header .= "$type $name;\n";
        
        $cssource .= "\t\t";
        if ($flags =~ /s/) { $cssource .= 'static ' }
        $cssource .= "$type $name;\n";
        
        $processed++;
      }
      if ($access eq 'private')
      {
        for $prop (@properties)
        {
          $flags = $prop->{'flags'};
          
          next if $flags =~ /[pr]/;
          next unless $flags =~ /Q/;

          $name = $prop->{'name'};
          $type = $prop->{'type'};
          $name2 = $name;
          $name2 =~ s/^([A-Z])/lc($1)/e;
          $name2 = "_$name2";

          $header .= "\t$type\t$name2;\n";
          $type =~ s/\^//g;
          $cssource .= "\t\tprivate $type $name2;\n";
          $processed++;
        }
      }
      $header .= "\n" if ($processed > 0);
      $cssource .= "\n" if ($processed > 0);
    }

    $header .= "};\n\n\n\n";
    $source .= "\n\n\n\n";
    $cssource .= "\t}\n}\n\n\n";
    for (@namespaces)
    {
      $header .= "} ";
      $source .= "} ";
    }
    $header .= "\n\n\n\n";
    
    push @outputs, { header => $header, source => $source, classname => $classname, cssource => $cssource, filename => $filename };
  }
  
  return \@outputs;
}

sub buildclass2
{
  return buildclass2_constructoutputs(buildclass2_parselines(shift));
}

sub buildclass2_getformat
{
  return q<#
# Namespace(s)`
#  [flags?]class name[:base class|interface|interface|...]`
#  [flags?]method type:method name([?flags]param type:param name![flags?]param type:param name!...){ statements? }|[flags?]method type...`
#  [flags?]property type:property name[{[get{ statements? }][!][set{ statements? }]}]|[flags?]property type:property name...`
#  [flags?]event type:event name|[flags?]event type:event name|...`
#  [flags?]field type:field name|[flags?]field type:field name|...`
#
#flags:
# v - virtual
# s - static
# a - abstract
# o - override
# n - new
# G - get
# S - set
# p - protected
# r - private
# Q - populate property
# C - property has 'Changing' event
# D - property has 'Changed' event
# h - hidden 
# i - initialize in constructor
# l - delete in destructor
# L - is a collection (Clear() in the destructor)
# u - #include type's header
# z - suppress default constructor
# x - suppress default destructor
# P - partial class
#
#proposed new flags:
#
# g(ABC...) - generic
#>

}

1;



