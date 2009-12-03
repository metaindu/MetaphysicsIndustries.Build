using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using MetaphysicsIndustries.Serialization;
using System.Diagnostics;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    //[CustomInstantiationAttribute("CreateSystemEventForDeserialization")]
    public class SystemEvent : Event//, ICustomSerialization
    {
        public static SystemEvent GetSystemEvent(System.Type parentType, EventInfo property)
        {
            if (SystemEvents.ContainsKey(property))
            {
                return SystemEvents[property];
            }

            SystemEvent newEvent = new SystemEvent(property);
            SystemEvents[property] = newEvent;
            newEvent.ParentType = SystemType.GetSystemType(parentType);
            return newEvent;
        }

        //public static SystemEvent CreateSystemEventForDeserialization(Deserializer des, IEnumerable<string> lines)
        //{
        //    StringEnumerator enu = new StringEnumerator(lines.GetEnumerator());
        //    KeyValuePair<System.Type, EventInfo> pair = ParseEventName(enu.GetNext());
        //    return GetSystemEvent(pair.Key, pair.Value);
        //}

        //public static KeyValuePair<System.Type, EventInfo> ParseEventName(string propertyString)
        //{
        //    string[] strings = propertyString.Split(',');
        //    if (string.IsNullOrEmpty(strings[strings.Length - 1]))
        //    {
        //        Array.Resize(ref strings, strings.Length - 1);
        //    }

        //    string parentTypeName = Serializer.UnMakeHex(strings[0]);
        //    string propertyName = Serializer.UnMakeHex(strings[1]);
        //    System.Type parentType = Serializer.ParseTypeNameS(parentTypeName);

        //    if (strings.Length < 2)
        //    {
        //        throw new InvalidOperationException("invalid number of parameters");
        //    }
        //    //else if (strings.Length == 2)
        //    //{
        //    //    return new KeyValuePair<System.Type, EventInfo>(parentType, parentType.GetEvent(propertyName));
        //    //}

        //    System.Type[] parameterTypes = new System.Type[strings.Length - 2];

        //    int i;
        //    for (i = 2; i < strings.Length; i++)
        //    {
        //        string parameterTypeName = Serializer.UnMakeHex(strings[i]);
        //        parameterTypes[i - 2] = Serializer.ParseTypeNameS(parameterTypeName);
        //    }

        //    return new KeyValuePair<System.Type, EventInfo>(parentType, parentType.GetEvent(propertyName));
        //}

        //public override void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(FormatEventName((ParentType as ISystemType).InternalType, InternalEvent));
        //}

        //public string FormatEventName(System.Type parentType, EventInfo propertyInfo)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(parentType, ProjectElement.DecideAssemblyVersion)));
        //    sb.Append(",");
        //    sb.Append(Serializer.MakeHex(propertyInfo.Name));
        //    //sb.Append(",");
        //    //foreach (ParameterInfo pi in propertyInfo.GetIndexParameters())
        //    //{
        //    //    sb.Append(Serializer.MakeHex(Serializer.FormatTypeName(pi.ParameterType)));
        //    //    sb.Append(",");
        //    //}
        //    return sb.ToString();

        //}

        //public override void Deserialize(DeserializationContext des)
        //{
        //}

        private static Dictionary<EventInfo, SystemEvent> _systemEvents = new Dictionary<EventInfo, SystemEvent>();
        protected static Dictionary<EventInfo, SystemEvent> SystemEvents
        {
            get { return _systemEvents; }
        }

        protected SystemEvent(EventInfo internalEvent)
        {
            if (internalEvent == null) { throw new ArgumentNullException("internalEvent"); }

            base.EventType = null;

            _internalEvent = internalEvent;
        }

        public override ProjectElement BeginClone()
        {
            return new Event();
        }
        //public override ProjectElement Clone()
        //{
        //    throw new NotImplementedException();
        //}

        public EventInfo InternalEvent
        {
            get
            {
                return _internalEvent;
            }
        }

        public override string Name
        {
            get
            {
                return InternalEvent.Name;
            }
        }


        public override Type EventType
        {
            get
            {
                if (base.EventType == null)
                {
                    base.EventType = SystemType.GetSystemType(InternalEvent.EventHandlerType);
                }

                return base.EventType;
            }
            set
            {
            }
        }

        private EventInfo _internalEvent;

        //#region ICustomSerialization Members

        //public void Deserialize(IEnumerable<string> lines)
        //{
        //}

        //public IEnumerable<string> Serialize()
        //{
        //    return new string[] { FormatEventName((ParentType as ISystemType).InternalType, InternalEvent) };
        //}

        //#endregion
    }
}
