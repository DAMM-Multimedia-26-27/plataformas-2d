using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManagerSingleton : MonoBehaviour
{

    private static GameManagerSingleton instance;
    public static GameManagerSingleton Instance
    {
        get
        {
            if (instance == null)
            {
                SetupInstance();
            }
            return instance;
        }
    }

    private static void SetupInstance()
    {
        instance = FindObjectOfType<GameManagerSingleton>();

        if (instance == null)
        {
            GameObject gameobj = new GameObject();
            gameobj.name = "Game Manager Singleton";
            instance = gameobj.AddComponent<GameManagerSingleton>();
            DontDestroyOnLoad(gameobj);
        }
    }

    public GameObject spawn;
    public GameObject finish;
    [HideInInspector]
    public UnityEvent finalizarNivel, levelUp;
    
    private int nivelPersonaje;
    private int enemigosEliminados;

    void Awake()
    {
        // if (instance == null)
        // {
        //     instance = this;
        //     DontDestroyOnLoad(gameObject);
        // } 
        // else
        // {
        //     Destroy(gameObject);
        // }
        nivelPersonaje = 1;
        if (finalizarNivel == null) finalizarNivel = new UnityEvent();
        if (levelUp == null) levelUp = new UnityEvent();
        Debug.Log("Howdy");
        NewScene();
    }

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Howdy");
        NewScene();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void NewScene()
    {
        spawn = GameObject.FindWithTag("Respawn");
        finish = GameObject.FindWithTag("Finish");
    }

    public void FinishLevel(string escena)
    {
        Debug.Log("Level Finished");
        SceneManager.LoadScene(escena);
        NewScene();
        finalizarNivel.Invoke();
    }

    public void InitPlayer(GameObject player)
    {
        player.GetComponent<MovimientoJugador>().vidaMax = nivelPersonaje * 5;
    }

    public void EnemigoEliminado(int exp)
    {
        enemigosEliminados += exp;
        if (enemigosEliminados >= 5)
        {
            enemigosEliminados = 0;
            nivelPersonaje++;
            levelUp.Invoke();
        }
    }
}
