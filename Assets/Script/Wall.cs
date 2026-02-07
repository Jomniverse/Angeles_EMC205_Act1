using UnityEngine;

public class Wall : MonoBehaviour
{
    public float riseHeight = 1.1f;  
    public float riseSpeed = 15;      
    public float duration = 5f;

    public float sinkHeight = 1.1f;
    public float sinkSpeed = 40f;
    public float sinkStart = 4.8f;

    private Vector3 startPos;
    private Vector3 risePos, sinkPos;
    private float timer;

    void Start()
    {
        startPos = transform.position;
        risePos = startPos + Vector3.up * riseHeight;
        sinkPos = risePos + Vector3.down * sinkHeight;

    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            risePos,
            riseSpeed * Time.deltaTime
        );

        timer += Time.deltaTime;

        if (timer >= sinkStart)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                sinkPos,
                sinkSpeed * Time.deltaTime
            );
        }

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}