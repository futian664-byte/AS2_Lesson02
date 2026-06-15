using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor; // EditorApplication を使うために必要です
#endif

public class UiMainGame : MonoBehaviour
{
    [Header("* * * UI Document * * *")]
    public UIDocument uid;
    private VisualElement _root;
    private Label _scoreText;
    private Button _gameQuitButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _root = uid.rootVisualElement;

        _scoreText = _root.Q<Label>("score-label");
        _scoreText.text = "ココにスコアの文字列を表示する。";

        _gameQuitButton = _root.Q<Button>("game-quit-button");
        _gameQuitButton.clicked += () =>
        {
            Debug.Log("ゲーム終了");

#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        };
    }

    // 中身が空でも {} をしっかり付ける
    public void OnClicked()
    {
        // ボタンを押した時の処理をここに書くか、使わないなら消してもOK
    }

    // Update is called once per frame
    void Update()
    {

    }
}