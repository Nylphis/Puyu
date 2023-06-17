using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    
    public GameObject loadingScreen;
    public Slider slider;
    private bool isfakeLoadingended = false;

    public void LoadLevel(string sceneName)
    {
        StartCoroutine(LoadAsync(sceneName));        
    }
    
    
    IEnumerator LoadAsync(string sceneName)
    {
        
        
        loadingScreen.SetActive(true);
        
        
        if (!isfakeLoadingended)
        {
            StartCoroutine(FakeLoading());
            yield return new WaitForSeconds(4f);
            AsyncOperation operation =  SceneManager.LoadSceneAsync(sceneName);
        }
       
        yield return null;
        /*yield return new WaitForSeconds(8f);
        
        
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);
            slider.value = progress;
            yield return null;
        }
        */
    }
    
    IEnumerator FakeLoading()
    {
        //make progress bar go up to 100% in 8 seconds
        float time = 0f;
        float fakeProgress = 0f;
        while (time < 4f)
        {
            time += Time.deltaTime;
            fakeProgress = time / 4f;
            slider.value = fakeProgress;
            yield return null;
        }
        isfakeLoadingended = true;
    }
    
}
