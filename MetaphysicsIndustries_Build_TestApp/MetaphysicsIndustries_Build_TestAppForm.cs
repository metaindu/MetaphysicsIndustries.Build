
//auto-generated header
/*****************************************************************************
 *                                                                           *
 *  19 December 2007                                                         *
 *  Copyright © 2007                                                         *
 *                                                                           *
 *  Converted from C++ to C# on 19 December 2007                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Drawing;

namespace MetaphysicsIndustries_Build_TestApp
{
	public class MetaphysicsIndustries_Build_TestAppForm : public System.Windows.Forms.Form
	{
		public MetaphysicsIndustries_Build_TestAppForm()
		{
		}

		public virtual ObjectPropertiesControl TheControl
		{
			get
			{
				return thecontrol;
			}
			set
			{
				if (thecontrol != opc)
				{
					thecontrol = opc;
					if (opc != null)
					{
						this.SuspendLayout();
						this.Controls.Add(opc);
						opc.Dock = System.Windows.Forms.DockStyle.Fill;
						opc.Location = System.Drawing.Point(0, 0);
						opc.Name = L"TheControl";
						opc.Size = System.Drawing.Size(292, 273);
						opc.TabIndex = 0;
						opc.Visible = true;
						this.MinimumSize = opc.Size;
						this.ResumeLayout(false);
						this.PerformLayout();
					}
				}
			}
		}

		protected  void Dispose()
		{
		}

		protected  ObjectPropertiesControl thecontrol;
		private   TextBox()
		{
		}

		private   Add(this. textBox1)
		{
		}

		private   SizeF(6 param_5, 13 param_6)
		{
		}

		private   EventHandler(this param_7, MetaphysicsIndustries_Build_TestAppForm. MetaphysicsIndustries_Build_TestAppForm_Load)
		{
		}

		private   SuspendLayout()
		{
		}

		private   Size(292 param_8, 273 param_9)
		{
		}

		private  System.Void textBox1_DoubleClick(System.object sender, System.EventArgs e)
		{
			(new DiamondControl_TestForm()).ShowDialog(this);
		}

		private  System.Void MetaphysicsIndustries_Build_TestAppForm_Load(System.object sender, System.EventArgs e)
		{
		}

		private   PerformLayout()
		{
		}

		private   ResumeLayout(false param_10)
		{
		}

		private  void InitializeComponent()
		{
		}

		private   Point(, )
		{
		}

		private  this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.    Font;
		private  this.textBox1.TabIndex =                                    ;
		private  this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars. Both;
		private  this.textBox1.Dock = System.Windows.Forms.DockStyle.        Fill;
		private  System.ComponentModel.Container                             components;
		private  this.textBox1.Multiline =                                   true;
	}
}
