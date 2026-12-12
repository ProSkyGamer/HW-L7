#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Utility.Conditions
{
    public class CompositeCondition : ICompositeCondition
    {
        private readonly List<ICondition> _conditions = new();
        private readonly Func<bool, bool, bool> _equation;

        public CompositeCondition() : this(LogicOperations.And())
        {
        }

        public CompositeCondition(Func<bool, bool, bool> equation)
        {
            _equation = equation;
        }

        public bool Evaluate()
        {
            bool result = false;

            if (_conditions.Count == 1)
            {
                result = _conditions[0].Evaluate();
            }
            else if (_conditions.Count > 1)
            {
                result = _equation.Invoke(_conditions[0].Evaluate(), _conditions[1].Evaluate());

                for (int i = 2; i < _conditions.Count; i++)
                    result = _equation.Invoke(result, _conditions[i].Evaluate());
            }

            return result;
        }

        public ICompositeCondition Add(ICondition condition)
        {
            _conditions.Add(condition);

            return this;
        }
    }
}