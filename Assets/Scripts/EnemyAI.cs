using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Transform player;

    [Header("Gameplay")]
    public float chaseRange = 1000f;
    public float catchDistance = 2f;       
    public int penaltyScore = -10;
    public float penaltyTime = 5f;         
    public float updateInterval = 0.3f;    
    public float penaltyCooldown = 3f;     

    [Header("Audio & Effects")]
    public AudioClip catchSound;           
    private AudioSource audioSource;       

    private float nextUpdate;
    private float nextPenaltyTime;
    private GameManager gm;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        gm = FindObjectOfType<GameManager>();

        agent.autoBraking = false;
        agent.updateRotation = true;     
        agent.speed = 300f;                
        agent.acceleration = 25f;
        agent.angularSpeed = 720f;
        agent.stoppingDistance = 0.2f;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; 
    }

    void Update()
    {
        if (player == null || gm == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= chaseRange)
        {
            if (Time.time >= nextUpdate)
            {
                agent.SetDestination(player.position);
                nextUpdate = Time.time + updateInterval;
            }
        }
        else
        {
            agent.ResetPath();
        }

        if (dist <= catchDistance && Time.time >= nextPenaltyTime)
        {
            ApplyPenalty();
            nextPenaltyTime = Time.time + penaltyCooldown;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && Time.time >= nextPenaltyTime)
        {
            ApplyPenalty();
            nextPenaltyTime = Time.time + penaltyCooldown;
        }
    }

    void ApplyPenalty()
    {
        gm.AddScore(penaltyScore);
        gm.timeLeft -= penaltyTime;

        Debug.Log("⚠️ Player caught! Score and time penalty applied.");

        if (catchSound != null && audioSource != null)
            audioSource.PlayOneShot(catchSound);

        StartCoroutine(FlashEnemy());
    }

    IEnumerator FlashEnemy()
    {
        Renderer r = GetComponent<Renderer>();
        if (r == null) yield break;

        Color original = r.material.color;
        r.material.color = Color.red;
        yield return new WaitForSeconds(0.25f);
        r.material.color = original;
    }
}
