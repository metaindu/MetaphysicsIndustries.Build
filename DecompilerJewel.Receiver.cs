using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public class Receiver
        {
            public Receiver()
            {
                _sources = new ReceiverSourceNeighborCollection(this);
            }

            private ReceiverSourceNeighborCollection _sources;
            public ReceiverSourceNeighborCollection Sources
            {
                get { return _sources; }
            }

            private JewelElement _parentJewelElement;
            public JewelElement ParentJewelElement
            {
                get { return _parentJewelElement; }
                set
                {
                    if (value != _parentJewelElement)
                    {
                        if (_parentJewelElement != null)
                        {
                            _parentJewelElement.Receivers.Remove(this);
                        }

                        Sources.Clear();

                        _parentJewelElement = value;

                        if (_parentJewelElement != null)
                        {
                            _parentJewelElement.Receivers.Add(this);
                        }
                    }
                }
            }

        }
    }
}
