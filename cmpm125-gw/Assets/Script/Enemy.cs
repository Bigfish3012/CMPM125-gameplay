using UnityEngine;
// source from: https://www.youtube.com/watch?v=pQajI2xHe5U
public class Enemy : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float stopDistance = 1.5f;
    public int MaxHealth = 10;
    public int CurrentHealth;
    public HealthBar healthBar;

    private Transform target;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            target = playerObj.transform;
        }
        CurrentHealth = MaxHealth;
        healthBar.SetMaxHealth(MaxHealth);
    }

    void Update()
    {
        if (target == null) return;

        Vector3 toPlayer = target.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude <= stopDistance)
        {
            return;
        }

        if (toPlayer != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(toPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 10f);
        }

        Vector3 move = toPlayer.normalized * moveSpeed * Time.deltaTime;
        transform.position += move;
    }
    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        healthBar.SetHealth(CurrentHealth);
        if (CurrentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
