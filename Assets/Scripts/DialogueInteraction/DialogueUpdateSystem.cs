using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Animations;

public class DialogueUpdateSystem : MonoBehaviour
{
    public List<GameObject> DialoguesTriggered;

    public GameObject player;

    public Image imageComponent;
    public Text textComponent;

    public Text fluidTextComponent;
    public CanvasGroup imageSymbol;

    public Text inputText;
    public Text blinkingBar;

    public bool isDialogueUp;
    public bool isDialogueTriggered;

    public string[] textToBeDisplayed;
    public float textSpeed;
    public float baseTextTime;
    public float textTime;
    public int i;
    public int j;
    public List<string> inputsSaved = new List<string>();

    public float alpha;
    public float speedMultiplier;
    public float blink;
    public void Awake()
    {
        player = GameObject.FindWithTag("Player").gameObject;
        imageComponent = this.transform.GetChild(0).GetComponent<Image>();
        textComponent = this.transform.GetChild(1).GetComponent<Text>();
        fluidTextComponent = this.transform.GetChild(2).GetComponent<Text>();
        imageSymbol = this.transform.GetChild(3).GetComponent<CanvasGroup>();
        inputText = this.transform.GetChild(4).GetComponent<Text>();
        blinkingBar = this.transform.GetChild(5).GetComponent<Text>();
    }

    public void Start()
    {
        this.gameObject.transform.parent.GetComponent<CanvasGroup>().alpha = 1;
        Initialize();
    }

    public void Initialize()
    {
        textToBeDisplayed = new string[2] { "00", "0" };
        isDialogueUp = true;
        imageComponent.color = new Color(imageComponent.color.r, imageComponent.color.g, imageComponent.color.b, 0);
        textComponent.color = new Color(textComponent.color.r, textComponent.color.g, textComponent.color.b, 0);
        textComponent.text = "";
        fluidTextComponent.text = "";
        fluidTextComponent.enabled = true;
        inputText.text = "";
        imageSymbol.alpha = 0;
        i = 0;
        inputText.color = new Color(inputText.color.r, inputText.color.g, inputText.color.b, 1);
        textTime = baseTextTime;
        alpha = 1;
        blinkingBar.enabled = false;
        blink = 0;
    }

