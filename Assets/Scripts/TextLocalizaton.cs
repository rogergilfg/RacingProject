using TMPro;
using UnityEngine;

public class TextLocalizaton : MonoBehaviour
{
    private TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = LocalizationManager.instance.GetTextValue(text.text);
    }

    void Update()
    {
        
    }
}
