using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{

    [SerializeField] private Lenguages spanish;

    private Dictionary<string, string> spanishDictionary;
    private Dictionary<string, string> englishDictionary;

    public static LocalizationManager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        spanishDictionary = new Dictionary<string, string>();
        englishDictionary = new Dictionary<string, string>();
        //spanishDictionary.Add("Start", "Empezar juego");
        englishDictionary.Add("Start", "Start game");

        for(int i = 0; i < spanish.keys.Count; i++)
        {
            spanishDictionary.Add(spanish.keys[i], spanish.values[i]);
        }
    }

    void Start()
    {
        
    }

    public string GetTextValue(string _key)
    {
        string dictionaryValue = "";
        if(Application.systemLanguage == SystemLanguage.Spanish)
        {
            spanishDictionary.TryGetValue(_key, out dictionaryValue);
        }

        else if (Application.systemLanguage == SystemLanguage.English)
        {
            englishDictionary.TryGetValue(_key, out dictionaryValue);
        }

        return dictionaryValue;
    }
}
