#region

using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayScreenView : MonoBehaviour, IView
    {
        [field: SerializeField] public IconTextView WavesCountView { get; private set; }
        [field: SerializeField] public IconTextView GoldCountView { get; private set; }
    }
}