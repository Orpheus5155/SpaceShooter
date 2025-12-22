using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image portraitImage;

    [Header("References")]
    [SerializeField] private Ship playerShip;        // drag Ship vào
    [SerializeField] private GameManager gameManager; // drag GameManager vào

    [SerializeField] private GameObject gameUI; // Canvas UI gameplay

    [Header("Eggman")]
    [SerializeField] private SpriteRenderer eggmanSprite;
    [SerializeField] private Transform eggmanTransform;
    [SerializeField] private Vector3 eggmanExitPos;
    [SerializeField] private float eggmanMoveDuration = 1.2f;


    [System.Serializable]
    public class Line
    {
        public string speakerName;
        [TextArea] public string sentence;
        public Sprite speakerPortrait; 
    }

    [Header("Dialogue Lines")]
    [SerializeField] private Line[] lines;

    [Header("Typewriter Settings")]
    [SerializeField] private float typingSpeed = 0.03f;   // giây / ký tự

    [Header("Typewriter Sound")]
    [SerializeField] private AudioSource typeAudioSource; // kéo AudioSource vào đây
    [SerializeField] private AudioClip typeSFX;          // kéo clip “beep” vào đây
    [SerializeField] private int lettersPerBeep = 2;     // bao nhiêu ký tự thì kê

    private int index = 0;
    private bool isPlaying = false;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private bool _gameplayStarted = false;

    void Start()
    {
         // lúc vào scene
        if (gameUI != null) gameUI.SetActive(false);   // Ẩn UI gameplay

        // lock control & spawn khi bắt đầu scene
        if (playerShip != null) playerShip.canControl = false;
        if (gameManager != null) gameManager.canSpawn = false;

        dialoguePanel.SetActive(true);
        dialogueText.text = "";
        nameText.text = "";

        StartDialogue();
    }

    void Update()
    {
        if (!isPlaying) return;

        // Press any key / click to advance
        if (WasAdvancePressedThisFrame())
        {
            if (isTyping)
            {
                // đang gõ → hiện full câu ngay
                StopCoroutine(typingCoroutine);
                dialogueText.text = lines[index].sentence;
                isTyping = false;
            }
            else
            {
                // đã gõ xong → sang câu tiếp
                NextLine();
            }
        }
    }

    private bool WasAdvancePressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            return true;

        if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame))
            return true;

        if (Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.startButton.wasPressedThisFrame))
            return true;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.anyKeyDown)
            return true;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            return true;
#endif

        return false;
    }

    public void StartDialogue()
    {
        index = 0;
        isPlaying = true;
        ShowLine();
    }

    void ShowLine()
    {
        if (index >= lines.Length)
        {
            EndDialogue();
            return;
        }

        Line line = lines[index];
        nameText.text = line.speakerName;

        nameText.text = lines[index].speakerName;

        if (portraitImage != null)
    {
        portraitImage.sprite = line.speakerPortrait;
        portraitImage.enabled = line.speakerPortrait != null; // nếu null thì ẩn
    }
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeSentence(lines[index].sentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";
        
        int charCount = 0;

        foreach (char c in sentence)
        {
            dialogueText.text += c;
            charCount++;
             if (!char.IsWhiteSpace(c) && charCount % lettersPerBeep == 0)
            {
                PlayTypeSound();
            }
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

     void PlayTypeSound()
    {
        if (typeAudioSource == null || typeSFX == null) return;

        // dùng PlayOneShot để không bị cắt tiếng trước đó
        typeAudioSource.PlayOneShot(typeSFX);
    }


    void NextLine()
    {
        index++;
        ShowLine();
    }

    void EndDialogue()
    {
        isPlaying = false;
        dialoguePanel.SetActive(false);

        // Start gameplay immediately after dialogue ends.
        StartGameplay();

        // Run Eggman exit animation (visual only).
        StartCoroutine(EggmanExitRoutine());
    }

    private void StartGameplay()
    {
        if (_gameplayStarted)
            return;
        _gameplayStarted = true;

        if (playerShip != null) playerShip.canControl = true;
        if (gameManager != null) gameManager.BeginGameWaves();
        if (gameUI != null) gameUI.SetActive(true);
    }

    private IEnumerator EggmanExitRoutine()
    {
        if (eggmanTransform == null)
            yield break;

        if (eggmanSprite != null)
        {
            // Turn around before leaving.
            eggmanSprite.flipX = !eggmanSprite.flipX;
        }

        Vector3 startPos = eggmanTransform.position;
        Vector3 targetPos = eggmanExitPos;
        float t = 0f;

        while (t < eggmanMoveDuration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Clamp01(t / eggmanMoveDuration);
            eggmanTransform.position = Vector3.Lerp(startPos, targetPos, lerp);
            yield return null;
        }
    }
}
