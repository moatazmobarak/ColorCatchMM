using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Settings")]
    public Color colorType; 
    public GameObject collectEffectPrefab; 
    public AudioClip collectSound;         

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; 
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager gm = FindObjectOfType<GameManager>();
        if (gm == null) return;

        if (collectSound != null)
            audioSource.PlayOneShot(collectSound);

        if (colorType == gm.targetColor)
            gm.AddScore(10);
        else
            gm.AddScore(-5);

        if (collectEffectPrefab != null)
        {
            GameObject fx = Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
            ParticleSystem ps = fx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = colorType;
            }
            Destroy(fx, 2f);
        }

        Destroy(gameObject, 0.15f);
    }
}
