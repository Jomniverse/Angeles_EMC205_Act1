using UnityEngine;

public class Patrol : MonoBehaviour
{
    public Transform[] patrolPoints;
    public int targetPoint = 0;
    public float speed;

    private void Update()
    {
        if((Vector3.Distance(transform.position, patrolPoints[targetPoint].position) < 0.1f))
        {
            increaseTargetInt();
        }

        transform.position = Vector3.MoveTowards(
            transform.position, 
            patrolPoints[targetPoint].position, 
            speed * Time.deltaTime
            );
    }

    void increaseTargetInt()
    {
        targetPoint++;
        if(targetPoint >= patrolPoints.Length)
        {
            targetPoint = 0;
        }
    }
}
