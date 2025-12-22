using UnityEngine;

public class OneHitEnemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private Vector2 moveDirection = Vector2.left; // bay ngang
    [SerializeField] private float lifeTime = 5f; // tự hủy sau khi qua màn

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += (Vector3)(moveDirection.normalized * moveSpeed * Time.deltaTime);
    }
}
