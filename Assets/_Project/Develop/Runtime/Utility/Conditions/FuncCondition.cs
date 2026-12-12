#region

using System;

#endregion

namespace Runtime.Utility.Conditions
{
    public class FuncCondition : ICondition
    {
        private readonly Func<bool> _func;

        public FuncCondition(Func<bool> func)
        {
            _func = func;
        }

        public bool Evaluate()
        {
            return _func?.Invoke() ?? false;
        }
    }
}