    public void DialogueHasTriggered(GameObject dialogueObj, string textContained, bool needEntry)
    {
        if (!DialoguesTriggered.Contains(dialogueObj))
        {
            DialoguesTriggered.Add(dialogueObj);
            Initialize();

            isDialogueUp = false;
            isDialogueTriggered = true;
            textToBeDisplayed = textContained.Split(char.Parse("\n"), 2, System.StringSplitOptions.RemoveEmptyEntries);
            textComponent.text = textToBeDisplayed[0];

            if (needEntry)
            {
                Debug.Log("new INPUT Dialogue Triggered");
                player.GetComponent<ThirdPersonController>().enabled = false;
                imageComponent.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(820, 615);
                imageSymbol.gameObject.SetActive(true);
                textTime = baseTextTime;
                alpha = 1;
            }

            if (!needEntry)
            {
                Debug.Log("new Dialogue Triggered");
                imageComponent.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(820, 120);
                imageSymbol.gameObject.SetActive(false);
                textTime = baseTextTime * 0.5f;
                alpha = 0.5f;
            }
        }
    }
    public void Update()
    {

        if (Input.GetKeyDown(KeyCode.X) && Input.GetKey(KeyCode.LeftControl) && player != null)
        {
            isDialogueTriggered = false;
            DialoguesTriggered[DialoguesTriggered.Count - 1].transform.GetChild(0).GetChild(0).GetComponent<Animator>().enabled = true;
        }

        if (Input.GetKeyUp(KeyCode.X) && Input.GetKey(KeyCode.LeftControl) && player != null)
        {
            DialoguesTriggered[DialoguesTriggered.Count - 1].transform.GetChild(0).GetChild(0).GetComponent<Animator>().enabled = false;
            Initialize();
            player.GetComponent<ThirdPersonController>().enabled = true;
        }


        if (!isDialogueUp && isDialogueTriggered)
        {
            if (imageComponent.color.a <= alpha)
            {
                imageComponent.color += new Color(0, 0, 0, 0.5f * Time.deltaTime * speedMultiplier);
            }

            if (imageComponent.color.a >= alpha && textComponent.color.a <= 1)
            {
                textComponent.color += new Color(0, 0, 0, 2 * Time.deltaTime * speedMultiplier);
            }

            if (textComponent.color.a >= 1)
            {
                if(textTime > -baseTextTime * 0.5f)
                {
                    textTime -= Time.deltaTime * textSpeed;
                }

                if (i < textToBeDisplayed[1].Length && textTime < 0)
                {
                    textTime = 10f;
                    i++;
                }
                fluidTextComponent.text = textToBeDisplayed[1].Substring(0, i);
            }

            if (!imageSymbol.gameObject.activeInHierarchy)
            {
                if(textTime < -baseTextTime * 0.25f)
                {
                    isDialogueUp = true;
                }
            }

            if (imageSymbol.gameObject.activeInHierarchy)
            {
                if (i >= textToBeDisplayed[1].Length)
                {
                    imageSymbol.alpha += 0.5f * Time.deltaTime * speedMultiplier;
                }

                if (imageSymbol.alpha >= 1)
                {
                    blinkingBar.enabled = false;

                    if (inputText.text.Length < 1)
                    {
                        blinkingBar.enabled = true;
                        blink += Time.deltaTime;
                        if (blink >= 1) { blink = 0; }
                        blinkingBar.color = new Color(blink, blink, blink, 1);
                    }


                    if (Input.inputString != null)
                    {
                        foreach (char c in Input.inputString)
                        {
                            inputText.text += c;

                            if (c == '\b' && inputText.text.Length > 1)
                            {
                                inputText.text = inputText.text.Substring(0, inputText.text.Length - 2);
                            }

                            if (c == '\n' || c == '\r')
                            {
                                inputText.text = inputText.text.Substring(0, inputText.text.Length - 1);
                                if (inputText.text.Length > 0)
                                {
                                    isDialogueUp = true;
                                    inputsSaved.Add(inputText.text);
                                    player.GetComponent<ThirdPersonController>().enabled = true;
                                }
                            }
                        }
                    }
                }
            }
        }

        if (isDialogueUp && isDialogueTriggered)
        {

            if (textTime <= 0)
            {
                textTime += Time.deltaTime * textSpeed * 3;
            }

            j = textToBeDisplayed[0].Length - textToBeDisplayed[1].Length;

            if (textTime >= 0 && textTime < baseTextTime * 0.5f && (textComponent.text.Length > 0 || fluidTextComponent.text.Length > 0))
            {
                textTime = -10f;
                i--;
            }

            if (i + j >= 0)
            {
                textComponent.text = textToBeDisplayed[0].Substring(0, i + j);
            }
            if (i >= 0)
            {
                fluidTextComponent.text = textToBeDisplayed[1].Substring(0, i);
            }


            textComponent.color -= new Color(0, 0, 0, (10 / (textComponent.text.Length + fluidTextComponent.text.Length + 5)) * Time.deltaTime * speedMultiplier);

            if (textComponent.color.a <= 0.75f)
            {
                imageComponent.color -= new Color(0, 0, 0, 2f * Time.deltaTime * speedMultiplier);
            }

            if(imageComponent.color.a <= 0)
            {
                imageSymbol.alpha -= 0.25f * Time.deltaTime;
                inputText.color -= new Color(0, 0, 0, 0.25f * Time.deltaTime * speedMultiplier);
                DialoguesTriggered[DialoguesTriggered.Count - 1].transform.GetChild(0).GetChild(0).GetComponent<Animator>().enabled = true;
            }

            if(imageComponent.color.a <= 0 && imageSymbol.alpha <= 0)
            {
                isDialogueTriggered = false;
                DialoguesTriggered[DialoguesTriggered.Count - 1].transform.GetChild(0).GetChild(0).GetComponent<Animator>().enabled = false;
            }
        }
    }
}
