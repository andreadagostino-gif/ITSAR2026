using UnityEngine;

/// <summary>
/// Arma a canne mozze: spara un ventaglio di proiettili verso il bersaglio corrente
/// di AutoTargeter, ruotando ciascun colpo di un angolo casuale tra -25 e +25 gradi
/// attorno all'asse verticale (Vector3.up).
/// </summary>
public class ShotgunWeapon : Weapon
{
    [Header("Shotgun Settings")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField, Min(1)] private int pelletCount = 5;
    [SerializeField, Range(0f, 90f)] private float maxSpreadAngle = 25f;
    [SerializeField] private float projectileSpeed = 20f;

    [Header("Audio")]
    [SerializeField, Tooltip("Se vuoto lo cerca sull'oggetto o sui genitori")] private AudioSource audioSource;
    [SerializeField] private AudioClip fireClip;
    [SerializeField, Range(0f, 1f)] private float volumeScale = 1f;
    [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.08f;

    protected override void Awake()
    {
        base.Awake();
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = GetComponentInParent<AudioSource>();
            }
        }
    }

    protected override void Fire()
    {
        if (projectilePrefab == null || targeter == null || targeter.CurrentTarget == null)
            return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Vector3 baseDirection = targeter.TargetPoint - spawnPos;

        // Mantieni la direzione sul piano orizzontale così lo spread (-25° / +25°) avviene su Vector3.up
        baseDirection.y = 0f;
        if (baseDirection.sqrMagnitude < 0.0001f)
        {
            baseDirection = transform.forward;
            baseDirection.y = 0f;
        }
        baseDirection.Normalize();

        for (int i = 0; i < pelletCount; i++)
        {
            float randomAngle = Random.Range(-maxSpreadAngle, maxSpreadAngle);
            Quaternion spreadRotation = Quaternion.AngleAxis(randomAngle, Vector3.up);
            Vector3 pelletDir = spreadRotation * baseDirection;

            Quaternion spawnRot = Quaternion.LookRotation(pelletDir, Vector3.up);
            Projectile pellet = Instantiate(projectilePrefab, spawnPos, spawnRot);
            pellet.Launch(pelletDir * projectileSpeed, damage);
        }

        PlayFireSound();
    }

    private void PlayFireSound()
    {
        if (audioSource == null || fireClip == null) return;

        float previousPitch = audioSource.pitch;
        if (pitchVariation > 0f)
        {
            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        }

        audioSource.PlayOneShot(fireClip, volumeScale);
        audioSource.pitch = previousPitch;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;
        forward.Normalize();

        float previewLength = targeter != null ? targeter.Range : 6f;
        Vector3 leftDir = Quaternion.AngleAxis(-maxSpreadAngle, Vector3.up) * forward;
        Vector3 rightDir = Quaternion.AngleAxis(maxSpreadAngle, Vector3.up) * forward;

        Gizmos.color = new Color(1f, 0.5f, 0.1f, 0.8f);
        Gizmos.DrawLine(origin, origin + leftDir * previewLength);
        Gizmos.DrawLine(origin, origin + rightDir * previewLength);
    }
#endif
}