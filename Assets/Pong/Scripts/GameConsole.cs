using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Attach to an always-active object, NOT the panel that this script hides.
public class GameConsole : MonoBehaviour
{
    [SerializeField] private GameObject consolePanel;
    [SerializeField] private TMP_InputField commandInput;
    [SerializeField] private TMP_Text outputText;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Ball ball;
    [Tooltip("Optional monospace TMP font, such as Consolas or Courier New.")]
    [SerializeField] private TMP_FontAsset consoleFont;

    private readonly Queue<string> history = new Queue<string>();
    private bool isOpen;
    private float previousTimeScale;
    private GameObject previousSelection;
    private Color originalBackgroundColor;
    private CameraClearFlags originalClearFlags;
    private bool hasOriginalBackground;

    private void Awake()
    {
        if (consolePanel == null || commandInput == null || outputText == null)
        {
            Debug.LogError("Assign Console Panel, Command Input, and Output Text in GameConsole.", this);
            enabled = false;
            return;
        }
        if (gameObject == consolePanel || transform.IsChildOf(consolePanel.transform))
        {
            Debug.LogError("Put GameConsole on an object outside Console Panel.", this);
            enabled = false;
            return;
        }
        if (gameCamera == null) gameCamera = Camera.main;
        if (gameCamera != null)
        {
            originalBackgroundColor = gameCamera.backgroundColor;
            originalClearFlags = gameCamera.clearFlags;
            hasOriginalBackground = true;
        }
        commandInput.lineType = TMP_InputField.LineType.SingleLine;
        commandInput.characterLimit = 120;
        commandInput.richText = false;
        outputText.richText = false;
        ConfigureTerminalLayout();
        commandInput.onSubmit.AddListener(ExecuteCommand);
        consolePanel.SetActive(false);
        WriteLine("Console ready. Type help. Enter runs a command; Esc closes.");
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (!isOpen && keyboard.cKey.wasPressedThisFrame) OpenConsole();
        else if (isOpen && keyboard.escapeKey.wasPressedThisFrame) CloseConsole();
    }

    public void OpenConsole()
    {
        if (isOpen || !isActiveAndEnabled) return;
        previousTimeScale = Time.timeScale;
        previousSelection = EventSystem.current != null
            ? EventSystem.current.currentSelectedGameObject : null;
        isOpen = true;
        Time.timeScale = 0f;
        consolePanel.SetActive(true);
        commandInput.SetTextWithoutNotify("");
        // Wait one frame so the opening C is not typed into the prompt.
        StartCoroutine(FocusPrompt());
    }

    public void CloseConsole()
    {
        if (!isOpen) return;
        isOpen = false;
        StopAllCoroutines();
        if (commandInput != null) commandInput.DeactivateInputField();
        if (consolePanel != null) consolePanel.SetActive(false);
        Time.timeScale = previousTimeScale;
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(previousSelection);
    }

    private IEnumerator FocusPrompt()
    {
        yield return null; // Works while Time.timeScale is zero.
        if (!isOpen) yield break;
        commandInput.Select();
        commandInput.ActivateInputField();
    }

