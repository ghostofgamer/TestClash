using UI.Screens;
using UnityEngine;

namespace UI.Buttons
{
    public class StartButton : AbstractButton
    {
        [SerializeField] private Army[] _army;
        [SerializeField]private AbstractScreen _screen;

        public override void OnClick()
        {
            foreach (var army in _army)
                army.EnableCombat();
            
            _screen.Close();
        }
    }
}