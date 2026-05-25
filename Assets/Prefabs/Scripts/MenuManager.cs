using System.Collections;
using UnityEngine.Rendering;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MenuManager : MonoBehaviour
{
    [SerializeField] private Spawner spawnerScript;
    [SerializeField] private Movement movementScript;
    [SerializeField] private GameObject Buttons;
    [SerializeField] private GameObject Circle;
    [SerializeField] private Volume Volume;
    [SerializeField] private VolumeProfile baseVolume;
    [SerializeField] private GameObject videoPlayer;
    [SerializeField] private TextMeshProUGUI passText;
    [SerializeField] private Button passButton;
    [SerializeField] private GameObject SkipButton;
    [SerializeField] private Image Background;
    [SerializeField] private Color[] colors;
    [SerializeField] private float lerpTime;
    [SerializeField] private TextMeshProUGUI FpsText;
    private int index;
    private float changer;
    private void Start()
    {
        spawnerScript.enabled = false;
        movementScript.enabled = false;
        Application.targetFrameRate = 1000;
        Cursor.lockState = CursorLockMode.None;
    }
    private void Update()
    {
        FpsText.text = "Fps:" +( 1 / Time.deltaTime).ToString("F0");
    }
    public void PlayButton()
    {
        Buttons.SetActive(false);
        Circle.SetActive(true);
        spawnerScript.enabled = true;
        movementScript.enabled = true;
        Volume.profile = baseVolume;
    }
    public void CreditButton()
    {
        videoPlayer.SetActive(true);
        Buttons.SetActive(false);
        StartCoroutine(PassButton());
        StartCoroutine(ButtonColor());
    }
    private IEnumerator ButtonColor()
    {
        while(SkipButton.activeSelf)
        {
            Background.color = Color.Lerp(Background.color, colors[index], lerpTime * Time.deltaTime);
            changer = Mathf.Lerp(changer, 1f, lerpTime * Time.deltaTime);
            if (changer >= 0.9f)
            {
                changer = 0f;
                index++;
                if (index >= colors.Length)
                {
                    index = 0;
                }
            }
            yield return null;
        }
    }
    private IEnumerator PassButton()
    {
        passText.text = "5";
        yield return new WaitForSeconds(1);
        passText.text = "4";
        yield return new WaitForSeconds(1);
        passText.text = "3";
        yield return new WaitForSeconds(1);
        passText.text = "2";
        yield return new WaitForSeconds(1);
        passText.text = "1";
        yield return new WaitForSeconds(1);
        passText.text = "0";
        yield return new WaitForSeconds(0.2f);
        passText.text = "Skip Ad";
    }
    public void PassAdButton()
    {
        if(passText.text == "Skip Ad")
        {
            videoPlayer.SetActive(false);
            Buttons.SetActive(true);
            passText.text = "0";
        }
    }
}