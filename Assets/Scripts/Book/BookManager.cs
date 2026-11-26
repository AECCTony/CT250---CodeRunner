
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BookManager : MonoBehaviour
{
    [Header("Book UI")]
    [SerializeField] private TMP_Text topicTitle;
    [SerializeField] private TMP_Text theoryText;
    [SerializeField] private TMP_Text exampleText;
    [SerializeField] private TMP_Text noteText;

    [Header("Content Sections")]
    [SerializeField] private GameObject exampleTitle;
    [SerializeField] private GameObject exampleBox;
    [SerializeField] private GameObject noteTitle;
    [SerializeField] private GameObject noteBox;

    [Header("Danh sach sach")]
    [SerializeField] private List<BookData> books =
        new List<BookData>();

    [Header("Page Navigation")]
    [SerializeField] private BookPageNavigation pageNavigation;

    private BookData currentBook;

    [System.Serializable]
    private class BookCollection
    {
        public List<BookData> books;
    }

    // ==============================
    // KHOI TAO
    // ==============================

    private void Awake()
    {
        FindUIReferences();
        LoadBooksFromJSON();
    }

    private void Start()
    {
        ClearBookContent();
    }

    // ==============================
    // TU DONG TIM UI
    // ==============================

    private Transform FindChild(string objectName)
    {
        Transform[] children =
            GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child.name == objectName)
                return child;
        }

        return null;
    }

    private TMP_Text FindText(string objectName)
    {
        Transform child = FindChild(objectName);

        if (child == null)
            return null;

        return child.GetComponent<TMP_Text>();
    }

    private GameObject FindUIObject(string objectName)
    {
        Transform child = FindChild(objectName);

        return child != null
            ? child.gameObject
            : null;
    }

    private void FindUIReferences()
    {
        if (topicTitle == null)
            topicTitle = FindText("TopicTitle");

        if (theoryText == null)
            theoryText = FindText("TheoryText");

        if (exampleText == null)
            exampleText = FindText("ExampleText");

        if (noteText == null)
            noteText = FindText("NoteText");

        if (exampleTitle == null)
            exampleTitle = FindUIObject("ExampleTitle");

        if (exampleBox == null)
            exampleBox = FindUIObject("ExampleBox");

        if (noteTitle == null)
            noteTitle = FindUIObject("NoteTitle");

        if (noteBox == null)
            noteBox = FindUIObject("NoteBox");

        if (pageNavigation == null)
        {
            pageNavigation =
                GetComponentInChildren<BookPageNavigation>(true);
        }

        if (exampleText == null)
            Debug.LogWarning(
                "BookManager: Khong tim thay ExampleText!"
            );
    }

    // ==============================
    // DOC JSON
    // ==============================

    private void LoadBooksFromJSON()
    {
        TextAsset jsonAsset =
            Resources.Load<TextAsset>("book_content");

        if (jsonAsset == null)
        {
            Debug.LogWarning(
                "BookManager: Khong tim thay book_content.json"
            );
            return;
        }

        try
        {
            BookCollection loaded =
                JsonUtility.FromJson<BookCollection>(
                    jsonAsset.text
                );

            if (loaded == null ||
                loaded.books == null ||
                loaded.books.Count == 0)
            {
                Debug.LogWarning(
                    "BookManager: JSON khong hop le!"
                );
                return;
            }

            books = loaded.books;

            Debug.Log(
                "BookManager: Da tai " +
                books.Count +
                " quyen tu JSON."
            );
        }
        catch (System.Exception ex)
        {
            Debug.LogError(
                "BookManager: Loi doc JSON: " +
                ex.Message
            );
        }
    }

    // ==============================
    // XOA NOI DUNG BAN DAU
    // ==============================

    private void ClearBookContent()
    {
        currentBook = null;

        if (topicTitle != null)
            topicTitle.text = "Chọn một quyển sách";

        if (theoryText != null)
        {
            theoryText.text = "";
            theoryText.gameObject.SetActive(false);
        }

        if (exampleText != null)
            exampleText.text = "";

        if (noteText != null)
            noteText.text = "";

        if (exampleTitle != null)
            exampleTitle.SetActive(false);

        if (exampleBox != null)
            exampleBox.SetActive(false);

        if (noteTitle != null)
            noteTitle.SetActive(false);

        if (noteBox != null)
            noteBox.SetActive(false);

        if (pageNavigation != null)
            pageNavigation.Configure(1, null);

        RefreshContentLayout();
    }

    // ==============================
    // CHON SACH
    // ==============================

    public void ShowBook(string bookId)
    {
        BookData selectedBook = books.Find(
            book => book != null &&
                    book.bookId == bookId
        );

        if (selectedBook == null)
        {
            Debug.LogWarning(
                "Khong tim thay sach: " + bookId
            );
            return;
        }

        if (BookUnlockManager.Instance == null ||
            !BookUnlockManager.Instance.IsUnlocked(bookId))
        {
            Debug.Log(
                "Sach chua duoc mo khoa: " + bookId
            );
            return;
        }

        if (selectedBook.pages == null ||
            selectedBook.pages.Count == 0)
        {
            ClearBookContent();

            Debug.LogWarning(
                "Sach chua co noi dung: " + bookId
            );
            return;
        }

        currentBook = selectedBook;

        if (pageNavigation != null)
        {
            pageNavigation.Configure(
                currentBook.pages.Count,
                ShowBookPage
            );
        }

        ShowBookPage(0);

        Debug.Log(
            "Da mo sach: " + currentBook.bookTitle
        );
    }

    // ==============================
    // HIEN THI TRANG
    // ==============================

    private void ShowBookPage(int pageIndex)
    {
        if (currentBook == null ||
            currentBook.pages == null ||
            pageIndex < 0 ||
            pageIndex >= currentBook.pages.Count)
        {
            return;
        }

        BookPageData page =
            currentBook.pages[pageIndex];

        if (page == null)
            return;

        bool hasTheory =
            !string.IsNullOrWhiteSpace(page.theory);

        bool hasExample =
            !string.IsNullOrWhiteSpace(page.example);

        bool hasNote =
            !string.IsNullOrWhiteSpace(page.note);

        // Tieu de trang
        if (topicTitle != null)
            topicTitle.text = page.pageTitle;

        // ==========================
        // LY THUYET
        // ==========================

        if (theoryText != null)
        {
            theoryText.text =
                hasTheory ? page.theory : "";

            theoryText.gameObject.SetActive(hasTheory);
        }

        // ==========================
        // VI DU CODE
        // ==========================

        if (exampleTitle != null)
            exampleTitle.SetActive(hasExample);

        if (exampleBox != null)
            exampleBox.SetActive(hasExample);

        if (exampleText != null)
        {
            // Dam bao Text duoc bat lai
            exampleText.gameObject.SetActive(hasExample);
            exampleText.enabled = true;

            if (hasExample)
            {
                exampleText.richText = true;
                exampleText.color =
                    new Color32(212, 212, 212, 255);

                exampleText.text =
                    CodeSyntaxHighlighter.Highlight(
                        page.example
                    );

                exampleText.ForceMeshUpdate();
            }
            else
            {
                exampleText.text = "";
            }
        }

        // ==========================
        // GHI NHO
        // ==========================

        if (noteTitle != null)
            noteTitle.SetActive(hasNote);

        if (noteBox != null)
            noteBox.SetActive(hasNote);

        if (noteText != null)
        {
            noteText.gameObject.SetActive(hasNote);
            noteText.enabled = true;

            noteText.text =
                hasNote ? page.note : "";
        }

        RefreshContentLayout();
        ResetScrollPosition();

        Debug.Log(
            "Dang doc: " +
            currentBook.bookTitle +
            " - Trang " + (pageIndex + 1)
        );
    }

    // ==============================
    // CAP NHAT LAYOUT
    // ==============================

    private void RefreshContentLayout()
    {
        Transform contentLayout =
            FindChild("ContentLayout");

        if (contentLayout != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(
                contentLayout as RectTransform
            );
        }

        Transform content =
            FindChild("ContentScrollView");

        if (content != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(
                content as RectTransform
            );
        }
    }

    // ==============================
    // CUON VE DAU TRANG
    // ==============================

    private void ResetScrollPosition()
    {
        Transform scrollObject =
            FindChild("ContentScrollView");

        if (scrollObject == null)
            return;

        ScrollRect scrollRect =
            scrollObject.GetComponent<ScrollRect>();

        if (scrollRect != null)
        {
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    // ==============================
    // 6 QUYEN CHUONG 1
    // ==============================

    public void ShowBook01()
    {
        ShowBook("if_else_01");
    }

    public void ShowBook02()
    {
        ShowBook("if_else_02");
    }

    public void ShowBook03()
    {
        ShowBook("if_else_03");
    }

    public void ShowBook04()
    {
        ShowBook("if_else_04");
    }

    public void ShowBook05()
    {
        ShowBook("if_else_05");
    }

    public void ShowBook06()
    {
        ShowBook("if_else_06");
    }
}
