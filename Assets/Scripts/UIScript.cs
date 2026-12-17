using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIScript : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    // Start is called before the first frame update
    void Start()
    {
        GameObject.FindWithTag("Player").GetComponent<MovimientoJugador>()
            .isHit.AddListener(CambiarVida);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CambiarVida(int vida)
    {
        textoVida.text = "Vida: " + vida;
    }
}
