using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlideTutorial : MonoBehaviour
{

    public GameObject tutoSlide;
    public GameObject tutoCanva;
    public GameObject levelLoader;
    public int tutoIndex = 0;

    public void NextTuto()
    {
        if (tutoIndex < tutoSlide.transform.childCount - 1)
        {
            tutoSlide.transform.GetChild(tutoIndex).gameObject.SetActive(false);
            tutoSlide.transform.GetChild(tutoIndex + 1).gameObject.SetActive(true);

            tutoIndex++;
        }
        else
        {
            levelLoader.GetComponent<LevelLoader>().LoadLevel("Scene_Mathieu");
            tutoCanva.SetActive(false);
        }

    }

    public void PreviousTuto()
    {
        if (tutoIndex > 0)
        {
            tutoSlide.transform.GetChild(tutoIndex).gameObject.SetActive(false);
            tutoSlide.transform.GetChild(tutoIndex - 1).gameObject.SetActive(true);

            tutoIndex--;
        }
        else
        {
            tutoCanva.SetActive(false);
        }

    }
}
