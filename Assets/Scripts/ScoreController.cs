using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreController : MonoBehaviour
{
    [SerializeField] private GameObject _strickEffect;
    [SerializeField] private Checker _checker;
    [SerializeField] private TextMeshProUGUI _scoreText;

    private int _score = 0;

    private void Start()
    {
        _scoreText.text = _score.ToString();
        _strickEffect.SetActive(false);
    }

    private void OnEnable()
    {
        _checker.TrueAnswer += AddScore;
        _checker.FalseAnswer += DeleteStrick;
    }

    private void OnDisable()
    {
        _checker.TrueAnswer -= AddScore;
        _checker.FalseAnswer -= DeleteStrick;
    }

    private void AddScore()
    {
        _score++;
        _scoreText.text = _score.ToString();

        if (_score > PlayerPrefs.GetInt("Score") && _strickEffect.activeSelf == false)
        {
            _strickEffect.SetActive(true);
        }
    }

    private void DeleteStrick()
    {
        if (_score > PlayerPrefs.GetInt("Score"))
        {
            PlayerPrefs.SetInt("Score", _score);
            Debug.Log("New Highscore: " + _score);
        }

        _score = 0;
        _strickEffect.SetActive(false);
        _scoreText.text = _score.ToString();
        SceneManager.LoadScene("Menu");
    }
}
