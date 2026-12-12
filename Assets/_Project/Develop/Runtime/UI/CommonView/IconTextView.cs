#region

using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.CommonView
{
    public class IconTextView : MonoBehaviour, IView
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Image _image;

        public void SetText(string text)
        {
            _text.text = text;
        }

        public void SetImage(Sprite sprite)
        {
            _image.sprite = sprite;
        }
    }
}