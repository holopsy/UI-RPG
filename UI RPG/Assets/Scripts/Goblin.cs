using UnityEngine;

public class Goblin : Enemy
{
    [SerializeField] private int bonusDamage = 3;

    public override int Attack()
    {
        return base.Attack() + bonusDamage;
    }
}