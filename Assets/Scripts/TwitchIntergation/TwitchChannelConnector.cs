using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Net.Sockets;
using System.IO;
using TMPro;
using UnityEngine.UI;

public class TwitchChannelConnector : MonoBehaviour
{
    public UnityEvent<string, string> OnChatMessage;

    TcpClient twitch;
    StreamWriter writer;
    StreamReader reader;

    const string url = "irc.chat.twitch.tv";
    const int port = 6667;

    const string username = "Puyu";
    public string channelName;
    public string oAuth;
    
    public string message;
    public float ping;
    public int splitPoint;
    public string chatter;
    public string msg;

    public bool inGame;

    public bool hasConnectedToTwitch;
    public bool hasConnectedToTheChannel;

    public TMP_InputField channelNameText;
    public TMP_InputField oAuthText;

    public TextMeshProUGUI connectionStatusMessage;

    public GameObject playButton;
    public GameObject fakeButton;

    private async void ConnectToTwitch()
    {
        twitch = new TcpClient(url, port);
        writer = new StreamWriter(twitch.GetStream());
        reader = new StreamReader(twitch.GetStream());

        writer.Flush();

        await writer.WriteLineAsync("PASS " + oAuth);

        await writer.WriteLineAsync("NICK " + username.ToLower());

        await writer.WriteLineAsync("JOIN #" + channelName.ToLower());

        hasConnectedToTwitch = false;
        hasConnectedToTheChannel = false;

        ReadMessage();

        writer.Flush();
    }

    private async void ReadMessage()
    {
        while (true)
        {
            message = await reader.ReadLineAsync();

            if (message != null && inGame)
            {
                Debug.Log(message);

                if (message.Contains("PRIVMSG"))
                {
                    splitPoint = message.IndexOf("!");
                    chatter = message.Substring(1, splitPoint);

                    splitPoint = message.IndexOf(":", 1);
                    msg = message.Substring(splitPoint + 1);

                    OnChatMessage?.Invoke(chatter, msg);
                }
                message = null;
            }

            if (message != null && !inGame)
            {
                if (message.Contains("001") && !hasConnectedToTheChannel)
                {
                    hasConnectedToTwitch = true;
                    connectionStatusMessage.text = "Le OAuth inseré est valide" + "\n" +
                                                   "Le nom de chaine n'est pas valide";
                    connectionStatusMessage.color = Color.red + Color.green * 0.25f;
                }

                if (message.Contains("End of /NAMES list") && !hasConnectedToTheChannel)
                {
                    hasConnectedToTheChannel = true;
                    connectionStatusMessage.text = "Bravo! Tout est en ordre pour" + "\n" +
                                                   "debuter votre aventure! Bonne chance";
                    connectionStatusMessage.color = Color.green;

                    playButton.SetActive(true);
                    fakeButton.SetActive(false);

                    PlayerPrefs.SetString("TwitchChannelName", channelName);
                    PlayerPrefs.SetString("Authentificator", oAuth);
                }
            }

            message = null;
        }
    }

    private void Awake()
    {
        channelName = PlayerPrefs.GetString("TwitchChannelName");
        oAuth = PlayerPrefs.GetString("Authentificator");

        print(inGame);

        ConnectToTwitch();
    }

    private void Start()
    {
        if (!inGame)
        {
            channelNameText.text = channelName;
            oAuthText.text = oAuth;

            playButton.SetActive(false);
            fakeButton.SetActive(true);
        }
    }

    void Update()
    {
        ping += Time.deltaTime;

        if (ping > 60)
        {
            writer.WriteLine("PING " + url);
            writer.Flush();
            ping = 0;
        }
    }
    
    public void TryToConnect()
    {
        if (channelNameText != null) channelName = channelNameText.text;
        if (oAuthText != null) oAuth = oAuthText.text;

        if (oAuth == null) oAuth = "oauth:";

        connectionStatusMessage.gameObject.SetActive(false);

        playButton.SetActive(false);
        fakeButton.SetActive(true);

        connectionStatusMessage.text = "Le OAuth inseré n'est pas valide";
        connectionStatusMessage.color = Color.red;

        connectionStatusMessage.gameObject.SetActive(true);

        ConnectToTwitch();
    }
}
