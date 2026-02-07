using UnityEngine;

public class AniviaWall : MonoBehaviour
{
    public GameObject Wall;
    public float offsetY = 0.1f;


    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Vector3 spawnPos = hit.point;
                spawnPos.y -= offsetY;

                Instantiate(Wall, spawnPos, Quaternion.identity);
            }
        }
    }
}