using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MiniGame3Mgr : MonoBehaviour
{
    public Image m_WoodStock3;
    public Image m_Key3;

    public GameObject[] m_Clock;

    GameObject[] SpeechBubble;
        
    [Header("--------Transform--------")]
    public RectTransform hourHandTransform;
    public RectTransform minuteHandTransform;

    [Header("-------Button-------")]
    public Button plusHourButton;
    public Button minusHourButton;
    public Button plusMinuteButton;
    public Button minusMinuteButton;

    public Button m_LivingRoom2Btn;

    [Header("-------Image-------")]
    public Image hourHandImage;  // 시침 이미지
    public Image minuteHandImage;  // 분침 이미지

    private const int TargetHour = 2;
    private const int TargetMinute = 6;

    private int currentHour;
    private int currentMinute;
    private bool solved;

    public Button Clock_Hint;
    public Text Clock_txt;
    void Start()
    {
        plusHourButton.onClick.AddListener(IncrementHour);
        minusHourButton.onClick.AddListener(DecrementHour);
        plusMinuteButton.onClick.AddListener(IncrementMinute);
        minusMinuteButton.onClick.AddListener(DecrementMinute);

        if (m_LivingRoom2Btn != null)
            m_LivingRoom2Btn.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("LivingRoomScene");
            });

        if (Clock_Hint != null)
            Clock_Hint.onClick.AddListener(() =>
            {
                Clock_txt.gameObject.SetActive(true);
            });

        for (int ClockImg = 0; ClockImg < GlobalValue.g_clock.Length; ClockImg++)
        {
            if (0 < GlobalValue.g_clock[ClockImg])
            {
                if (ClockImg < m_Clock.Length)
                {
                    m_Clock[ClockImg].SetActive(true);
                }
            }
        }

        // 랜덤한 시작 시간 설정
        SetRandomTime();
    }

    public void CheckHour()
    {
        if (!solved && currentHour == TargetHour && currentMinute == TargetMinute)
        {
            solved = true;
            m_WoodStock3.gameObject.SetActive(true);
            GlobalValue.g_WoodStock[2] = 1;

            m_Key3.gameObject.SetActive(true);
            GlobalValue.g_Key[2] = 1;

            m_Clock[0].SetActive(false);
            GlobalValue.g_clock[0] = 1;
            m_Clock[1].SetActive(false);
            GlobalValue.g_clock[1] = 1;

            // 게임 클리어 시 LivingRoomScene으로 전환
            Debug.Log("MiniGame3 클리어");
            SceneManager.LoadScene("LivingRoomScene");
        }
    }

    public void SetRandomTime()
    {
        const int targetTime = TargetHour * 60 + TargetMinute;
        int startingTime = Random.Range(0, 12 * 60 - 1);
        if (startingTime >= targetTime)
            startingTime++;

        currentHour = startingTime / 60;
        currentMinute = startingTime % 60;
        UpdateClockHands();
    }

    public void IncrementHour() => AdjustTime(1, 0);
    public void DecrementHour() => AdjustTime(-1, 0);
    public void IncrementMinute() => AdjustTime(0, 1);
    public void DecrementMinute() => AdjustTime(0, -1);

    private void AdjustTime(int hours, int minutes)
    {
        if (solved)
            return;

        currentHour = (currentHour + hours + 12) % 12;
        currentMinute = (currentMinute + minutes + 60) % 60;
        UpdateClockHands();
        CheckHour();
    }

    public void UpdateClockHands()
    {
        hourHandTransform.rotation = Quaternion.Euler(0f, 0f, -currentHour * 30f);
        minuteHandTransform.rotation = Quaternion.Euler(0f, 0f, -currentMinute * 6f);
    }
}
