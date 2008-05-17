using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Ruby
{
    public class VerificationError
    {
        public VerificationError(RubyElement element, Terminal terminal, string message)
        {
            _element = element;
            _terminal = terminal;
            _message = message;
        }

        private RubyElement _element;
        public RubyElement Element
        {
            get { return _element; }
        }
        private Terminal _terminal;
        public Terminal Terminal
        {
            get { return _terminal; }
        }
        private string _message;
        public string Message
        {
            get { return _message; }
        }
    }
}
