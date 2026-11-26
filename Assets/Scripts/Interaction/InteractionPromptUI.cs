using UnityEngine;
using UnityEngine.UI;

public sealed class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private Text promptText;

    private void Awake()
    {
        Hide();
    }

    public void Show(string message)
    {
        if (promptText == null)
        {
            return;
        }

        promptText.text = message;
        promptText.gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }
}
