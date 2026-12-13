#region

using DG.Tweening;

#endregion

namespace Runtime.UI.Core
{
    public interface IShowableView : IView
    {
        public Tween Show();
        public Tween Hide();
    }
}