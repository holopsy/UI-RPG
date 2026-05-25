using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] private string weaponName;
    [SerializeField] private int damage = 10;

    public string WeaponName
    {
        get { return weaponName; }
    }

    public int Damage
    {
        get { return damage; }
    }

    public int Attack()
    {
        return damage;
    }

    public abstract int ApplyEffect();
}