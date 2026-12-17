using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float CantidadParallax;
    private float posicionInicial;
    private Camera camara;
    // Start is called before the first frame update
    void Start()
    {
        posicionInicial = transform.position.x;
        camara = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        float anchoSprite = GetComponent<SpriteRenderer>().bounds.size.x;
        float posCamara = camara.transform.position.x;
        float dist = posCamara * CantidadParallax;

        float ladoDchoCam = posCamara + camara.orthographicSize * (16.0f/9);
        float ladoIzdoCam = posCamara - camara.orthographicSize * (16.0f/9);
        float ladoDchoSpr = posicionInicial + dist + anchoSprite / 2;
        float ladoIzdoSpr = posicionInicial + dist - anchoSprite / 2;
        if (ladoDchoCam > ladoDchoSpr)
        {
            posicionInicial += anchoSprite / 3;
        }
        else if (ladoIzdoCam < ladoIzdoSpr)
        {
            posicionInicial -= anchoSprite / 3;
        }
        Vector3 nuevaPos = new Vector3(posicionInicial + dist, transform.position.y, transform.position.z);
        transform.position = nuevaPos;
    }
}
