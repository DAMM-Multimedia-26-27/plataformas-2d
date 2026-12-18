using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<GameManager>();

                if (instance == null)
                {
                    GameObject gameObject = new GameObject();
                    gameObject.name = "Game Manager";
                    instance = gameObject.AddComponent<GameManager>();
                    DontDestroyOnLoad(gameObject);
                }
            }
            return instance;
        }
    }

    public UnityEvent<int> vidaCambio;

    // Awake is called before the first frame update
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        if (instance.vidaCambio == null) instance.vidaCambio = new UnityEvent<int>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetVida(int vida)
    {
        vidaCambio.Invoke(vida);
    }

    public void Prueba()
    {
        Debug.Log("Hola");
    }
}
