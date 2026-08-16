using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _score;

    private void Start()
    {
        _score.text = PlayerPrefs.GetInt("Score").ToString();
    }

    public void StartGame()
    {
        Debug.Log("Start");
        SceneManager.LoadScene("SampleScene");
    }
}
