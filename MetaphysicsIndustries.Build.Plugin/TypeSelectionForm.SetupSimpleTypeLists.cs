
/*****************************************************************************
 *                                                                           *
 *  TypeSelectionForm.cs                                                     *
 *  12 February 2007                                                         *
 *  Project:                                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A form class that allows the user to select a type for a member,         *
 *    parameter, etc.                                                        *
 *                                                                           *
 *  This function initializes the list of types that appear in the           *
 *    Simple Types tab.                                                      *
 *                                                                           *
 *  This file is auto-generated.                                             *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using System.Windows.Forms;



namespace MetaphysicsIndustries.Build.Plugin
{

	public partial class TypeSelectionForm : Form
	{

		void SetupSimpleTypeLists()
		{
			this.simpletypes = new List<Build.Type>();
			this.simpletypesdisplay = new List<string>();

            this.simpletypes.Add(new SystemType(typeof(void)));
			this.simpletypesdisplay.Add("void");

            this.simpletypes.Add(new SystemType(typeof(System.Boolean)));
			this.simpletypesdisplay.Add("bool");

            this.simpletypes.Add(new SystemType(typeof(System.SByte)));
			this.simpletypesdisplay.Add("char");

            this.simpletypes.Add(new SystemType(typeof(System.Byte)));
			this.simpletypesdisplay.Add("unsigned char");

            this.simpletypes.Add(new SystemType(typeof(System.Int16)));
			this.simpletypesdisplay.Add("short");

            this.simpletypes.Add(new SystemType(typeof(System.UInt16)));
			this.simpletypesdisplay.Add("unsigned short");

            this.simpletypes.Add(new SystemType(typeof(System.Int32)));
			this.simpletypesdisplay.Add("int");

            this.simpletypes.Add(new SystemType(typeof(System.UInt32)));
			this.simpletypesdisplay.Add("unsigned int");

            this.simpletypes.Add(new SystemType(typeof(System.Int64)));
			this.simpletypesdisplay.Add("__int64");

            this.simpletypes.Add(new SystemType(typeof(System.UInt64)));
			this.simpletypesdisplay.Add("unsigned __int64");

            this.simpletypes.Add(new SystemType(typeof(System.Single)));
			this.simpletypesdisplay.Add("float");

            this.simpletypes.Add(new SystemType(typeof(System.Double)));
			this.simpletypesdisplay.Add("double");

            this.simpletypes.Add(new SystemType(typeof(System.Object)));
			this.simpletypesdisplay.Add("Object");

			this.simpletypes.Add(new SystemType(typeof(System.String)));
			this.simpletypesdisplay.Add("String");

		}



	}
}



