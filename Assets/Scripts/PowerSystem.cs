using UnityEngine;
using UnityEngine.UI;

public class PowerSystem : MonoBehaviour
{
    public float maxPower = 100f;
    public float currentPower;
    public float drainPerSecond = 0.5f;
    public float cameraSwitchCost = 2f;
    public Slider powerSlider;

    void Start()
    {
        currentPower = maxPower;
        if (powerSlider) { powerSlider.maxValue = maxPower; powerSlider.value = currentPower; }
    }

    void Update()
    {
        if (currentPower <= 0f) return;
        currentPower -= drainPerSecond * Time.deltaTime;
        if (powerSlider) powerSlider.value = currentPower;
    }

    public void ConsumeForCameraSwitch()
    {
        currentPower -= cameraSwitchCost;
        if (powerSlider) powerSlider.value = currentPower;
        currentPower = Mathf.Max(currentPower, 0f);
    }
}
