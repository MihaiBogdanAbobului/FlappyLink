using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    private float moveSpeed = 5f;
    void Update()
    {
        transform.Translate(Vector3.left * (moveSpeed * Time.deltaTime));
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
