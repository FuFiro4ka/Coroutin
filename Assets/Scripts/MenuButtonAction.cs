using UnityEngine;
using UnityEngine.UI;

public class MenuButtonAction : MonoBehaviour
{
    public SceneTransition transition;
    public bool returnToMenu;

    private void Start()
    {
        Button button = GetComponent<Button>();
        if (button == null || transition == null) return;

        if (returnToMenu)
            button.onClick.AddListener(transition.OpenMenu);
        else
            button.onClick.AddListener(transition.OpenGame);
    }
}
