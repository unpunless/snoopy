using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiniGame4Mgr : MonoBehaviour
{
    public GameObject[] m_Key;

    [Header("Key1")]
    public Button Key1Btn = null;
    public Image Key1Img = null;

    [Header("Key2")]
    public Button Key2Btn = null;
    public Image Key2Img = null;

    [Header("Key3")]
    public Button Key3Btn = null;
    public Image Key3Img = null;

    public Button m_LabRoomBtn = null;

    private readonly bool[] placedKeys = new bool[3];

    // Start is called before the first frame update
    void Start()
    {
        // m_LabRoomBtn 대한 클릭 이벤트 핸들러 등록
        if (m_LabRoomBtn != null)
            m_LabRoomBtn.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("LabRoomScene");
            });

        for (int clear_Key = 0; clear_Key < GlobalValue.g_Key.Length; clear_Key++)
        {
            if (0 < GlobalValue.g_Key[clear_Key])
            {
                if (clear_Key < m_Key.Length)
                {
                    m_Key[clear_Key].SetActive(true);
                }
            }
        }

        Key1Btn.onClick.AddListener(() => PlaceKey(0, Key1Btn, Key1Img));
        Key2Btn.onClick.AddListener(() => PlaceKey(1, Key2Btn, Key2Img));
        Key3Btn.onClick.AddListener(() => PlaceKey(2, Key3Btn, Key3Img));
    }

    private void PlaceKey(int index, Button button, Image placedImage)
    {
        if (placedKeys[index] || GlobalValue.g_Key[index] == 0 || GlobalValue.g_Key[3] > 0)
            return;

        placedKeys[index] = true;
        button.interactable = false;
        m_Key[index].SetActive(false);
        placedImage.gameObject.SetActive(true);

        if (placedKeys[0] && placedKeys[1] && placedKeys[2])
        {
            GlobalValue.g_Key[3] = 1;
            m_Key[3].SetActive(true);
        }
    }
}
