using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Player;

    public Rigidbody2D RB;
    public float Speed = 5;
    public ProjectileController BulletPrefab;
    public int Health = 5;

    private UpgradeManager upgradeFunc;

    public int Damage = 1;

    // Level Variables
    public int Experience = 0;
    public int Level = 0;
    public float ExperienceRequirement = 5;

    // Variable for pausing
    public static bool isPaused = false;

    // TMP_Text works for BOTH Canvas text and regular 3D TMP text
    public TMP_Text HealthText;

    private void Awake()
    {
        Player = this;
    }

    private void Start()
    {
        // Set the initial health text when the game starts
        UpdateHealth(0);
    }

    void Update()
    {
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.dKey.isPressed)
            vel.x = Speed;
        else if (Keyboard.current.aKey.isPressed)
            vel.x = -Speed;
        if (Keyboard.current.wKey.isPressed)
            vel.y = Speed;
        else if (Keyboard.current.sKey.isPressed)
            vel.y = -Speed;
        RB.linearVelocity = vel;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            float angle = Mathf.Atan2(pos.y - transform.position.y, pos.x - transform.position.x) * Mathf.Rad2Deg;
            Instantiate(BulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        }

        if (Experience >= ExperienceRequirement)
        {
            GameObject upgrade = GameObject.FindWithTag("UpgradeManager");

            if (upgrade != null)
            {
                upgradeFunc = upgrade.GetComponent<UpgradeManager>();
            }

            Level++;
            upgradeFunc.ShowUpgradeScreen();
            Experience = 0;
            ExperienceRequirement = (float)(ExperienceRequirement * 2);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Exit"))
        {
            SceneManager.LoadScene("You Win");
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            // Subtract 1 health and update the UI text
            UpdateHealth(-1);

            if (Health <= 0)
            {
                SceneManager.LoadScene("You Lose");
            }
        }
    }

    public void UpdateHealth(int deltaHealth)
    {
        Health += deltaHealth;

        if (HealthText != null)
        {
            HealthText.text = "Health: " + Health;
        }
    }
}