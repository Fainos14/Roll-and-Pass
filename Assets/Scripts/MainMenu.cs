using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject levelsPanel;
    public GameObject stopPanel;
    public GameObject menuCamera; // Камера, яка показує фон меню
    public GameObject gameplayContainer;      // Рівень 1
    public GameObject gameplayContainer2; // Рівень 2
    

    // Функція для запуску ПЕРШОГО рівня
    public void PlayLevelOne()
    {
        levelsPanel.SetActive(false);
        menuCamera.SetActive(false);
    
        gameplayContainer2.SetActive(false); // Примусово ВИМИКАЄМО 2-й рівень, щоб не накладався
        gameplayContainer.SetActive(true);        // Вмикаємо 1-й рівень
    
        Time.timeScale = 1f;                      // Обов'язково запускаємо час!
    }

// Функція для запуску ДРУГОГО рівня
    public void PlayLevelTwo()
    {
        levelsPanel.SetActive(false);
        menuCamera.SetActive(false);
    
        gameplayContainer.SetActive(false);       // Примусово ВИМИКАЄМО 1-й рівень, щоб не накладався
        gameplayContainer2.SetActive(true);  // Вмикаємо 2-й рівень
    
        Time.timeScale = 1f;                      // Обов'язково запускаємо час!
    }

    // Функція для повернення з рівнів у головне меню
    public void OpenMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelsPanel.SetActive(false);
        Time.timeScale = 1f; // Обов'язково повертаємо час у норму
    }

    public void OpenLevels()
    {
        mainMenuPanel.SetActive(false); // Ховаємо головне меню (якщо йдемо звідти)
        stopPanel.SetActive(false);     // Ховаємо панель паузи (якщо йдемо з паузи)
        
        levelsPanel.SetActive(true);    // Показуємо меню рівнів
        menuCamera.SetActive(true);     // Увімкнути камеру меню, щоб було видно фон!

        gameplayContainer.SetActive(false);  // Вимикаємо 1 рівень
        gameplayContainer2.SetActive(false); // Вимикаємо 2 рівень
        
        Time.timeScale = 1f;            // Повертаємо час в норму
    }
    
    void Update()
    {
        // Якщо натиснули Esc І увімкнений хоча б один із рівнів
        if (Input.GetKeyDown(KeyCode.Escape) && (gameplayContainer.activeSelf || gameplayContainer2.activeSelf))
        {
            if (Time.timeScale == 0f)
            {
                // Якщо гра вже на паузі — викликаємо твою функцію продовження!
                ContinuePlaying();
            }
            else
            {
                // Якщо гра йшла — ставимо на паузу і вмикаємо СТОП-панель
                Time.timeScale = 0f;
                stopPanel.SetActive(true);
            }
        }
    }
    
    public void ContinuePlaying()
    {
        stopPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    
    public void BackToLevelsFromPause()
    {
        stopPanel.SetActive(false);               // Ховаємо панель паузи
        gameplayContainer.SetActive(false);       // Вимикаємо 1 рівень
        gameplayContainer2.SetActive(false); // Вимикаємо 2 рівень
    
        levelsPanel.SetActive(true);              // Показуємо меню вибору рівнів
        Time.timeScale = 1f;                      // ОБОВ'ЯЗКОВО повертаємо час в 1, щоб меню не зависло!
    }

    public void ExitGame()
    {
        Debug.Log("Гра закрилася!");
        Application.Quit();
    }
}
