using UnityEngine;

namespace UI.Screens
{
    public class EndGameScreen : AbstractScreen
    {
        [SerializeField] private BattleManager _battleManager;
        [SerializeField] private CanvasGroup _canvasGroup;

        private void OnEnable()
        {
            _battleManager.BattleEnded += Open;
        }

        private void OnDisable()
        {
            _battleManager.BattleEnded -= Open;
        }

        public override void Open()
        {
            _canvasGroup.alpha = 1;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }
    }
}