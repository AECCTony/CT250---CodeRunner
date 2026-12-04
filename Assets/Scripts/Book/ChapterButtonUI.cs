using UnityEngine;
using UnityEngine.UI;

public class ChapterButtonUI : MonoBehaviour
{
    [Header("Mã quyển sách - khớp Item.topicId")]
    [SerializeField] private string topicId;

    [Header("UI - tự tìm trên cùng GameObject")]
    [SerializeField] private Button chapterButton;
    [SerializeField] private Image buttonBackground;

    [Header("Colors")]
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private Color lockedColor = Color.gray;

    public string TopicId => topicId;

    private void Awake()
    {
        if (chapterButton == null) chapterButton = GetComponent<Button>();
        if (buttonBackground == null) buttonBackground = GetComponent<Image>();
    }

    public void SetUnlocked(bool unlocked)
    {
        if (chapterButton == null) chapterButton = GetComponent<Button>();
        if (buttonBackground == null) buttonBackground = GetComponent<Image>();

        if (chapterButton != null)
        {
            chapterButton.interactable = unlocked;
            // Color Tint có thể ghi đè màu khóa nếu để Transition = Color Tint.
            chapterButton.transition = Selectable.Transition.None;
        }

        if (buttonBackground != null)
            buttonBackground.color = unlocked ? unlockedColor : lockedColor;
    }
}
