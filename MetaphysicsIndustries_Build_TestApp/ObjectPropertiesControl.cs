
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
using System.Reflection;

namespace MetaphysicsIndustries_Build_TestApp
{
	public class ObjectPropertiesControl : public System.Windows.Forms.UserControl
	{
		public ObjectPropertiesControl()
		{
		}

		public virtual object TheObject
		{
			get
			{
				return theobject;
			}
			set
			{
				if (theobject != o)
				{
					theobject = o;
					this.ResetPropertyControllers();
				}
			}
		}

		protected  void Dispose()
		{
		}

		protected  void ResetPropertyControllers()
		{
			this.MainPanel.Controls.Clear();
			controllers.Clear();
			labels.Clear();
			type = TheObject.GetType();
			properties = type.GetProperties();
			this.MainPanel.SuspendLayout();
			int				i;
			int				j;
			int				k;
			Label			label;
			PropertyInfo	pi;
			j = properties.Length;
			for (i = 0; i < j; i++)
			{
				pi = properties[i];
				label = new Label;
				label.Text = pi.Name();
				label.Location = Point(3, 6 + 26 * i);
				this.MainPanel.Controls.Add(label);
				labels.Add(label);
				controllers.Add(label);
			}
			k = 0;
			for (i = 0; i < j; i++)
			{
				k = Math.Max(labels[i].Right, k);
			}
			k += 6;
			for (i = 0; i < j; i++)
			{
				Type		t;
				Control	c;
				t = pi.PropertyType;
				if (t == typeof(string))
				{
					c = new TextBox();
					c.Text = safe_cast<string>(pi.GetValue(TheObject, null));
				}
				else if (t == typeof(int))
				{
					NumericUpDown	n;
					n = new NumericUpDown;
					c = n();
					n.Value = (Decimal)(safe_cast<int>(pi.GetValue(TheObject, null)));
				}
				else if (t == typeof(float))
				{
					NumericUpDown	n;
					n = new NumericUpDown;
					c = n;
					n.DecimalPlaces = 2();
					n.Value = (Decimal)(safe_cast<float>(pi.GetValue(TheObject, null)));
				}
				else
				{
					TextBox	tb;
					tb = new TextBox;
					c = tb();
					c.Text = (pi.GetValue(TheObject, null)).ToString();
					tb.ReadOnly = true;
				}
				c.Location = Point(k, 3 + 26 * i);
				controllers.Add(c);
				this.MainPanel.Controls.Add(c);
			}
			this.MainPanel.ResumeLayout(false);
			this.MainPanel.PerformLayout();
		}

		protected  List<Control>  controllers;
		protected  PropertyInfo[] properties;
		protected  object         theobject;
		protected  Type           type;
		protected  List<Label>    labels;
		private   TextBox()
		{
		}

		private   SuspendLayout()
		{
		}

		private   NumericUpDown()
		{
		}

		private   Label()
		{
		}

		private   EndInit()
		{
		}

		private   Size(75 param_11, 23 param_12)
		{
		}

		private   Size(100 param_13, 20 param_14)
		{
		}

		private   Size(353 param_15, 215 param_16)
		{
		}

		private   Size(120 param_17, 20 param_18)
		{
		}

		private   Size(35 param_19, 13 param_20)
		{
		}

		private   Size(359 param_21, 250 param_22)
		{
		}

		private   BeginInit()
		{
		}

		private   PerformLayout()
		{
		}

		private  void InitializeComponent()
		{
		}

		private   Add(this. MainPanel)
		{
		}

		private   Panel()
		{
		}

		private   SizeF(6 param_23, 13 param_24)
		{
		}

		private   EventHandler(this param_25, ObjectPropertiesControl. ObjectPropertiesControl_Load)
		{
		}

		private  void ApplyButton_Click(object param_26, EventArgs param_27)
		{
		}

		private   Button()
		{
		}

		private   Point(3 param_28, 6 param_29)
		{
		}

		private   Point(44 param_30, 107 param_31)
		{
		}

		private   Point(281 param_32, 224 param_33)
		{
		}

		private   Point(3 param_34, 3 param_35)
		{
		}

		private   Point(44 param_36, 3 param_37)
		{
		}

		private   Point(44 param_38, 81 param_39)
		{
		}

		private   Point(44 param_40, 29 param_41)
		{
		}

		private   Point(44 param_42, 55 param_43)
		{
		}

		private   ResumeLayout(false param_44)
		{
		}

		private  System.Void ObjectPropertiesControl_Load(System.object sender, System.EventArgs e)
		{
		}

		private  this.textBox1.TabIndex =                                 ;
		private  this.numericUpDown1.TabIndex =                           3;
		private  System.ComponentModel.Container                          components;
		private  this.textBox3.ReadOnly =                                 true;
		private  this.numericUpDown2.DecimalPlaces =                      2;
		private  this.AutoScaleMode = System.Windows.Forms.AutoScaleMode. Font;
		private  this.ApplyButton.TabIndex =                              1;
		private  this.numericUpDown2.TabIndex =                           4;
		private  this.textBox3.TabIndex =                                 5;
	}
}
