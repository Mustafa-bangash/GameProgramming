using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 3f;
    public LayerMask monsterLayer;
    public int attackDamage = 20;

    // Attack Sound
    public AudioSource attackSound;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Attack();
        }
    }

    void Attack()
    {
        // Play sound
        if (attackSound != null)
        {
            attackSound.Play();
        }

        Collider2D[] hitMonsters = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            monsterLayer
        );

        foreach (Collider2D monster in hitMonsters)
        {
            Debug.Log("Monster Detected");

            monster.GetComponent<MonsterHealth>().TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}