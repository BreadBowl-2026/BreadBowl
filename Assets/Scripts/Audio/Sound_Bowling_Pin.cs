using UnityEngine;

public class Sound_Bowling_Pin : MonoBehaviour
{
    [Header("Sound clips")]
    [SerializeField] private AudioClip smallCollisionSound;
    [SerializeField] private AudioClip bigCollisionSound;

    [Header("Impact Velocity ranges")]
    [SerializeField] private Vector2 smallImpactVelocityRange = new Vector2(1f, 8f);
    [SerializeField] private float smallImpactVolumeNerfRatio = 1f;
    [SerializeField] private Vector2 bigImpactVelocityRange = new Vector2(8f, 16f);
    [SerializeField] private float bigImpactVolumeNerfRatio = 0.5f;
    private float impactVelocity;
    private float impactVolume;

    [Header("Pitch")]
    [SerializeField] private Vector2 pitchRange = new Vector2(0.1f, 1f);
    private float pitch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        pitch = Random.Range(pitchRange.x, pitchRange.y);

        impactVelocity = collision.relativeVelocity.magnitude;
        // too small impact, don't play any sound
        if (impactVelocity < smallImpactVelocityRange.x)
        {
            return;
        }

        // small impact, play small collision sound
        if (impactVelocity < bigImpactVelocityRange.x)
        {
            impactVolume = Mathf.InverseLerp(smallImpactVelocityRange.x, smallImpactVelocityRange.y, impactVelocity);
            impactVelocity *= smallImpactVolumeNerfRatio; // nerf the volume bc too loud
            AudioManager.Instance.PlaySFXPitchVolume(smallCollisionSound, pitch, impactVolume);
            return;
        }

        // big impact, play big collision sound
        impactVolume = Mathf.InverseLerp(bigImpactVelocityRange.x, bigImpactVelocityRange.y, impactVelocity);
        impactVolume *= bigImpactVolumeNerfRatio; // nerf the volume bc too loud
        AudioManager.Instance.PlaySFXPitchVolume(bigCollisionSound, pitch, impactVolume);
    }
}
