using System;
using UnityEngine;
using TMPro;

public class TypeSound : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip sound;
    [SerializeField] private int everyNChars = 2;

    private int last;

    private void Update()
    {
        int now = text.maxVisibleCharacters;
        if (now < last) last = 0;

        if (now > last && now < text.textInfo.characterCount && now % everyNChars == 0)
        {
            source.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
            source.PlayOneShot(sound);
        }
        last = now;
    }
}
