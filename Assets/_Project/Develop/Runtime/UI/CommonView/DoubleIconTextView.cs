#region

using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.CommonView
{
    public class DoubleIconTextView : MonoBehaviour, IView
    {
        [SerializeField] private Image _firstIcon;
        [SerializeField] private Image _secondIcon;
        [SerializeField] private TextMeshProUGUI _text;

        public void HideBothIcons()
        {
            _firstIcon.gameObject.SetActive(false);
            _secondIcon.gameObject.SetActive(false);
        }

        public void ShowFirstIcon()
        {
            _firstIcon.gameObject.SetActive(true);
        }

        public void ShowSecondIcon()
        {
            _secondIcon.gameObject.SetActive(true);
        }

        public void SetFirstIcon(Sprite sprite)
        {
            _firstIcon.sprite = sprite;
        }

        public void SetSecondIcon(Sprite sprite)
        {
            _secondIcon.sprite = sprite;
        }

        public void SetText(string text)
        {
            _text.text = text;
        }
    }
}