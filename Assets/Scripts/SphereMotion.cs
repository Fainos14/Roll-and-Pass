using UnityEngine;

using UnityEngine.SceneManagement;


public class SphereMotion : MonoBehaviour
{
    [SerializeField] private float _forwardSpeed = 5f;
    [SerializeField] private float _sideSpeed = 7f;
    
    private Vector3 startPosition;
    private Rigidbody _rb;
    private float _xInput;
    
    public GameObject VictoryPanel;

    private void Start()
    {
        // Спрацьовує ОДИН раз при запуску Unity: назавжди запам'ятовуємо справжню точку старту кулі
        startPosition = transform.position; 
        _rb = GetComponent<Rigidbody>();
    }

    // Додаємо цю нову функцію! Вона автоматично спрацьовує КОЖЕН раз, 
    // коли контейнер рівня вмикається кнопкою з меню.
    private void OnEnable()
    {
        // 1. Якщо гра щойно запустилася, rb може бути ще не записаний, тому перевіряємо:
        if (_rb == null) _rb = GetComponent<Rigidbody>();

        // 2. Якщо гравець уже грав і startPosition записана — телепортуємо кулю на старт
        if (startPosition != Vector3.zero)
        {
            transform.position = startPosition;
        }

        // 3. Ховаємо панель перемоги, якщо вона залишилася увімкненою
        if (VictoryPanel != null)
        {
            VictoryPanel.SetActive(false);
        }

        // 4. Повністю зупиняємо рух кулі, щоб вона не летіла за інерцією з минулого разу
        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;  // Для Unity 6 використовуємо саме linearVelocity
            _rb.angularVelocity = Vector3.zero; // Зупиняємо крутіння кулі
        }
    }

    private void Update()
    {
        _xInput = Input.GetAxis("Horizontal");
        
        if (_xInput != 0)
        {
            Debug.Log($"Input: {_xInput}");
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector3(_xInput * _sideSpeed, _rb.linearVelocity.y, _forwardSpeed);
    }
    
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            RestartGame();
        }
        
        if (collision.gameObject.CompareTag("Finish"))
        {
            Time.timeScale = 0f;          // Зупиняємо гру
            VictoryPanel.SetActive(true); // Показуємо екран перемоги з написом
        }
    }

    private void RestartGame()
    {
        // 1. Повертаємо кулю на початкову позицію
        transform.position = startPosition;

        // 2. Зупиняємо рух кулі, щоб вона не летіла далі за інерцією
        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;  // Для Unity 6 використовуємо саме linearVelocity
            _rb.angularVelocity = Vector3.zero; // Зупиняємо крутіння кулі
        }
    }
}