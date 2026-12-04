using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum Shape_order
{
    Circle = 1,
    Heart = 2,
    Square = 3,
    Triangle = 4
}

public class MiniGame2Mgr : MonoBehaviour
{
    public GameObject[] m_Tv;

    public Button m_Triangle = null;
    public Button m_Square = null;
    public Button m_Circle = null;
    public Button m_Heart = null;

    public Button Remocon_Hint;
    public Text Remocon_txt;

    private Text inputStatus;
    private Outline activePressOutline;
    private Coroutine pressFeedback;
    private int inputCount;
    private Shape_order[] enteredShapes;
    private bool solved;
    private Shape_order[] required_shape_order = new Shape_order[4]
    {
        Shape_order.Square,
        Shape_order.Circle,
        Shape_order.Heart,
        Shape_order.Triangle
    };

    public Button m_LivingRoom1Btn = null;

    void Start()
    {
        enteredShapes = new Shape_order[required_shape_order.Length];
        CreateInputStatus();
        ShowInputStatus();

        if (m_LivingRoom1Btn != null)
            m_LivingRoom1Btn.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("LivingRoomScene");
            });
        BindShapeButton(m_Square, Shape_order.Square);
        BindShapeButton(m_Circle, Shape_order.Circle);
        BindShapeButton(m_Heart, Shape_order.Heart);
        BindShapeButton(m_Triangle, Shape_order.Triangle);

        for (int clear_Tv = 0; clear_Tv < GlobalValue.g_Tv.Length; clear_Tv++)
        {
            if (0 < GlobalValue.g_Tv[clear_Tv])
            {
                if (clear_Tv < m_Tv.Length)
                {
                    m_Tv[clear_Tv].SetActive(true);
                }
            }
        }

        if(Remocon_Hint != null)
            Remocon_Hint.onClick.AddListener(() =>
            {
                Remocon_txt.gameObject.SetActive(true);
            });

    }

    private void CreateInputStatus()
    {
        Canvas canvas = Remocon_txt.GetComponentInParent<Canvas>(true);
        GameObject panel = new GameObject("Remote Input Status", typeof(RectTransform), typeof(Image));
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.SetParent(canvas.transform, false);
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = panelRect.anchorMin;
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -20f);
        panelRect.sizeDelta = new Vector2(224f, 52f);

        Image background = panel.GetComponent<Image>();
        background.color = new Color32(41, 35, 31, 245);
        background.raycastTarget = false;

        GameObject label = new GameObject("Input Progress", typeof(RectTransform), typeof(Text));
        inputStatus = label.GetComponent<Text>();
        RectTransform labelRect = inputStatus.rectTransform;
        labelRect.SetParent(panelRect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        inputStatus.font = Remocon_txt.font;
        inputStatus.fontSize = 24;
        inputStatus.alignment = TextAnchor.MiddleCenter;
        inputStatus.raycastTarget = false;
    }

    private void ShowInputStatus(bool retry = false)
    {
        string label = retry ? "\uB2E4\uC2DC \uC785\uB825" : "\uC785\uB825";
        inputStatus.color = retry
            ? new Color32(255, 191, 173, 255)
            : new Color32(255, 248, 225, 255);
        inputStatus.text = $"{label}  {inputCount} / {required_shape_order.Length}";
    }

    private void BindShapeButton(Button button, Shape_order shape)
    {
        if (button == null)
            return;

        Outline outline = button.targetGraphic.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color32(255, 234, 161, 255);
        outline.effectDistance = new Vector2(3f, 3f);
        outline.enabled = false;
        button.onClick.AddListener(() => ButtonClicked(shape, outline));
    }

    private IEnumerator ShowButtonPress(Outline outline)
    {
        activePressOutline = outline;
        outline.enabled = true;
        yield return new WaitForSecondsRealtime(0.22f);
        outline.enabled = false;
        activePressOutline = null;
        pressFeedback = null;

        if (solved)
            SceneManager.LoadScene("LivingRoomScene", LoadSceneMode.Single);
    }

    private void ButtonClicked(Shape_order shape_order, Outline outline)
    {
        if (solved)
            return;

        if (pressFeedback != null)
        {
            StopCoroutine(pressFeedback);
            activePressOutline.enabled = false;
        }

        pressFeedback = StartCoroutine(ShowButtonPress(outline));
        enteredShapes[inputCount] = shape_order;
        inputCount++;

        if (inputCount < required_shape_order.Length)
        {
            ShowInputStatus();
            return;
        }

        if (!enteredShapes.SequenceEqual(required_shape_order))
        {
            inputCount = 0;
            ShowInputStatus(retry: true);
            return;
        }

        solved = true;

        m_Tv[0].SetActive(false);
        GlobalValue.g_Tv[0] = 1;
        m_Tv[1].SetActive(true);
        GlobalValue.g_Tv[1] = 1;

        PlayerPrefs.SetInt("MiniGame2ClearStatus", 1);
        PlayerPrefs.Save();
    }
}
