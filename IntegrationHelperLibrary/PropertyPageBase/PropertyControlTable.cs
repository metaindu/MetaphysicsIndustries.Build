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

namespace PropertyPageBase
{
	public class PropertyControlTable
	{
		private Dictionary<string, string> m_controlNameIndex = new Dictionary<string, string>();
		private Dictionary<string, string> m_propertyNameIndex = new Dictionary<string, string>();

		public void Add(string propertyName, string controlName)
		{
			m_controlNameIndex.Add(controlName, propertyName);
			m_propertyNameIndex.Add(propertyName, controlName);
		}

		public string GetControlNameFromPropertyName(string propertyName)
		{
			if (m_propertyNameIndex.ContainsKey(propertyName))
				return m_propertyNameIndex[propertyName];
			else
				return null;
		}

		public string GetPropertyNameFromControlName(string controlName)
		{
			if (m_controlNameIndex.ContainsKey(controlName))
				return m_controlNameIndex[controlName];
			else
				return null;
		}

		public void Remove(string propertyName, string controlName)
		{
			m_controlNameIndex.Remove(controlName);
			m_propertyNameIndex.Remove(propertyName);
		}

		public List<string> GetPropertyNames()
		{
			string[] keys = new string[m_propertyNameIndex.Count];
			m_propertyNameIndex.Keys.CopyTo(keys, 0);
			return new List<string>(keys);
		}

		public List<string> GetControlNames()
		{
			string[] keys = new string[m_controlNameIndex.Count];
			m_controlNameIndex.Keys.CopyTo(keys, 0);
			return new List<string>(keys);
		}
	}
}
