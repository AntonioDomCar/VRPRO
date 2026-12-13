using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Lleva la puntuación. Ponlo en un GameObject vacío de la escena ("GameController").
public class GameController : MonoBehaviour
{
    // Singleton: las balas se instancian en tiempo de ejecución y un prefab
    // no puede tener referencias a objetos de la escena, así que acceden por aquí.
    public static GameController Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int pointsPerTarget = 10;
    [SerializeField] private float destroyDelay = 5f;

    private readonly List<GameObject> _cans = new List<GameObject>();
    private int _score;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        _cans.AddRange(GameObject.FindGameObjectsWithTag("Cans"));
        UpdateScoreText();
    }

    public void TargetHit(GameObject go)
    {
        // Remove devuelve false si no era una lata o ya se había contado
        if (!_cans.Remove(go)) return;

        _score += pointsPerTarget;
        UpdateScoreText();
        Destroy(go, destroyDelay);

        if (_cans.Count == 0)
            Debug.Log("¡Todas las latas derribadas!");
    }

    void UpdateScoreText()
    {
        if (scoreText != null) scoreText.text = "Score: " + _score;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
