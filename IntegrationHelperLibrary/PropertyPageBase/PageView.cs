/***************************************************************************

Copyright (c) Microsoft Corporation. All rights reserved.
This code is licensed under the Visual Studio SDK license terms.
THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.

***************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualStudio;

namespace PropertyPageBase
{
	public class PageView : UserControl, IPageView, IPropertyPageUI
	{
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		public PageView()
		{
		}

		public PageView(IPageViewSite pageViewSite)
		{
			m_propertyControlMap = new PropertyControlMap(pageViewSite, this, PropertyControlTable);
		}

		private PropertyControlMap m_propertyControlMap;

		virtual protected PropertyControlTable PropertyControlTable
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		private void TextBox_Validated(object sender, EventArgs e)
		{
			TextBox senderTextBox = sender as TextBox;
			if (UserEditComplete != null)
				UserEditComplete(senderTextBox.Name, senderTextBox.Text);
		}

		void CheckBox_CheckedChanged(object sender, EventArgs e)
		{
			CheckBox senderCheckBox = sender as CheckBox;
			if (UserEditComplete != null)
				UserEditComplete(senderCheckBox.Name, senderCheckBox.Checked.ToString());
		}

		#region IPropertyPageUI Members

		public event UserEditCompleteHandler UserEditComplete;

		public string GetControlValue(string controlName)
		{
			Control controlWithValue = this.Controls[controlName];
			if (typeof(CheckBox).IsAssignableFrom(controlWithValue.GetType()))
			{
				CheckBox checkboxWithValue = controlWithValue as CheckBox;
				return checkboxWithValue.Checked.ToString();
			}
			else if (typeof(TextBox).IsAssignableFrom(controlWithValue.GetType()))
			{
				TextBox textboxWithValue = controlWithValue as TextBox;
				return textboxWithValue.Text;
			}
			else
				throw new ArgumentOutOfRangeException();
		}

		public void SetControlValue(string controlName, string value)
		{
			Control controlToChange = this.Controls[controlName];
			if (controlToChange.GetType() == typeof(CheckBox))
			{
				bool boxIsChecked;
				if (!bool.TryParse(value, out boxIsChecked))
					boxIsChecked = false;
				CheckBox checkboxToChange = controlToChange as CheckBox;
				checkboxToChange.Checked = boxIsChecked;
			}
			else if (controlToChange.GetType() == typeof(TextBox))
			{
				TextBox textboxToChange = controlToChange as TextBox;
				textboxToChange.Text = value;
			}
		}

		#endregion

		#region IPageView Members

		public void Initialize(System.Windows.Forms.Control parentControl, System.Drawing.Rectangle rectangle)
		{
			this.SetBounds(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
			this.Parent = parentControl;
			m_propertyControlMap.InitializeControls();
			List<string> boundControlNames = PropertyControlTable.GetControlNames();
			foreach (string controlName in boundControlNames)
			{
				Control boundControl = Controls[controlName];
				if (typeof(TextBox).IsAssignableFrom(boundControl.GetType()))
				{
					TextBox boundTextBox = boundControl as TextBox;
					boundTextBox.Validated += new EventHandler(TextBox_Validated);
				}
				else if (typeof(CheckBox).IsAssignableFrom(boundControl.GetType()))
				{
					CheckBox boundCheckBox = boundControl as CheckBox;
					boundCheckBox.CheckedChanged += new EventHandler(CheckBox_CheckedChanged);
				}
			}
		}



		public void MoveView(System.Drawing.Rectangle rectangle)
		{
			this.Location = new Point(rectangle.X, rectangle.Y);
			this.Size = new Size(rectangle.Width, rectangle.Height);
		}

		public void ShowView()
		{
			this.Show();
		}

		public void HideView()
		{
			this.Hide();
		}

		public new void Dispose()
		{
			base.Dispose();
		}

		public int ProcessAccelerator(ref Message keyboardMessage)
		{
			Control destinationControl = Control.FromHandle(keyboardMessage.HWnd);
			bool messageProccessed = destinationControl.PreProcessMessage(ref keyboardMessage);
			if (messageProccessed)
				return VSConstants.S_OK;
			else
				return VSConstants.S_FALSE;
		}

		public Size ViewSize
		{
			get { return Size; }
		}
		
		public void RefreshPropertyValues()
		{
			m_propertyControlMap.InitializeControls();
		}

		#endregion
	}
}
