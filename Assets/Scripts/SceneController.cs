using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [SerializeField] private Animator transitionAnim;
    [SerializeField] private float transitionTime = 1f; // chỉnh bằng độ dài clip "End"

    public bool IsLoading { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadScene(string sceneName)
    {
        if (IsLoading) return;
        StartCoroutine(LoadRoutine(() => SceneManager.LoadSceneAsync(sceneName)));
    }

    public void LoadScene(int buildIndex)
    {
        if (IsLoading) return;
        StartCoroutine(LoadRoutine(() => SceneManager.LoadSceneAsync(buildIndex)));
    }

    private IEnumerator LoadRoutine(Func<AsyncOperation> loadFunc)
    {
        IsLoading = true;

        // Hiệu ứng đóng màn
        if (transitionAnim != null)
            transitionAnim.SetTrigger("End");

        yield return new WaitForSecondsRealtime(transitionTime);

        AsyncOperation op = loadFunc();
        if (op != null)
        {
            while (!op.isDone)
                yield return null;
        }

        // Hiệu ứng mở màn ở scene mới
        if (transitionAnim != null)
            transitionAnim.SetTrigger("Start");

        IsLoading = false;
    }
}