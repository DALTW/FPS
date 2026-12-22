using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CapsuleCollider))]
public class NPCDialogue : MonoBehaviour
{
    [SerializeField] private string speakerName = "강태준 교관";
    [SerializeField, TextArea(2, 4)] private string[] dialogueLines =
    {
        "문을 지나면 전투 훈련장입니다. 사격 준비를 하세요.",
        "창고 안의 적 3마리를 모두 처리해 주세요.",
        "좌우의 상자를 엄폐물로 활용하세요. 세 마리를 처치하면 훈련 임무가 완료됩니다."
    };
    [SerializeField, Min(0f)] private float interactionDistance = 2f;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private Text dialoguePrompt;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Text speakerText;
    [SerializeField] private Text dialogueText;

    private CapsuleCollider npcCollider;
    private PlayerMove movement;
    private PlayerFire fire;
    private CamRotate cameraControl;
    private Font dialogueFont;
    private int lineIndex = -1;
    private bool controlsLocked;
    private bool movementWasEnabled;
    private bool fireWasEnabled;
    private bool cameraWasEnabled;

    public string SpeakerName => speakerName;

    private bool CanInteract => player != null && !player.IsDead &&
        (GameManager.Instance == null || !GameManager.Instance.IsFinished);

    private void Awake()
    {
        if (player == null || dialoguePrompt == null || dialoguePanel == null ||
            speakerText == null || dialogueText == null || !player.TryGetComponent(out movement) ||
            !player.TryGetComponent(out fire))
        {
            Debug.LogError("NPCDialogue에 플레이어와 대화 UI를 연결해야 합니다.", this);
            enabled = false;
            return;
        }

        cameraControl = player.GetComponentInChildren<CamRotate>();
        if (cameraControl == null)
        {
            Debug.LogError("NPCDialogue가 플레이어 카메라를 찾지 못했습니다.", this);
            enabled = false;
            return;
        }

        npcCollider = GetComponent<CapsuleCollider>();
        dialoguePrompt.gameObject.SetActive(false);
        dialoguePanel.SetActive(false);

        // Windows에 설치된 한글 글꼴을 대화 UI에 적용한다.
        dialogueFont = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Noto Sans KR", "Gulim" }, 24);
        if (dialogueFont != null)
        {
            dialoguePrompt.font = dialogueFont;
            foreach (Text label in dialoguePanel.GetComponentsInChildren<Text>(true))
            {
                label.font = dialogueFont;
            }
        }
    }

    private void Update()
    {
        if (!CanInteract)
        {
            HideDialogue();
            controlsLocked = false;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (lineIndex >= 0)
        {
            Mouse mouse = Mouse.current;
            if ((keyboard != null && keyboard.spaceKey.wasPressedThisFrame) ||
                (mouse != null && mouse.leftButton.wasPressedThisFrame))
            {
                AdvanceDialogue();
            }
            return;
        }

        // 마지막 대사를 넘긴 입력이 점프나 사격으로 이어지지 않게 다음 프레임에 복구한다.
        RestoreControls();
        bool canTalk = dialogueLines != null && dialogueLines.Length > 0 && IsLookingAtNpc();
        if (dialoguePrompt.gameObject.activeSelf != canTalk)
        {
            dialoguePrompt.gameObject.SetActive(canTalk);
        }

        if (canTalk && keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            OpenDialogue();
        }
    }

    private bool IsLookingAtNpc()
    {
        if ((player.transform.position - transform.position).sqrMagnitude > interactionDistance * interactionDistance)
        {
            return false;
        }

        Transform view = cameraControl.transform;
        float rayDistance = interactionDistance + Vector3.Distance(view.position, player.transform.position);
        return Physics.Raycast(view.position, view.forward, out RaycastHit hit, rayDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider == npcCollider;
    }

    private void OpenDialogue()
    {
        movementWasEnabled = movement.enabled;
        fireWasEnabled = fire.enabled;
        cameraWasEnabled = cameraControl.enabled;
        controlsLocked = true;
        movement.enabled = false;
        fire.enabled = false;
        cameraControl.enabled = false;

        lineIndex = 0;
        speakerText.text = speakerName;
        dialogueText.text = dialogueLines[lineIndex];
        dialoguePrompt.gameObject.SetActive(false);
        dialoguePanel.SetActive(true);
    }

    private void AdvanceDialogue()
    {
        lineIndex++;
        if (lineIndex >= dialogueLines.Length)
        {
            HideDialogue();
            GameManager gameManager = GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.CompleteMissionBriefing();
            }
            return;
        }

        dialogueText.text = dialogueLines[lineIndex];
    }

    private void RestoreControls()
    {
        if (!controlsLocked)
        {
            return;
        }

        controlsLocked = false;
        movement.enabled = movementWasEnabled;
        fire.enabled = fireWasEnabled;
        cameraControl.enabled = cameraWasEnabled;
    }

    private void HideDialogue()
    {
        lineIndex = -1;
        if (dialoguePrompt != null && dialoguePrompt.gameObject.activeSelf)
        {
            dialoguePrompt.gameObject.SetActive(false);
        }
        if (dialoguePanel != null && dialoguePanel.activeSelf)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void OnDisable()
    {
        HideDialogue();
        if (CanInteract)
        {
            RestoreControls();
        }
    }

    private void OnDestroy()
    {
        if (dialogueFont != null)
        {
            Destroy(dialogueFont);
        }
    }
}
