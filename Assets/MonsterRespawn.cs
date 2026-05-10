using UnityEngine;
using System.Collections;

public class MonsterRespawn : MonoBehaviour
{
    public GameObject monsterPrefab;
    public Transform spawnPoint;
    public float respawnTime = 5f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip respawnClip;

    public void RespawnMonster()
    {
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        // Spawn monster
        Instantiate(monsterPrefab, spawnPoint.position, Quaternion.identity);

        // Play sound
        PlayRespawnSound();
    }

    void PlayRespawnSound()
    {
        if (audioSource != null && respawnClip != null)
        {
            audioSource.PlayOneShot(respawnClip);
        }
        else
        {
            Debug.LogWarning("Respawn sound not assigned!");
        }
    }
}