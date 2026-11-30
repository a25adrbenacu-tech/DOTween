using UnityEngine;
using DG.Tweening;

public class dash : MonoBehaviour
{
    public Transform cuboA;
    public Transform cuboB;

    Vector3 inicioA, escalaA, escalaB;
    Material matA, matB;
    Color colorA, colorB;
    Sequence seq;



    void Start()
    {
        inicioA = cuboA.position;
        escalaA = cuboA.localScale;
        escalaB = cuboB.localScale;
        matA = cuboA.GetComponent<Renderer>().material;
        matB = cuboB.GetComponent<Renderer>().material;
        colorA = matA.color;
        colorB = matB.color;
        Construir();
    }

    void Construir()
    {
        float separacion = escalaA.x / 2f + escalaB.x / 2f;
        Vector3 puntoChoque = cuboB.position + Vector3.left * separacion;

        seq = DOTween.Sequence().Pause();

        // Prepara para el golpe
        seq.Append(cuboA.DOShakePosition(0.5f, new Vector3(0.1f, 0f, 0.1f), 20));
        seq.Join(matA.DOColor(Color.yellow, 0.125f).SetLoops(4, LoopType.Yoyo));

        // Retrocede y se apltast
        seq.Append(cuboA.DOMove(inicioA + Vector3.left * 0.5f, 0.3f).SetEase(Ease.OutQuad));
        seq.Join(cuboA.DOScale(new Vector3(escalaA.x * 0.7f, escalaA.y * 1.2f, escalaA.z * 1.2f), 0.3f));

        // Va al cubo grande y estira
        seq.Append(cuboA.DOMove(puntoChoque, 0.3f).SetEase(Ease.InQuad));
        seq.Join(cuboA.DOScale(new Vector3(escalaA.x * 1.4f, escalaA.y * 0.8f, escalaA.z * 0.8f), 0.3f));

        // Impacto
        seq.Append(matB.DOColor(Color.red, 0.1f));
        seq.Join(cuboB.DOScale(escalaB * 0.8f, 0.1f));
        seq.Join(cuboA.DOScale(escalaA, 0.2f));

        // Se recupera B
        seq.Append(cuboB.DOScale(escalaB, 0.3f).SetEase(Ease.OutBack));
        seq.Join(matB.DOColor(colorB, 0.4f));

        // Volver a inicio
        seq.Append(cuboA.DOJump(inicioA, 1f, 1, 0.6f));
    }

    public void Play()
    {
        seq.Play();
    }

    public void Reiniciar()
    {
        seq.Kill();

        cuboA.position = inicioA;
        cuboA.localScale = escalaA;
        cuboB.localScale = escalaB;
        matA.color = colorA;
        matB.color = colorB;

        Construir();
    }
}