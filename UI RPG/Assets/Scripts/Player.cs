using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Character
{
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private int healAmount = 15;

    public int HealAmount
    {
        get { return healAmount; }
    }

    public override int Attack()
    {
        return baseDamage;
    }
}