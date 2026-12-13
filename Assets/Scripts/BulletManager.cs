using UnityEngine;

// Va en el PREFAB de la bala (con Rigidbody + Collider).
[RequireComponent(typeof(Rigidbody))]
public class BulletManager : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;

    void Start()
    {
        // Para no acumular balas infinitas en la escena
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision obj)
    {
        if (obj.gameObject.CompareTag("Cans") && GameController.Instance != null)
        {
            Debug.Log("Derribado: " + obj.gameObject.name);
            GameController.Instance.TargetHit(obj.gameObject);
        }
    }
}
