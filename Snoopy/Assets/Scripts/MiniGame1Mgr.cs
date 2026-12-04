using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiniGame1Mgr : MonoBehaviour
{
    public GameObject[] m_Gita;
    public Button m_MusicRoomBtn = null;
    public Button m_5_line_Btn = null;

    void Start()
    {
        if (m_MusicRoomBtn != null)
            m_MusicRoomBtn.onClick.AddListener(() => SceneManager.LoadScene("MusicRoomScene"));

        if (GlobalValue.g_Gita[1] > 0)
            ShowCompletion();
        else if (m_5_line_Btn != null)
            m_5_line_Btn.onClick.AddListener(CompletePuzzle);
    }

    private void CompletePuzzle()
    {
        if (GlobalValue.g_Gita[1] > 0)
            return;

        GlobalValue.g_Gita[1] = 1;
        GlobalValue.g_WoodStock[1] = 1;
        GlobalValue.g_Key[1] = 1;
        ShowCompletion();
    }

    private void ShowCompletion()
    {
        m_Gita[0].SetActive(false);
        m_Gita[1].SetActive(true);
        m_5_line_Btn.gameObject.SetActive(false);

        Canvas canvas = m_MusicRoomBtn.GetComponentInParent<Canvas>();
        GameObject banner = new GameObject("Guitar Reward Banner", typeof(RectTransform), typeof(Image));
        RectTransform bannerRect = banner.GetComponent<RectTransform>();
        bannerRect.SetParent(canvas.transform, false);
        bannerRect.anchorMin = new Vector2(0.5f, 1f);
        bannerRect.anchorMax = bannerRect.anchorMin;
        bannerRect.pivot = new Vector2(0.5f, 1f);
        bannerRect.anchoredPosition = new Vector2(0f, -20f);
        bannerRect.sizeDelta = new Vector2(420f, 56f);

        Image background = banner.GetComponent<Image>();
        background.color = new Color32(41, 35, 31, 245);
        background.raycastTarget = false;

        GameObject label = new GameObject("Reward Text", typeof(RectTransform), typeof(Text));
        Text rewardText = label.GetComponent<Text>();
        RectTransform labelRect = rewardText.rectTransform;
        labelRect.SetParent(bannerRect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        rewardText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        rewardText.fontSize = 24;
        rewardText.alignment = TextAnchor.MiddleCenter;
        rewardText.color = new Color32(255, 248, 225, 255);
        rewardText.raycastTarget = false;
        rewardText.text = "두 번째 열쇠와 우드스톡을 찾았어요!";
    }
}
