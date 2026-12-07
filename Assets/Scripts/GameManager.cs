using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject pausePanel;

    //Singletom privides one shared gameinstance where others can access to check gamestate
    public static GameManager Instance {
        get;
        private set;
    }

    public bool IsPlaying
    {
        get; private set;
    } = false;

    public bool IsPaused
    {
        get; private set;
    } = false;

    public void StartGame()
    {
        IsPlaying = true;
        startPanel.SetActive(false);
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        pausePanel.SetActive(IsPaused);
        Time.timeScale = IsPaused ? 0f : 1f;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsPlaying && Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }
        if (IsPlaying && Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
}
