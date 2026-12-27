using UnityEngine;
using UnityEngine.UI;

public class SpeedSlider : MonoBehaviour
{
    public Slider slider;   // 0 = paused, 1 = normal, 3 = fast

    // connected to the slider's On Value Changed event
    public void ChangeSpeed()
    {
        Time.timeScale = slider.value;
    }
}
