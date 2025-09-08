//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;
//public class SceneManagerMent : MonoBehaviour
//{
//    public Button continueButton;
//    public Button newGameButton;

//    public void Start()
//    {
//        if (PlayerPrefs.HasKey("CurrentLevel"))
//        {
//            continueButton.interactable = true; // Cho phép nút "Tiếp tục"
//            if (Player.instance != null)
//            {
//                Player.instance.LoadGame();
//            }
//            else
//            {
//                Debug.LogError("Player instance is null!");
//            }
//        }
//        else
//        {
//            continueButton.interactable = false; // Vô hiệu hóa nút "Tiếp tục"
//        }

//        // Gán các hàm vào nút
//        continueButton.onClick.AddListener(ContinueGame);
//        newGameButton.onClick.AddListener(StartNewGame);
//        Time.timeScale = 1.0f;
//    }
//    public void ContinueGame()
//    {

//            Player.instance.LoadGame(); // Tải tiến độ đã lưu

//        Time.timeScale = 1f;

//    }

//    public void StartNewGame()
//    {
//        Player player = FindAnyObjectByType<Player>();// Nhanh hơn nếu không quan trọng thứ tự tìm kiếm

//        if (player != null)
//        {
//            player.NewGame(); // Bắt đầu trò chơi mới
//        }
//        else
//        {
//            Debug.LogError("Player not found in scene!");
//        }
//        Time.timeScale = 1.0f;
//    }
//    public void Play()
//    {

//        ResumeGame();
//    }
//    public void Exit()
//    {
//        Player.instance.SaveGame();
//        Application.Quit();
//    }
//    public void Menu()
//    {

//        SceneManager.LoadScene(0);
//    }

//    public void NextLv()
//    {
//        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
//        FindAnyObjectByType<Player>().SavePlayerData(); // Lưu dữ liệu trước khi chuyển màn

//    }

//    public GameObject pausePanel;
//    private bool isPaused = false;

//    void Update()
//    {
//        if (Input.GetKeyDown(KeyCode.Escape))
//        {
//            if (isPaused)
//                ResumeGame();
//            else
//                PauseGame();
//        }
//    }

//    public void PauseGame()
//    {
//        Player.instance.SaveGame();
//        pausePanel.SetActive(true); // Hiện Panel
//        Time.timeScale = 0f; // Dừng game
//        isPaused = true;
//    }

//    public void ResumeGame()
//    {
//        pausePanel.SetActive(false); // Ẩn Panel
//        Time.timeScale = 1f; // Tiếp tục game
//        isPaused = false;
//    }

//    public void QuitGame()
//    {
//        //Player.instance.SaveGame();
//        Application.Quit(); // Thoát game
//    }

//}
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneManagerMent : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject CanvasPanel;

    private bool isPaused = false;

    private void Start()
    {
        // Kiểm tra và gán button
        if (continueButton == null || newGameButton == null)
        {
            Debug.LogError("Button references are not assigned in Inspector!");
            return;
        }

        // Thiết lập nút Continue
        continueButton.interactable = PlayerPrefs.HasKey("CurrentLevel");

        // Gán sự kiện
        continueButton.onClick.AddListener(ContinueGame);
        newGameButton.onClick.AddListener(StartNewGame);

        Time.timeScale = 1.0f;
    }

    public void ContinueGame()
    {
        Player player = GetPlayer();
        if (player != null)
        {
            player.LoadGame();
        }
        Time.timeScale = 1f;
    }

    public void Menu()
    {
        CanvasPanel.SetActive(false);
        SceneManager.LoadScene(0);
        
    }
    public void StartNewGame()
    {
        Player player = GetPlayer();
        if (player != null)
        {
            player.NewGame();
        }
        Time.timeScale = 1.0f;
        CanvasPanel.SetActive(true);
    }

    public void Exit()
    {
        Player player = GetPlayer();
        if (player != null)
        {
            player.SaveGame();
        }
        Application.Quit();
    }


    public void QuitGame()
    {
        
        Application.Quit(); 
    }
    public void NextLv()
    {
        Player player = GetPlayer();
        if (player != null)
        {
            player.SavePlayerData();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        Player player = GetPlayer();
        if (player != null)
        {
            player.SaveGame();
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Helper method để lấy Player an toàn
    private Player GetPlayer()
    {
        Player player = Player.instance ?? FindAnyObjectByType<Player>();
        if (player == null)
        {
            Debug.LogError("Player not found in scene!");
        }
        return player;
    }
}