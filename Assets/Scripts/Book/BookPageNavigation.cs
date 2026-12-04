using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BookPageNavigation : MonoBehaviour
{
    [Header("Navigation UI - tự tìm nếu chưa gán")]
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text pageCounter;

    private int currentPage = 0;
    private int totalPages = 1;
    private Action<int> onPageChanged;

    private void Awake()
    {
        FindReferences();
        if (prevButton != null) prevButton.onClick.AddListener(PreviousPage);
        if (nextButton != null) nextButton.onClick.AddListener(NextPage);
        UpdatePageUI();
    }

    private void FindReferences()
    {
        if (prevButton == null)
        {
            Transform t = transform.Find("PrevButton");
            if (t != null) prevButton = t.GetComponent<Button>();
        }

        if (nextButton == null)
        {
            Transform t = transform.Find("NextButton");
            if (t != null) nextButton = t.GetComponent<Button>();
        }

        if (pageCounter == null)
        {
            Transform t = transform.Find("PageCounter");
            if (t != null) pageCounter = t.GetComponent<TMP_Text>();
        }
    }

    public void Configure(int pageCount, Action<int> pageChangedCallback)
    {
        FindReferences();
        totalPages = Mathf.Max(1, pageCount);
        currentPage = 0;
        onPageChanged = pageChangedCallback;
        UpdatePageUI();
    }

    public void PreviousPage()
    {
        if (currentPage <= 0) return;
        currentPage--;
        UpdatePageUI();
        onPageChanged?.Invoke(currentPage);
    }

    public void NextPage()
    {
        if (currentPage >= totalPages - 1) return;
        currentPage++;
        UpdatePageUI();
        onPageChanged?.Invoke(currentPage);
    }

    private void UpdatePageUI()
    {
        if (pageCounter != null)
            pageCounter.text = $"Trang {currentPage + 1}/{totalPages}";
        if (prevButton != null)
            prevButton.interactable = currentPage > 0;
        if (nextButton != null)
            nextButton.interactable = currentPage < totalPages - 1;
    }
}
