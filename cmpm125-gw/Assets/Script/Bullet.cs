using UnityEngine;
// source from: https://www.youtube.com/watch?v=wZ2UUOC17AY
// source from: https://www.youtube.com/watch?v=omdUlw7af1Q
public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 5f;
    public float reward_Time = 0.3f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
				int currentScore = ScoreManager.Instance != null ? ScoreManager.Instance.GetCurrentScore() : 0;
				int damage = 2 + (currentScore / 10);
				Debug.Log($"[Bullet] Applying damage {damage} (score {currentScore})");
				enemy.TakeDamage(damage);
                if (enemy.CurrentHealth <= 0)
                {
                    ScoreManager.Instance.AddScore(1);
                    var timer = Object.FindFirstObjectByType<CountdownTimer>();
                    if (timer != null)
                    {
                        timer.AddTime(reward_Time);
                        Debug.Log("Added " + reward_Time + " seconds: Killing enemy");
                    }
                    Destroy(other.gameObject);
                }
            }
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
