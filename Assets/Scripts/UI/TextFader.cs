using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TextFFader : MonoBehaviour
{
    private TMP_Text textComp;

    [SerializeField] private float speed = 2f;

    private void Awake()
    {
        textComp = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        float alpha01 = t;

        Color c = textComp.color;
        c.a = alpha01;
        textComp.color = c;
    }
}
