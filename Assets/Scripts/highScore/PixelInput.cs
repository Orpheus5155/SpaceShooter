using TMPro;
using UnityEngine;

public class PixelInput : MonoBehaviour
{
    public TMP_InputField inputField;
    public RectTransform underline;   // Image gạch chân

    void Start()
    {
        // Tự mở keyboard hoặc focus khi cần
        inputField.ActivateInputField();
    }

    void Update()
    {
        // Cho width gạch chân khớp với text (đơn giản)
        var textRect = inputField.textComponent.rectTransform;
        underline.sizeDelta = new Vector2(textRect.rect.width, underline.sizeDelta.y);
    }
}
