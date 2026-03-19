using UnityEngine;

public class EnemyAgent : MonoBehaviour
{
    public float speed = 2f;
    public float amplitude = 0.5f;

    private Vector3 _startPos;

    private void Start()
    {
        _startPos = transform.position;
    }

    private void Update()
    {
        transform.position = _startPos + new Vector3(Mathf.Sin(Time.time * speed) * amplitude, 0f, 0f);
    }
}
