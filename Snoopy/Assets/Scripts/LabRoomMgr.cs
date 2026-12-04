using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LabRoomMgr : MonoBehaviour
{
    public GameObject[] m_Key;
    public GameObject[] m_WoodStock;

    public Button m_Hall3Btn = null;
    public Button m_Table = null;

    // Start is called before the first frame update
    void Start()
    {
        if (m_Hall3Btn != null)
            m_Hall3Btn.onClick.AddListener(() =>
            {
                // 키를 가지고 있을 경우, 저장
                SceneManager.LoadScene("HallScene");
            });

        bool solved = GlobalValue.g_Key[3] > 0;
        m_Table.interactable = !solved;
        if (solved)
            ShowExitHint();
        else
            m_Table.onClick.AddListener(() => SceneManager.LoadScene("MiniGameSc4"));

        for (int clear_Key = 0; clear_Key < GlobalValue.g_Key.Length; clear_Key++)
        {
            if (0 < GlobalValue.g_Key[clear_Key])
            {
                if (clear_Key < m_Key.Length)
                {
                    m_Key[clear_Key].SetActive(true);
                }

                if (GlobalValue.g_Key[3] == 1)
                {
                    for(int Set_key=0; Set_key<3; Set_key++)
                        m_Key[Set_key].SetActive(false);
                }
            }
        }

        for (int set_WoodStock = 0; set_WoodStock < GlobalValue.g_WoodStock.Length; set_WoodStock++)
        {
            if (0 < GlobalValue.g_WoodStock[set_WoodStock])
            {
                if (set_WoodStock < m_WoodStock.Length)
                {
                    m_WoodStock[set_WoodStock].SetActive(true);
                }
            }
        }
    }

    private void ShowExitHint()
    {
        Canvas canvas = m_Table.GetComponentInParent<Canvas>();
        GameObject hint = new GameObject("Lab Exit Hint", typeof(RectTransform), typeof(Text));
        Text text = hint.GetComponent<Text>();
        RectTransform rect = text.rectTransform;
        rect.SetParent(canvas.transform, false);
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -20f);
        rect.sizeDelta = new Vector2(620f, 56f);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 26;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color32(255, 248, 225, 255);
        text.raycastTarget = false;
        text.text = "\uB9C8\uC9C0\uB9C9 \uC5F4\uC1E0 \uD68D\uB4DD! \uBCF5\uB3C4\uC758 \uCD9C\uAD6C\uB85C \uAC00\uC138\uC694.";
        Outline outline = hint.AddComponent<Outline>();
        outline.effectColor = new Color32(32, 27, 23, 255);
        outline.effectDistance = new Vector2(2f, 2f);
    }
}
