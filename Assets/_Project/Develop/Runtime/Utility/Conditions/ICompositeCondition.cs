namespace Runtime.Utility.Conditions
{
    public interface ICompositeCondition : ICondition
    {
        public ICompositeCondition Add(ICondition condition);
    }
}