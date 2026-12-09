using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameFlow : MonoBehaviour
{
    public FloatVariableSO health;
    public GameEventSO onHealthChanged;
    public GameObject panel;
    public Text label;

    bool ended;

    void OnEnable()  => onHealthChanged.RegisterListener(CheckHealth);
    void OnDisable() => onHealthChanged.UnregisterListener(CheckHealth);

    void Awake() { Time.timeScale = 1f; panel.SetActive(false); }

    void CheckHealth() { if (health.value <= 0f) End("YOU DIED"); }

    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) End("YOU WIN"); }

    void End(string message)
    {
        if (ended) return;
        ended = true;
        label.text = message + "\nPress R to restart";
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (ended && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}