using UnityEngine;
using Meta.XR.BuildingBlocks.AIBlocks;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json.Linq;

public class AIManager : MonoBehaviour
{
    public AIProviderBase providerAsset;

    public SpeechToTextAgent speechToText;
    public TextToSpeechAgent textToSpeach;
    public LlmAgent llmAgent;

    public OVRInput.Button activateButton = OVRInput.Button.One;

    private IChatTask chatTask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chatTask = providerAsset as IChatTask;

        speechToText.onTranscript.AddListener(OnTranscript);
    }

    // Update is called once per frame
    void Update()
    {
        bool isPressed = OVRInput.GetDown(activateButton) || Keyboard.current.spaceKey.wasPressedThisFrame;

        if (isPressed)
        {
            speechToText.StartListening();
        }
    }

    private void OnTranscript(string transcript)
    {
        AskAI(transcript);
    }

    private async Task AskAI(string userText)
    {
        ChatRequest request = new ChatRequest(userText);
        ChatResponse response = await chatTask.ChatAsync(request);

        Debug.Log("Response Raw" + response.Raw);

        string output = GetAnswer(response.Raw.ToString());

        Debug.Log("Response Text" + output);

        textToSpeach.SpeakText(output);
    }

    string GetAnswer(string json)
    {
        var j = JObject.Parse(json);

        return j["output"]
            ?.First(o => (string)o["type"] == "message")
            ?["content"]
            .First(c => (string)c["type"] == "output_text")
            ?["text"]
            ?.ToString() ?? "";
    }
}
