using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScriptUI : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.vidaCambio.AddListener(OnVidaChange);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnVidaChange(int vida)
    {
        textoVida.text = "Vida: " + vida;
    }
}
