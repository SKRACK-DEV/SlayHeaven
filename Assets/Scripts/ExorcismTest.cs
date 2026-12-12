using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExorcismQuick : MonoBehaviour
{
    [SerializeField] private RectTransform area;
    [SerializeField] private Button target;
    [SerializeField] private TMP_Text statusText;

    [SerializeField] private int targetsToHit = 8;    // ile trafień daje wygraną
    [SerializeField] private float startTime = 1.5f;  // ile sekund widać pierwszy cel
    [SerializeField] private float minTime = 0.7f;    // najkrótszy czas widoczności
    [SerializeField] private float timeStep = 0.1f;   // o ile skraca się czas po każdym trafieniu

    private int hits;
    private bool clicked;
    private Coroutine routine;

    private void Start()
    {
        target.onClick.AddListener(() => clicked = true);
        Restart();
    }

    // podepnij pod RestartButton (On Click)
    public void Restart()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        hits = 0;
        float time = startTime;

        target.gameObject.SetActive(false);
        statusText.text = "Get ready...";
        yield return new WaitForSeconds(1f);

        while (hits < targetsToHit)
        {
            MoveTarget();
            clicked = false;
            target.gameObject.SetActive(true);
            statusText.text = "Hits: " + hits + " / " + targetsToHit;

            
            float t = 0f;
            while (t < time && !clicked)
            {
                t += Time.deltaTime;
                yield return null;
            }

            target.gameObject.SetActive(false);

            if (!clicked)
            {
                statusText.text = "Evil consumed you...";
                yield break;
            }

            hits++;
            time = Mathf.Max(minTime, time - timeStep);
            yield return new WaitForSeconds(0.2f);
        }

        statusText.text = "Love won!";
    }

    private void MoveTarget()
    {
        RectTransform rt = (RectTransform)target.transform;
        Vector2 half = (area.rect.size - rt.rect.size) / 2f;
        rt.anchoredPosition = new Vector2(
            Random.Range(-half.x, half.x),
            Random.Range(-half.y, half.y));
    }
}
