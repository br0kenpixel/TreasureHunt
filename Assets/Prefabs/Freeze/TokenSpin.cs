using UnityEngine;

public class TokenSpin : MonoBehaviour
{
    public float degreesPerSecond = 90f;
    public float bobHeight = 0.05f;
    public float bobFrequency = 1f;
    private Vector3 origin;
    // Awake, not OnEnable: re-enabling mid-bob would otherwise make the bobbed position the new origin.
    void Awake() { origin = transform.localPosition; }
    void Update()
    {
        transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.Self);
        transform.localPosition = origin + Vector3.up * (Mathf.Sin(Time.time * bobFrequency * 2f * Mathf.PI) * bobHeight);
    }
}
