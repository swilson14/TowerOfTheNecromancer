using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using DG.Tweening;



public class PrologueScreen : MonoBehaviour
{
    [SerializeField] TMP_Text PrologueLine1;
    [SerializeField] TMP_Text PrologueLine2;
    [SerializeField] TMP_Text PrologueLine3;
    [SerializeField] int OverworldSceneIndex;
    int lettersPerSecond = 15;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(transitionPrologueText());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartCoroutine(SwitchScene(OverworldSceneIndex));
        }
    }

    IEnumerator transitionPrologueText()
    {
        yield return TypeDialog("One day while visiting a book store you find an old decrepit book", PrologueLine1);
        PrologueLine1.DOFade(0, 2f);
        yield return TypeDialog("You can only make out part of the title Necro_ Book of_", PrologueLine2);
        PrologueLine2.DOFade(0, 2f);
        yield return TypeDialog("The sound of chilling laughter rings in your ears and suddenly everything goes black", PrologueLine3);
        PrologueLine3.DOFade(0, 2f);
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(SwitchScene(OverworldSceneIndex));

    }

    public IEnumerator SwitchScene(int SceneToLoad)
    {
        yield return SceneManager.LoadSceneAsync(SceneToLoad);
    }
    public IEnumerator TypeDialog(string dialog, TMP_Text text)
    {
        text.text = "";
        foreach (char letter in dialog.ToCharArray())
        {
            text.text += letter;
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
    }

}
