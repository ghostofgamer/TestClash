using UnityEngine.SceneManagement;

namespace UI.Buttons
{
    public class RestartButton : AbstractButton
    {
        public override void OnClick() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}