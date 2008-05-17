using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    public class PropertyRepWrapper<TPropType, TDummyType> : PropertyRepWrapperBase, IPropertyRep<TPropType, TDummyType>
    {
        private IPropertyRep<TPropType, TDummyType> _propertyRep;
        public PropertyRepWrapper(IPropertyRep<TPropType, TDummyType> propertyRep)
        {
            _propertyRep = propertyRep;
        }

        public TPropType Property
        {
            get { return _propertyRep.Property; }
            set { _propertyRep.Property = value; }
        }

        public IPropertyRep<TPropType, TDummyType> Parent
        {
            get { return _propertyRep; }
        }

        public override System.Type PropertyType
        {
            get { return typeof(TPropType); }
        }

        public override object PropertyBase
        {
            get { return Property; }
            set { Property = (TPropType)value; }
        }

        public override object ParentObject
        {
            get { return _propertyRep; }
        }
    }
}
