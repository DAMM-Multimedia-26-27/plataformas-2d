using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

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
    InputAction accionPausa;
    bool pausado;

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

    void Start()
    {
        accionPausa = InputSystem.actions.FindAction("Pause");
    }

    // Update is called once per frame
    void Update()
    {
        if (accionPausa.WasPressedThisFrame() && !pausado)
        {
            Time.timeScale = 0;
            InputSystem.actions.actionMaps[0].Disable();
            pausado = true;
        }
        else if (accionPausa.WasPressedThisFrame() && pausado)
        {
            Time.timeScale = 1;
            InputSystem.actions.actionMaps[0].Enable();
            pausado = false;
        }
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
