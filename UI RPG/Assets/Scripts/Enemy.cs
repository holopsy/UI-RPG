using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Character
{
    [SerializeField] protected int enemyDamage = 7;
    [SerializeField] private string enemyType = "Normal";

    public string EnemyType
    {
        get { return enemyType; }
    }

    public override int Attack()
    {
        return enemyDamage;
    }
    
    public void SetEnemyStats(string newName, int newMaxHealth, int newDamage, string newType)
    {
        SetStats(newName, newMaxHealth);
        enemyDamage = newDamage;
        enemyType = newType;
    }
}