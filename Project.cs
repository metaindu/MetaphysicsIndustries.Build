
/*****************************************************************************
 *                                                                           *
 *  Project.cs                                                               *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class that contains all the information about a group of               *
 *    automatically-created types and interconnections.                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Project : Namespace//ProjectElement//, ISerializable
    {
        public Project()
        {
            //_name = "Unnamed Project";
            //_author = "Richard Sartor";
            //_company = "Metaphysics Industries, Inc.";
            //_description = "Unnamed Project";

            _interlinkings = new ProjectInterlinkingParentChildrenCollection(this);
        }

        public override void Dispose()
        {
            //_globalNamespace.Dispose();
            _interlinkings.Dispose();

            base.Dispose();
        }


        public string[] GenerateHeader(string filename, string description)
        {
            return HeaderServices.GenerateHeader(filename, Name, Author, Company, description);
        }


        public virtual string Company
        {
            get
            {
                return _company;
            }
            set
            {
                if (_company != value)
                {
                    _company = value;
                }
            }
        }

        public virtual string Author
        {
            get
            {
                return _author;
            }
            set
            {
                if (_author != value)
                {
                    _author = value;
                }
            }
        }

        private string _description;
        public virtual string Description
        {
            get { return _description; }
            set { _description = value; }
        }


        private ProjectInterlinkingParentChildrenCollection _interlinkings;
        public virtual ProjectInterlinkingParentChildrenCollection Interlinkings
        {
            get
            {
                return _interlinkings;
            }
        }

        //public void GatherTypes(ICollection<Type> types)
        //{
        //    if (types == null) { throw new ArgumentNullException("types"); }

        //    GlobalNamespace.GatherTypes(types);
        //}

        private string _name = string.Empty;
        private string _author = string.Empty;
        //private Namespace _globalNamespace;
        private string _company = string.Empty;

        public override Project ParentProject
        {
            get { return this; }
        }
    }
}
