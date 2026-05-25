using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Characters")]
    public Player player;
    public Enemy slime;
    public Goblin goblin;

    [Header("Weapons")]
    public Weapon sword;
    public Weapon bow;
    public Weapon fireStaff;

    [Header("Player UI")]
    public TMP_Text playerNameText;
    public TMP_Text playerHealthText;
    public TMP_Text playerWeaponText;

    [Header("Enemy UI")]
    public TMP_Text enemyNameText;
    public TMP_Text enemyHealthText;
    public TMP_Text enemyTypeText;

    [Header("Other UI")]
    public TMP_Text battleLogText;
    public GameObject gameOverText;
    public GameObject restartButton;
    
    [Header("Images")]
    public GameObject slimeImage;
    public GameObject goblinImage;

    private Enemy currentEnemy;
    private Weapon currentWeapon;
    private bool gameOver = false;

    void Start()
    {
        currentWeapon = sword;
        currentEnemy = slime;

        slime.gameObject.SetActive(true);
        goblin.gameObject.SetActive(false);
        
        slimeImage.SetActive(true);
        goblinImage.SetActive(false);

        UpdateUI();
        battleLogText.text = "Battle started.";
    }

    public void PlayerAttack()
    {
        if (gameOver == true)
        {
            return;
        }

        currentEnemy.GetHit(currentWeapon);

        int damage = currentWeapon.Attack() + currentWeapon.ApplyEffect();

        battleLogText.text = player.CharacterName + " attacked " + currentEnemy.CharacterName +
                             " with " + currentWeapon.WeaponName + " for " + damage + " damage.";

        if (currentEnemy.IsDead())
        {
            battleLogText.text += "\n" + currentEnemy.CharacterName + " was defeated.";
            SpawnNewEnemy();
            UpdateUI();
            return;
        }

        EnemyTurn();
        UpdateUI();
    }

    public void PlayerHeal()
    {
        if (gameOver == true)
        {
            return;
        }

        player.Heal(player.HealAmount);

        battleLogText.text = player.CharacterName + " healed for " + player.HealAmount + " HP.";

        EnemyTurn();
        UpdateUI();
    }

    public void ChooseSword()
    {
        currentWeapon = sword;
        battleLogText.text = "Weapon changed to Sword.";
        UpdateUI();
    }

    public void ChooseBow()
    {
        currentWeapon = bow;
        battleLogText.text = "Weapon changed to Bow.";
        UpdateUI();
    }

    public void ChooseFireStaff()
    {
        currentWeapon = fireStaff;
        battleLogText.text = "Weapon changed to Fire Staff.";
        UpdateUI();
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void EnemyTurn()
    {
        int damage = currentEnemy.Attack();
        player.GetHit(damage);

        battleLogText.text += "\n" + currentEnemy.CharacterName + " attacked " +
                              player.CharacterName + " for " + damage + " damage.";

        if (player.IsDead())
        {
            battleLogText.text += "\n" + player.CharacterName + " died. Game over.";
            gameOver = true;

            gameOverText.SetActive(true);
            restartButton.SetActive(true);
        }
    }

    private void SpawnNewEnemy()
    {
        int randomEnemy = Random.Range(0, 2);

        if (randomEnemy == 0)
        {
            currentEnemy = slime;
            slime.SetEnemyStats("Slime", 50, 7, "Normal");

            slime.gameObject.SetActive(true);
            goblin.gameObject.SetActive(false);
            
            slimeImage.SetActive(true);
            goblinImage.SetActive(false);

            battleLogText.text += "\nA new Slime appeared.";
        }
        else
        {
            currentEnemy = goblin;
            goblin.SetEnemyStats("Goblin", 70, 8, "Aggressive");

            goblin.gameObject.SetActive(true);
            slime.gameObject.SetActive(false);
            
            goblinImage.SetActive(true);
            slimeImage.SetActive(false);

            battleLogText.text += "\nA new Goblin appeared.";
        }
    }

    private void UpdateUI()
    {
        playerNameText.text = "Name: " + player.CharacterName;
        playerHealthText.text = "HP: " + player.CurrentHealth + " / " + player.MaxHealth;
        playerWeaponText.text = "Weapon: " + currentWeapon.WeaponName;

        enemyNameText.text = "Name: " + currentEnemy.CharacterName;
        enemyHealthText.text = "HP: " + currentEnemy.CurrentHealth + " / " + currentEnemy.MaxHealth;
        enemyTypeText.text = "Type: " + currentEnemy.EnemyType;
    }
}