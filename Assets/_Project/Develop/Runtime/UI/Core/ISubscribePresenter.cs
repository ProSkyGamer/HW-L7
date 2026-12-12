namespace Runtime.UI.Core
{
    public interface ISubscribePresenter : IPresenter
    {
        public void Subscribe();
        public void Unsubscribe();
    }
}