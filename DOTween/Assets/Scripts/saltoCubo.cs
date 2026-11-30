using UnityEngine;
using DG.Tweening;

public class saltoCubo : MonoBehaviour
{
    public Transform objetivo;
    public float potencia = 2f;
    public float duracion = 1f;

    Vector3 posInicial;
    Tween salto;

    void Awake()
    {
        posInicial = transform.position;  
    }

    void Start()
    {
        Preparar();
    }

    void Preparar()
    {
        salto = transform.DOJump(objetivo.position, potencia, 1, duracion).Pause();
    }

    public void Play()
    {
        salto.Play();
    }

    public void Reiniciar()
    {
        salto.Kill();                       // destruye el tween actual
        transform.position = posInicial;    // vuelve al inicio
        Preparar();                         // crea uno nuevo, en pausa
    }
}