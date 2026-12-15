#region

using System;
using System.Collections.Generic;
using DG.Tweening;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.UI.Gameplay.ResultPopups
{
    public class WinPopupView : PopupViewBase
    {
        public event Action ContinueClicked;

        [SerializeField] private TextMeshProUGUI _title;
        [field: SerializeField] public IconTextListView GainedCurrencyList;

        public void SetTitle(string title)
        {
            _title.text = title;
        }

        public void OnContinueClicked()
        {
            ContinueClicked?.Invoke();
        }

        protected override void ModifyShowAnimation(Sequence sequence)
        {
            base.ModifyShowAnimation(sequence);

            const float slideOffset = 100f;

            if (GainedCurrencyList.Elements.Count <= 0)
                return;

            RectTransform container = (RectTransform)GainedCurrencyList.Elements[0].transform.parent;
            LayoutRebuilder.ForceRebuildLayoutImmediate(container);

            Dictionary<IconTextView, Vector3> targets = new();

            foreach (IconTextView element in GainedCurrencyList.Elements)
            {
                targets[element] = element.transform.localPosition;
            }

            LayoutGroup layoutGroup = container.GetComponent<LayoutGroup>();
            layoutGroup.enabled = false;

            foreach (IconTextView element in GainedCurrencyList.Elements)
            {
                CanvasGroup group = GetOrAddCanvasGroup(element);
                group.alpha = 0f;
                element.transform.localPosition = targets[element] + Vector3.down * slideOffset;
            }

            foreach (IconTextView element in GainedCurrencyList.Elements)
            {
                CanvasGroup group = GetOrAddCanvasGroup(element);

                sequence.Append(
                    element.transform.DOLocalMove(targets[element], .5f)
                        .SetEase(Ease.OutBounce));

                sequence.Join(group.DOFade(1f, .2f));
                sequence.AppendInterval(.1f);
            }

            sequence.OnComplete(() => layoutGroup.enabled = true);
        }

        private CanvasGroup GetOrAddCanvasGroup(IconTextView element)
        {
            CanvasGroup group = element.GetComponent<CanvasGroup>();

            return group != null ? group : element.gameObject.AddComponent<CanvasGroup>();
        }
    }
}