#region

using Runtime.UI.Core;
using TMPro;
using UnityEngine;

#endregion

namespace Runtime.UI.CommonView
{
    public class DoubleTextView : MonoBehaviour, IView
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _valueText;

        public void SetName(string name)
        {
            _nameText.text = name;
        }

        public void SetNameColor(Color color)
        {
            _nameText.color = color;
        }

        public void SetValue(string value)
        {
            _valueText.text = value;
        }

        public void SetValueColor(Color color)
        {
            _valueText.color = color;
        }
    }
}