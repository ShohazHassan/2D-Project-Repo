using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public Image fill;

    public List<Color> colors = new List<Color> { Color.green, Color.yellow, Color.red };

    public float colorShiftDuration = 15f;

    private void Start()
    {
        colors = new List<Color> { Color.green, Color.yellow, Color.red };
        fill.color = colors[0];
    }

    public void SetMaxHealth(float health)
    {
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetHealth(float health)
    {
        slider.value = health;

        if (health < slider.maxValue * 0.25f)
        {
            fill.color = Color.Lerp(fill.color, colors[2], colorShiftDuration * Time.deltaTime);
        }
        else if (health < slider.maxValue * 0.5f)
        {
            fill.color = Color.Lerp(fill.color, colors[1], colorShiftDuration * Time.deltaTime);
        }
        else
        {
            fill.color = Color.Lerp(fill.color, colors[0], colorShiftDuration * Time.deltaTime);
        }
    }
}
