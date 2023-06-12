using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CSVReader : MonoBehaviour
{

    public TextAsset textAssetData;
    public string[][] credits;

    [SerializeField] private float scrollSpeed;

    private int columnCount;
    private TMP_Text text;

    private void OnEnable()
    {
        text = GetComponent<TMP_Text>();
        text.rectTransform.anchoredPosition = new Vector3(0, -2116);
        ReadCSV();
    }

    private void Update()
    {
        ScrollingText(scrollSpeed);
    }

    public void ReadCSV()
    {
        
        string[] rows = textAssetData.text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
        credits = new string[rows.Length][];

        string[] lines = textAssetData.text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

        string[] firstColumn = lines[0].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries); //Used to get how many columns there are in the csv file that also why we Remove the empty spaces

        columnCount = firstColumn.Length;
        
        for (int i = 0; i < rows.Length; i++)
        {
            credits[i] = rows[i].Split(new char[] { ';' }, StringSplitOptions.None);
        }

        string creditText ="";
        
        for (int i = 0; i < columnCount; i++) //columnCount only works if the first row doesn't have any empty space. Otherwise it might cause errors (index Out of range)
        {
            for (int j = 0; j < lines.Length; j++)
            {
                if (credits[j][i] != "")
                {
                    if (j == 0 && i != 0) // i = 0 means the first column of the csv file and j = 0 means the first row
                    {
                        creditText += "\r\n\r\n";
                    }
                    creditText += credits[j][i] + "\n";
                    
                    if (j==0)
                    {
                        creditText += "\r";
                    }
                }
            }
        }
        text.text = creditText;
    }

    private void ScrollingText(float scrollSpeed)
    {
        transform.position += new Vector3(0, scrollSpeed * Time.deltaTime, 0);
    }
}
