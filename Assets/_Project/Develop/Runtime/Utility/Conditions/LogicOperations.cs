#region

using System;

#endregion

namespace Runtime.Utility.Conditions
{
    public class LogicOperations
    {
        public static Func<bool, bool, bool> And()
        {
            return (a, b) => a && b;
        }

        public static Func<bool, bool, bool> Or()
        {
            return (a, b) => a || b;
        }
    }
}