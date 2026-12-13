using System.Collections;
using UnityEngine;

// Va en el arma, que es hija de RightControllerAnchor (o LeftControllerAnchor).
// Disparo = mantener el grip (HandTrigger) + pulsar el gatillo (IndexTrigger).
public class ShootBullet : MonoBehaviour
{
    [Header("Bala")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform shootPoint;      // Empty en la boca del cañón, eje Z (azul) hacia delante
    [SerializeField] private float bulletSpeed = 30f;
    [SerializeField] private float fireRate = 0.25f;    // Segundos entre disparos

    [Header("Controles")]
    [SerializeField] private OVRInput.Controller controller = OVRInput.Controller.RTouch;
    [SerializeField] private bool requireGrip = true;   // Combinación grip + gatillo

    [Header("Efectos")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private ParticleSystem muzzleFlash; // Opcional
    [SerializeField] private float hapticDuration = 0.1f;

    private float _nextShot;

    void Update()
    {
        // Con un controller concreto, "Primary" se refiere a los botones de ESE mando
        bool gripHeld = OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, controller);
        bool triggerDown = OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, controller);

        if ((!requireGrip || gripHeld) && triggerDown && Time.time >= _nextShot)
        {
            Shoot();
            _nextShot = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        if (bullet.TryGetComponent(out Rigidbody rb))
            rb.AddForce(shootPoint.forward * bulletSpeed, ForceMode.VelocityChange);

        if (audioSource != null && shootClip != null)
            audioSource.PlayOneShot(shootClip);

        if (muzzleFlash != null)
            muzzleFlash.Play();

        StartCoroutine(Vibrate());
    }

    IEnumerator Vibrate()
    {
        OVRInput.SetControllerVibration(1f, 0.6f, controller);
        yield return new WaitForSeconds(hapticDuration);
        OVRInput.SetControllerVibration(0f, 0f, controller);
    }
}
