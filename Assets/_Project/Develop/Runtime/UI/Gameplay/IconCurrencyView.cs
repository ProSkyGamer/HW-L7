#region

using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Gameplay
{
    public class IconCurrencyView : MonoBehaviour, IView
    {
        [SerializeField] private IconTextView _iconTextView;
        [SerializeField] private Image _icon;

        public void SetCurrencyIcon(Sprite sprite)
        {
            _iconTextView.SetImage(sprite);
        }

        public void SetCurrencyValue(string value)
        {
            _iconTextView.SetText(value);
        }

        public void SetIcon(Sprite sprite)
        {
            _icon.sprite = sprite;
        }
    }
}