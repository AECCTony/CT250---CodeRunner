
using UnityEngine;
using TMPro;

public class BookManager : MonoBehaviour
{
    [Header("Book UI")]
    [SerializeField] private TMP_Text topicTitle;
    [SerializeField] private TMP_Text theoryText;
    [SerializeField] private TMP_Text exampleText;
    [SerializeField] private TMP_Text noteText;

    private void Start()
    {
        ShowChapter1();
    }

    public void ShowChapter1()
    {
        topicTitle.text = "Câu lệnh điều kiện";

        theoryText.text =
            "if: thực hiện khi điều kiện đúng.\n" +
            "else: thực hiện khi điều kiện sai.\n" +
            "else if: kiểm tra thêm điều kiện.\n" +
            "&&: cả hai điều kiện đúng.\n" +
            "||: ít nhất một điều kiện đúng.";

        exampleText.text =
            "int x = 7;\n" +
            "if (x % 2 == 0)\n" +
            "    printf(\"Even\");\n" +
            "else\n" +
            "    printf(\"Odd\");";

        noteText.text =
            "Kết quả: Odd.\n" +
            "== là so sánh bằng.\n" +
            "0 là sai, khác 0 là đúng.";
    }

    public void ShowChapter2()
    {
        topicTitle.text = "Vòng lặp";

        theoryText.text =
            "for: lặp theo biến đếm.\n" +
            "while: kiểm tra điều kiện trước.\n" +
            "do-while: chạy ít nhất một lần.";

        exampleText.text =
            "for (int i = 1; i <= 3; i++)\n" +
            "    printf(\"%d\", i);";

        noteText.text =
            "Kết quả: 123.\n" +
            "i++: tăng 1.\n" +
            "i += 2: tăng 2.\n" +
            "sum += i: cộng i vào tổng.";
    }
}
