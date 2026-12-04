using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CfgMgr : MonoBehaviour
{
    public Button m_LobbyBtn;
    public Renderer Renderer;
    public Button m_GoBackBtn;

    private static string previousSceneName;

    void Start()
    {
        if (m_LobbyBtn != null) m_LobbyBtn.onClick.AddListener(() 
            => SceneManager.LoadScene("LobbyScene"));
    }

    public static void OpenFrom(string sceneName)
    {
        previousSceneName = sceneName;
        SceneManager.LoadScene("CfgScene");
    }

    public void GoBack()
    {
        string destination = previousSceneName ?? "LobbyScene";
        previousSceneName = null;
        SceneManager.LoadScene(destination);
    }
}
