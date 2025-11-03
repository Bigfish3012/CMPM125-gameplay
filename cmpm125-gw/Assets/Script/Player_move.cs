using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
// source from:
// https://www.youtube.com/watch?v=hiXYyn9NkOo
// https://www.youtube.com/watch?v=_E6Bn6_O9Qw
// https://www.youtube.com/watch?v=YLE3v8bBnck
public class Player_move : MonoBehaviour
{
    private CharacterController player_controller;
    public float speed = 5.0f;
    public float rotation_speed = 20f;
    public bool autoFaceEnemy = true;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.25f;
    private float fireCooldown = 0f;

    public int MaxHealth = 10;
    public int CurrentHealth;
    public HealthBar healthBar;
    public float hitCooldown = 0.5f;
    private float hitTimer = 0f;

    void Start()
    {
        player_controller = GetComponent<CharacterController>();
        CurrentHealth = MaxHealth;
        healthBar.SetMaxHealth(MaxHealth);
    }

    void Update()
    {
        if (hitTimer > 0f)
        {
            hitTimer -= Time.deltaTime;
        }
        player_Move();
        if (autoFaceEnemy)
        {
            FaceClosestEnemy();
        }
        fireCooldown -= Time.deltaTime;
        if (Input.GetMouseButton(0) && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = fireRate;
        }
    }

    void player_Move()
    {
        Vector3 move_direction = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        player_controller.Move(move_direction * speed * Time.deltaTime);

    }

    void FaceClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) return;
        GameObject closest = null;
        float closest_sqr = Mathf.Infinity;
        Vector3 curr_pos = transform.position;

        foreach (var e in enemies)
        {
            float sqr_dist = (e.transform.position - curr_pos).sqrMagnitude;
            if (sqr_dist < closest_sqr)
            {
                closest_sqr = sqr_dist;
                closest = e;
            }
        }

        if (closest == null) return;

        Vector3 to_enemy = closest.transform.position - transform.position;
        to_enemy.y = 0f;
        if (to_enemy == Vector3.zero) return;

        Quaternion look_rot = Quaternion.LookRotation(to_enemy);
        transform.rotation = Quaternion.Slerp(transform.rotation, look_rot, Time.deltaTime * rotation_speed);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Enemy") && hitTimer <= 0f)
        {
            TakeDamage(1);
            hitTimer = hitCooldown;
        }
    }
    
    void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
        healthBar.SetHealth(CurrentHealth);
        if (CurrentHealth <= 0)
        {
            Debug.Log("Player is dead! Game Over!");
            SceneManager.LoadScene(2);
        }
    }
}
