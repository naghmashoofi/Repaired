using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class PrototypeCompletionUI : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button replayButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Text feedback;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;

    private bool isOpen;
    private bool loading;

    internal bool CanPresent => isActiveAndEnabled && !isOpen && panelRoot != null &&
        replayButton != null && quitButton != null && feedback != null &&
        movement != null && interaction != null;

    private void Awake()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
        if (replayButton != null) replayButton.onClick.AddListener(Replay);
        if (quitButton != null)
        {
            quitButton.gameObject.SetActive(Application.platform == RuntimePlatform.WindowsPlayer);
            quitButton.onClick.AddListener(Quit);
        }
    }

    internal void Present()
    {
        isOpen = true;
        feedback.text = string.Empty;
        movement.SetInputBlocked(this, true);
        interaction.SetInputBlocked(this, true);
        panelRoot.SetActive(true);
    }

    private void Replay()
    {
        if (!isOpen || loading) return;
        loading = true;
        replayButton.interactable = false;
        quitButton.interactable = false;
        feedback.text = string.Empty;

        string scenePath = gameObject.scene.path;
        if (SceneUtility.GetBuildIndexByScenePath(scenePath) >= 0)
        {
            try
            {
                if (SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single) != null) return;
            }
            catch (System.ArgumentException)
            {
                // Unity rejected the scene load synchronously.
            }
        }

        loading = false;
        replayButton.interactable = true;
        quitButton.interactable = true;
        feedback.text = "Replay could not start. Try again.";
    }

    private void Quit()
    {
        if (isOpen && !loading && Application.platform == RuntimePlatform.WindowsPlayer)
            Application.Quit();
    }

    private void OnDisable()
    {
        if (!isOpen) return;
        isOpen = false;
        if (panelRoot != null) panelRoot.SetActive(false);
        if (movement != null) movement.SetInputBlocked(this, false);
        if (interaction != null) interaction.SetInputBlocked(this, false);
    }

    private void OnDestroy()
    {
        if (replayButton != null) replayButton.onClick.RemoveListener(Replay);
        if (quitButton != null) quitButton.onClick.RemoveListener(Quit);
    }
}
