using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Exceptions
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException()
        {
        }

        public BusinessRuleException(string businessRuleError)
            : base(businessRuleError)
        {
            _ruleErrors.Add(businessRuleError);
        }

        public BusinessRuleException(int errorNumber, string businessRuleError)
            : base(businessRuleError)
        {
            this.ErrorNumber = ErrorNumber;
            _ruleErrors.Add(businessRuleError);
        }

        private List<string> _ruleErrors = new List<string>(1);

        public List<string> RuleErrors
        {
            get { return _ruleErrors; }
            set { _ruleErrors = value; }
        }

        /// <summary>
        /// optional error number that can be returned. perhaps the calling code knows or expects 
        /// </summary>
        public int ErrorNumber { get; set; }
    }
}

