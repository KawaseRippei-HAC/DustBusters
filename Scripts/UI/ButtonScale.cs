using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("ボタンサイズ倍率")]
    [SerializeField]
    private float ButtonMagnification = 1.5f;
    private Vector3 defaultScale;
    private Vector3 tergetScale;

    void Start()
    {
        defaultScale = transform.localScale;
        tergetScale = defaultScale * ButtonMagnification;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        SoundManager.PlaySE(SoundManager.SEList.Button);
        transform.localScale = tergetScale;
    }

   
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = defaultScale;
    }

}
