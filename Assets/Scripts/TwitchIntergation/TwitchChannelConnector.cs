using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Net.Sockets;
using System.IO;

public class TwitchChannelConnector : MonoBehaviour
{
    public UnityEvent<string, string> OnChatMessage;

    TcpClient twitch;
    StreamWriter writer;
    StreamReader reader;

    public string url;
    public int port;

    public string username;
    public string channelName;
    public string oAuth;

    public string message;
    public float ping;
    public int splitPoint;
    public string chatter;
    public string msg;

    private void ConnectToTwitch()
    {
        twitch = new TcpClient(url, port);
        writer = new StreamWriter(twitch.GetStream());
        reader = new StreamReader(twitch.GetStream());

        writer.WriteLine("PASS " + oAuth);
        writer.WriteLine("NICK " + username.ToLower());
        writer.WriteLine("JOIN #" + channelName.ToLower());
        writer.Flush();
    }

    private void Awake()
    {
        Debug.Log("connecting to Channel");
        ConnectToTwitch();
    }

    private void OnEnable()
    {
        ConnectToTwitch();
    }

    void Update()
    {
        ping += Time.deltaTime;

        if(ping > 60)
        {
            writer.WriteLine("PING " + url);
            writer.Flush();
            ping = 0;
        }

        if(twitch.Available > 0)
        {
            message = reader.ReadLine();

            Debug.Log("Connected");

            if (message.Contains("PRIVMSG"))
            {
                splitPoint = message.IndexOf("!");
                chatter = message.Substring(1, splitPoint);

                splitPoint = message.IndexOf(":", 1);
                msg = message.Substring(splitPoint + 1);

                OnChatMessage?.Invoke(chatter, msg);
            }
            print(message);
        }
    }
}
