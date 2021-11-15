using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{

    Slider _slider;

    void Awake() {
        _slider = GetComponent<Slider>();
    }
<<<<<<< HEAD

=======
    
>>>>>>> new
    public void SetMaxHealth(int health) {
        _slider.maxValue = health;
        _slider.value = health;
    }

    public void SetHealth(int health) {
        _slider.value = health;
    }
}
