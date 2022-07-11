using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreenSwitch : MonoBehaviour
{
    [SerializeField] int TitleSceneIndex;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartCoroutine(SwitchScene(TitleSceneIndex));
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public IEnumerator SwitchScene(int SceneToLoad)
    {
        yield return SceneManager.LoadSceneAsync(SceneToLoad);
    }
}