    private void ExecuteCommand(string text)
    {
        if (!isOpen) return;
        string command = text.Trim();
        commandInput.SetTextWithoutNotify("");
        if (command.Length == 0)
        {
            StartCoroutine(FocusPrompt());
            return;
        }

        WriteLine("> " + command);
        string[] parts = command.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        switch (parts[0].ToLowerInvariant())
        {
            case "help":
                WriteLine("background <name or #HEX> - change background (e.g. red, blue, green, purple)");
                WriteLine("background reset - restore the starting background colour");
                WriteLine("speed <1-20> | speed reset - change or reset ball speed");
                WriteLine("clear - clear output | resume / exit - return to game");
                break;

            case "background":
                if (parts.Length != 2)
                {
                    WriteLine("Usage: background red | background #292332 | background reset");
                }
                else if (gameCamera == null)
                {
                    WriteLine("No game camera assigned. Assign it in the Inspector.");
                }
                else if (parts[1].Equals("reset", StringComparison.OrdinalIgnoreCase))
                {
                    if (!hasOriginalBackground)
                    {
                        WriteLine("No starting background saved. Assign the camera before pressing Play.");
                    }
                    else
                    {
                        gameCamera.backgroundColor = originalBackgroundColor;
                        gameCamera.clearFlags = originalClearFlags;
                        WriteLine("Background reset to its original colour.");
                    }
                }
                else if (!ColorUtility.TryParseHtmlString(parts[1], out Color colour))
                {
                    WriteLine("Usage: background red | background #292332 | background reset");
                }
                else
                {
                    gameCamera.clearFlags = CameraClearFlags.SolidColor;
                    gameCamera.backgroundColor = colour;
                    WriteLine("Background changed to " + parts[1].ToUpperInvariant());
                }
                break;

            case "speed":
                if (ball == null) ball = FindFirstObjectByType<Ball>();
                if (parts.Length != 2)
                {
                    WriteLine("Usage: speed 5 | speed 12 | speed reset (range: 1-20)");
                }
                else if (ball == null)
                {
                    WriteLine("No ball found. Use this command in the gameplay scene.");
                }
                else if (parts[1].Equals("reset", StringComparison.OrdinalIgnoreCase))
                {
                    ball.ResetSpeed();
                    WriteLine("Ball speed reset to " + ball.Speed.ToString("0.##", CultureInfo.InvariantCulture));
                }
                else if (float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float speed)
                    && ball.TrySetSpeed(speed))
                {
                    WriteLine("Ball speed changed to " + ball.Speed.ToString("0.##", CultureInfo.InvariantCulture));
                }
                else
                {
                    WriteLine("Enter a number from 1 to 20, or use speed reset.");
                }
                break;

            case "clear":
                history.Clear();
                outputText.text = "";
                break;

            case "resume":
            case "exit":
                CloseConsole();
                return;

            default:
                WriteLine("Unknown command. Type help to see available commands.");
                break;
        }
        StartCoroutine(FocusPrompt());
    }

    private void WriteLine(string text)
    {
        history.Enqueue(text);
        while (history.Count > 8) history.Dequeue();
        outputText.text = string.Join("\n", history);
    }

    private void ConfigureTerminalLayout()
    {
        Image panelImage = consolePanel.GetComponent<Image>();
        if (panelImage != null) panelImage.color = new Color(0.02f, 0.02f, 0.025f, 0.85f);

        TMP_FontAsset font = consoleFont != null ? consoleFont : outputText.font;
        StyleText(outputText, font);
        outputText.raycastTarget = false;
        outputText.overflowMode = TextOverflowModes.Truncate;
        outputText.rectTransform.SetParent(consolePanel.transform, false);
        outputText.rectTransform.anchorMin = Vector2.zero;
        outputText.rectTransform.anchorMax = Vector2.one;
        outputText.rectTransform.offsetMin = new Vector2(16f, 16f);
        outputText.rectTransform.offsetMax = new Vector2(-16f, -58f);

        // Persistent, non-editable prompt, independent of the input's text.
        GameObject promptObject = new GameObject("ConsolePrompt", typeof(RectTransform));
        promptObject.transform.SetParent(consolePanel.transform, false);
        TextMeshProUGUI prompt = promptObject.AddComponent<TextMeshProUGUI>();
        StyleText(prompt, font);
        prompt.text = ">";
        prompt.raycastTarget = false;
        RectTransform promptRect = prompt.rectTransform;
        promptRect.anchorMin = promptRect.anchorMax = new Vector2(0f, 1f);
        promptRect.pivot = new Vector2(0f, 1f);
        promptRect.anchoredPosition = new Vector2(16f, -16f);
        promptRect.sizeDelta = new Vector2(24f, 32f);

        RectTransform inputRect = commandInput.GetComponent<RectTransform>();
        inputRect.SetParent(consolePanel.transform, false);
        inputRect.anchorMin = new Vector2(0f, 1f);
        inputRect.anchorMax = Vector2.one;
        inputRect.pivot = new Vector2(0f, 1f);
        inputRect.offsetMin = new Vector2(44f, -48f);
        inputRect.offsetMax = new Vector2(-16f, -16f);
        commandInput.transition = Selectable.Transition.None;
        Image inputImage = commandInput.GetComponent<Image>();
        if (inputImage != null) inputImage.color = Color.clear;
        commandInput.customCaretColor = true;
        commandInput.caretColor = Color.white;
        commandInput.caretWidth = 2;
        commandInput.selectionColor = new Color(0.3f, 0.5f, 0.8f, 0.5f);
        if (commandInput.placeholder != null) commandInput.placeholder.gameObject.SetActive(false);
        if (commandInput.textViewport != null)
        {
            commandInput.textViewport.anchorMin = Vector2.zero;
            commandInput.textViewport.anchorMax = Vector2.one;
            commandInput.textViewport.offsetMin = Vector2.zero;
            commandInput.textViewport.offsetMax = Vector2.zero;
        }
        StyleText(commandInput.textComponent, font);
        commandInput.textComponent.rectTransform.anchorMin = Vector2.zero;
        commandInput.textComponent.rectTransform.anchorMax = Vector2.one;
        commandInput.textComponent.rectTransform.offsetMin = Vector2.zero;
        commandInput.textComponent.rectTransform.offsetMax = Vector2.zero;
    }

    private static void StyleText(TMP_Text text, TMP_FontAsset font)
    {
        if (font != null) text.font = font;
        text.fontSize = 22f;
        text.enableAutoSizing = false;
        text.fontStyle = FontStyles.Normal;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.margin = Vector4.zero;
    }

    private void OnDisable() => CloseConsole();

    private void OnDestroy()
    {
        if (commandInput != null) commandInput.onSubmit.RemoveListener(ExecuteCommand);
    }
}
