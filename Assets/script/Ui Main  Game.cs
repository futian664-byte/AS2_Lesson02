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
    void OnEnable()
    {
        if (uid == null) uid = GetComponent<UIDocument>();

        if (uid != null)
        {
            _root = uid.rootVisualElement;

            // --- スコアテキストの取得とチェック ---
            _scoreText = _root.Q<Label>("score-label");
            if (_scoreText != null)
            {
                _scoreText.text = "ここにスコアの文字列を表示する。";
            }
            else
            {
                Debug.LogWarning("【デバッグ】'score-label' という名前のLabelが見つかりません！");
            }

            // --- 終了ボタンの取得とチェック ---
            _gameQuitButton = _root.Q<Button>("game-quit-button");
            if (_gameQuitButton != null)
            {
                _gameQuitButton.clicked += () =>
                {
                    Debug.Log("ゲーム終了");
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                };
            }
            else
            {
                Debug.LogWarning("【デバッグ】'game-quit-button' という名前のButtonが見つかりません！");
            }
        }
    }
}