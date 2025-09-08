using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flame : MonoBehaviour
{
    public float flameHealth = 3f;
    public float emberHealth = 100f;
    public float smokeHealth = 3f;
    [Range(0, 1f)] public float flameEmissionRate;
    // public float percentage = 1.0f;
    public ParticleSystem flamePS;
    public ParticleSystem emberPS;
    [SerializeField] private ParticleSystem smokePS;
    private AudioSource fireSound;

    // Start is called before the first frame update
    void Start()
    {
        fireSound = GetComponent<AudioSource>();
        fireSound.Stop();
        flameHealth = flamePS.emission.rateOverTime.constant;
        emberHealth = emberPS.emission.rateOverTime.constant;
        smokeHealth = smokePS.emission.rateOverTime.constant;
    }

    // Update is called once per frame
    void Update()
    {   
        var flameEmission = flamePS.emission;
        var smokeEmission = smokePS.emission;
        var emberEmission = emberPS.emission;

        flameEmission.rateOverTime = flameHealth * flameEmissionRate;
        smokeEmission.rateOverTime = smokeHealth * flameEmissionRate;
        emberEmission.rateOverTime = emberHealth * flameEmissionRate;
    }

    public void extinguish(float newPercentage)
    {
        flameEmissionRate -= newPercentage;

        var flameEmission = flamePS.emission;
        var smokeEmission = smokePS.emission;
        var emberEmission = emberPS.emission;

        flameEmission.rateOverTime = flameHealth * flameEmissionRate;
        smokeEmission.rateOverTime = smokeHealth * flameEmissionRate;
        emberEmission.rateOverTime = emberHealth * flameEmissionRate;

    }

    public void playSound()
    {
        fireSound.Play();
    }
    public void stopSound()
    {
        fireSound.Stop();
    }
}
