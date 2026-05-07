using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private TextMeshProUGUI text;

    [Header("Settings")]
    [SerializeField]
    private int maxTimer = 80;

    private float timer;

    private bool gameOver = false;
    private void Start()
    {
        timer = maxTimer;
        text.text = timer.ToString("0");
    }

    private void OnEnable()
    {
        MainGameSceneController.AdditionalTimePickedUp?.AddListener(OnTimePickUp);    
    }
    private void OnDisable()
    {
        MainGameSceneController.AdditionalTimePickedUp?.RemoveListener(OnTimePickUp);
    }

    private void Update()
    {
        if (!gameOver){
            timer -= Time.deltaTime;
            text.text = timer.ToString("0");
        }
        if (timer <= 0)
        {
            gameOver = true;
            MainGameSceneController.TimerOver?.Invoke();
        }
    }

    private void OnTimePickUp(float addtionalTime)
    {
        timer += addtionalTime;
    }
}
