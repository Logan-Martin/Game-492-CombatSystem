using UnityEngine;

public class SetTimescaleHelper : MonoBehaviour
{
    public void SetTimescale(float targetTimeScale)
    {
        Time.timeScale = targetTimeScale;
        Time.fixedDeltaTime = 0.02F * Time.timeScale;
    }
}
