using Fusion;
using TMPro;
using UnityEngine;
using static Unity.Collections.Unicode;

public class PuntajeUI : MonoBehaviour
{
    [Header("Puntajes")]
    public TextMeshProUGUI hostScoreText;
    public TextMeshProUGUI clientScoreText;
    public TextMeshProUGUI hostScoreTextFinal;
    public TextMeshProUGUI clientScoreTextFinal;

    private void OnEnable()
    {
        if (GameManager.instance != null)
            GameManager.instance.OnScoreUpdated += UpdateScoreUI;
    }

    private void OnDisable()
    {
        if (GameManager.instance != null)
            GameManager.instance.OnScoreUpdated -= UpdateScoreUI;
    }

    private void Start()
    {
        hostScoreText.text = "Jugador 1: 0";
        clientScoreText.text = "Jugador 2: 0";
    }

    private void UpdateScoreUI(PlayerRef player, int newScore)
    {
        if (player.PlayerId == -1)
        {
            hostScoreText.text = $"Jugador 1: {newScore}";
            hostScoreTextFinal.text = hostScoreText.text;
        }
        else
        {
            clientScoreText.text = $"Jugador 2: {newScore}";
            clientScoreTextFinal.text = clientScoreText.text;
        }
    }
}
