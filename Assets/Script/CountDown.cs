using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CountDown : MonoBehaviour
{
    private float lengthOfTime = 300f;
    private float timer;
    private float minutes;
    private float seconds;
    [SerializeField] private TextMeshProUGUI timerText;
    public bool startCountdown = false;
    public GameManager gameManagerScript;
    public GameObject countDownToReset;
    public StaticAnchor staticAnchorScript;
    // public GameObject Alarm;
    public bool alreadyReset = false;
    // Start is called before the first frame update
    void Start()
    {
        countDownToReset.SetActive(false);
        timerText.color = Color.red;
        timer = lengthOfTime;
        minutes = Mathf.FloorToInt(timer / 60);
        seconds = Mathf.FloorToInt(timer % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Timer:" + timer);
        Debug.Log("Startcountdown:" + startCountdown);

        if (!startCountdown) return;
        if (timer <= 0 && !gameManagerScript.allFlamesExtinguished)
        {
            timerText.color = Color.red;
            timerText.text = "Failed";
            StartCoroutine(coolDownTime());

        }
        //Debug.Log(timerText.text
        else if (timer > 0 && gameManagerScript.allFlamesExtinguished)
        {
            timerText.color = Color.green;
            timerText.text = "Success";
            StartCoroutine(coolDownTime());
        }
        else
        {
            timer -= Time.deltaTime;
            minutes = Mathf.FloorToInt(timer / 60);
            seconds = Mathf.FloorToInt(timer % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    IEnumerator PrintAfterDelay()
    {
        yield return new WaitForSeconds(1.5f); // wait 1.5 second

    }
    IEnumerator waitsecond()
    {
        yield return new WaitForSeconds(1f); // wait 1 second

    }
    [ContextMenu("Reset Game Play")]
    IEnumerator coolDownTime()
    {
        float timeLeft = 6f;
        TextMeshProUGUI textMeshPro = countDownToReset.GetComponent<TextMeshProUGUI>();

        countDownToReset.SetActive(true);

        while (Mathf.Floor(timeLeft) > 0)
        {
            // if (timeLeft < 1)
            // {
            //     StartCoroutine(waitsecond());
            //     timeLeft = 0;
            // }
            Debug.Log("Left time:" + timeLeft);
            timeLeft -= Time.deltaTime;
            textMeshPro.color = Color.green;
            textMeshPro.text = Mathf.Floor(timeLeft).ToString();
            yield return null;  // wait 1 second

        }

        countDownToReset.SetActive(false);
        gameManagerScript.ResetGame();

    }


    public void resetTimer()
    {
        startCountdown = false;

        timer = lengthOfTime;
        minutes = Mathf.FloorToInt(timer / 60);
        seconds = Mathf.FloorToInt(timer % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        timerText.color = Color.red;
    }


}