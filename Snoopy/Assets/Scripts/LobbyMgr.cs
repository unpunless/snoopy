using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyMgr : MonoBehaviour
{
    [Header("Button")]
    public Button m_CfgBtn        = null;     //설정창 이동 버튼
    public Button m_StartBtn      = null;     //게임 시작 버튼

    // Start is called before the first frame update
    void Start()
    {
        GlobalValue.ClearGame();

        if (m_StartBtn != null)
            m_StartBtn.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("HallScene");
            });

    }

    public void GoToCfgScene()
    {
        CfgMgr.OpenFrom(SceneManager.GetActiveScene().name);
    }
}
