using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MissionResult : MonoBehaviour
{
    [SerializeField] private NPCDialogue instructor;
    [SerializeField] private Text titleText;
    [SerializeField] private Text speakerText;
    [SerializeField] private Text dialogueText;
    [SerializeField] private Button restartButton;
    [SerializeField, TextArea(2, 4)] private string clearDialogue =
        "수고했습니다. 목표를 모두 제압했습니다. 이번 훈련은 여기까지입니다.";
    [SerializeField, TextArea(2, 4)] private string failDialogue =
        "이번 훈련은 여기까지입니다. 다음에는 엄폐물을 활용하며 다시 도전해 보세요.";

    private bool restarting;

    private void Awake()
    {
        restartButton.onClick.AddListener(Restart);
    }

    public void Show(bool cleared)
    {
        titleText.text = cleared ? "임무 완료" : "임무 실패";
        speakerText.text = instructor.SpeakerName;
        dialogueText.text = cleared ? clearDialogue : failDialogue;
        gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Restart()
    {
        if (restarting)
        {
            return;
        }

        restarting = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 씬을 다시 불러와 체력, 문, 대화 진행과 처치 수를 초기 상태로 되돌린다.
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
