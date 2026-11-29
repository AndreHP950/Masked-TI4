using UnityEngine;

public class PlataformaMovel : MonoBehaviour
{

    public float pontoAlto = 3f;
    public float pontoBaixo = -3f;
    public float velocidade = 2f;
    private Vector3 posicaoPadrao;
    private bool subindo = true;

    void Start()
    {
        posicaoPadrao = transform.position;
    }

    void Update()
    {
        Mover();
    }

    public void Mover()
    {
        float alvoY = posicaoPadrao.y + (subindo ? pontoAlto : pontoBaixo);
        Vector3 alvo = new Vector3(transform.position.x, alvoY, transform.position.z);

        transform.position = Vector3.MoveTowards(transform.position, alvo, velocidade * Time.deltaTime);

        if (Mathf.Approximately(transform.position.y, alvoY))
        {
            subindo = !subindo;
        }
    }

    public void VoltarParaPosicaoPadrao()
    {
        transform.position = posicaoPadrao;
        subindo = true;
    }

}