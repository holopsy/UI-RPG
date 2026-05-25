using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private string characterName;
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public string CharacterName
    {
        get { return characterName; }
    }

    public int CurrentHealth
    {
        get { return currentHealth; }
        set { currentHealth = Mathf.Clamp(value, 0, maxHealth); }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
    }

    public virtual int Attack()
    {
        return 5;
    }

    public void GetHit(int damage)
    {
        CurrentHealth -= damage;
    }
    
    public void GetHit(Weapon weapon)
    {
        int totalDamage = weapon.Attack() + weapon.ApplyEffect();
        CurrentHealth -= totalDamage;
    }

    public bool IsDead()
    {
        return CurrentHealth <= 0;
    }

    public void Heal(int amount)
    {
        CurrentHealth += amount;
    }
    
    public void SetStats(string newName, int newMaxHealth)
    {
        characterName = newName;
        maxHealth = newMaxHealth;
        CurrentHealth = maxHealth;
    }
}