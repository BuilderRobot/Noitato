using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; //important for doing stuff with UI

public class HealthBar : MonoBehaviour
{
    public Slider slider;

    public void SetMaxHealth(int maxHealth)
    {
        slider.maxValue = maxHealth;
    }

    public void SetHealth(float health)
    {
        slider.value = health;
    }
}
