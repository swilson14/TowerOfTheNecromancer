using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;



public class Prologue : MonoBehaviour
{
    TMP_Text PrologueLine1;
    TMP_Text PrologueLine2;
    TMP_Text PrologueLine3;
    [SerializeField] int OverworldSceneIndex;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartCoroutine(SwitchScene(OverworldSceneIndex));
        }
    }

    void transitionPrologueText()
    {
        
    }

    public IEnumerator SwitchScene(int SceneToLoad)
    {
        yield return SceneManager.LoadSceneAsync(SceneToLoad);
    }


}
