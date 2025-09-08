using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private CountDown countdownScript;
    [SerializeField] private Anchor anchorScript;
    [SerializeField] private StaticAnchor staticAnchorScript;
    [SerializeField] private MasterTeleportation masterTeleportationScript;

    public Flame[] Flames;
    public GameObject[] FireExtinguishers;
    public GameObject Alarm;
    public bool allFlamesExtinguished = false;
    public int totalFireCount;

    // Start is called before the first frame update
    void Start()
    {
        ResetGame();
        CheckFireStatus();
    }

    // Update is called once per frame
    void Update()
    {
        if (masterTeleportationScript.tutorialMode)
        {
            anchorScript.resetPosition();
            staticAnchorScript.resetPosition();
        }

        if (totalFireCount > 0)
        {
            CheckFireStatus();
        }
        else
        {
            allFlamesExtinguished = true;
        }
    }

    [ContextMenu("Start Game")]
    public void StartGame()
    {
        CheckFireStatus();
        staticAnchorScript.teleportToGamePoint();
        flamesReset(1.0f);
        startAlarm();
        gameStatusStart();
    }

    [ContextMenu("Reset Game")]
    public void ResetGame()
    {
        gameStatusReset();
        playerReset();
        extinguishersReset();
        flamesReset(0.01f);
        stopAlarm();

    }

    public void CheckFireStatus()
    {
        var fireCount = 0;
        foreach (Flame flame in Flames)
        {
            if (flame.flameEmissionRate > 0)
            {
                fireCount++;
            }
        }
        totalFireCount = fireCount;
    }

    [ContextMenu("Reset Fire Extinguishers")]
    public void extinguishersReset()
    {
        foreach (GameObject fireExtinguisher in FireExtinguishers)
        {
            var script = fireExtinguisher.GetComponent<LocationReset>();
            script.ResetPosition();
        }
    }
    public void playerReset()
    {
        staticAnchorScript.resetPosition();
    }

    public void flamesReset(float emissionRate)
    {
        var count = 0;
        foreach (Flame flame in Flames)
        {
            if (count == 1)
            {
                flame.flameEmissionRate = 1.0f;
            }
            else
            {
                flame.flameEmissionRate = emissionRate;
            }
            if (emissionRate > 0.9f)
            {
                flame.playSound();
            }
            else
            {
                flame.stopSound();
            }
        }
    }

    public void startAlarm()
    {
        var bell = Alarm.transform.GetChild(0);
        var light = Alarm.transform.GetChild(1);

        bell.GetComponent<AudioSource>().Play();
        light.GetComponent<Light>().enabled = true;
    }

    public void stopAlarm()
    {
        var bell = Alarm.transform.GetChild(0);
        var light = Alarm.transform.GetChild(1);

        bell.GetComponent<AudioSource>().Stop();
        light.GetComponent<Light>().enabled = false;
    }

    public void gameStatusReset()
    {
        allFlamesExtinguished = false;
        countdownScript.startCountdown = false;
        countdownScript.alreadyReset = true;
        countdownScript.resetTimer();

    }

    public void gameStatusStart()
    {
        allFlamesExtinguished = false;
        countdownScript.startCountdown = true;
        countdownScript.alreadyReset = false;
    }

}
