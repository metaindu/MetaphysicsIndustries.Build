

/*****************************************************************************
 *                                                                           *
 *  Hazhmar.cs                                                               *
 *  20 September 2007                                                        *
 *  Project: Unnamed Project                                                 *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

namespace Kekussos
{
	class Hazhmar
    {
		public int DoStuff(int param_0, Orko asdf, Inbeena qwerty, Inbeena uiop)
		{
			string stuff;

			this._name = this._name + "+";
			if (this.Name.Length > 5)
			{
				return this.Name.Length;
			}
			else
			{
                return this.DoStuff(1, null, null, null);
			}
			return stuff.Length;
		}

		public string Name
		{
			get
			{
				return this._name;
			}
		}

		public event System.EventHandler StuffWasDone;

		public string _name;

    }

}

