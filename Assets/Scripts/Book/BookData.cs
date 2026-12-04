using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BookPageData
{
    [Header("Tiêu đề trang")]
    public string pageTitle;

    [Header("Nội dung lý thuyết")]
    [TextArea(5, 15)]
    public string theory;

    [Header("Ví dụ code")]
    [TextArea(5, 15)]
    public string example;

    [Header("Ghi nhớ")]
    [TextArea(3, 10)]
    public string note;
}

// Dữ liệu của từng quyển sách
[Serializable]
public class BookData
{
    [Header("Thông tin quyển sách")]
    public string bookId;
    public string chapterId;
    public string bookTitle;

    [Header("Danh sách trang sách")]
    public List<BookPageData> pages =
        new List<BookPageData>();
}
