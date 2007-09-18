
/*****************************************************************************
 *                                                                           *
 *  LoadIntNumericConstantIlStatement.cs                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 15 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load int numeric constant il il".             *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{

	public class LoadIntNumericConstantIlStatement : IlStatement
	{
		public LoadIntNumericConstantIlStatement()
		{
		}

		public LoadIntNumericConstantIlStatement(long initialValue)
		{
			_value = initialValue;
		}


		public override byte[] GetExtraBytes(CilRenderingManager man)
		{
			if (Value <= 8 && Value >= -1){return new byte[]{};
			}else if (Value <= sbyte.MaxValue && Value >= sbyte.MinValue){return man.RenderInt8((int)Value);
			}else if (Value <= int.MaxValue && Value >= int.MinValue){return man.RenderInt32((int)Value);
			}else{return man.RenderInt64(Value);
			};
		}

		public virtual long Value
		{
			get
			{
				return _value;
			}

			set
			{
				if (_value != value)
				{
					OnValueChanging(new EventArgs());

					_value = value;

					OnValueChanged(new EventArgs());
				}
			}
		}
		public override byte IlByte
		{
			get
			{
				if (Value == -1) { return 0x15;
				}else if (Value == 0)  { return 0x16;
				}else if (Value == 1)  { return 0x17;
				}else if (Value == 2)  { return 0x18;
				}else if (Value == 3)  { return 0x19;
				}else if (Value == 4)  { return 0x1A;
				}else if (Value == 5)  { return 0x1B;
				}else if (Value == 6)  { return 0x1C;
				}else if (Value == 7)  { return 0x1D;
				}else if (Value == 8)  { return 0x1E;
				}else if (Value <= sbyte.MaxValue && Value >= sbyte.MinValue){return 0x1F;
				}else if (Value <= int.MaxValue && Value >= int.MinValue){return 0x20;
				}else{return 0x21;
				};
			}
		}
		public override bool HasExtraBytes
		{
			get
			{
				 return (Value < -1 || Value > 8);
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(Value.ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = long.Parse(lines.GetNext());
		}

		protected virtual void OnValueChanging(EventArgs e)
		{
			if (ValueChanging != null)
			{
				ValueChanging(this, e);
			}
		}
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (ValueChanged != null)
			{
				ValueChanged(this, e);
			}
		}
		private long _value;

	}
}


