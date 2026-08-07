using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LetterSpawner : MonoBehaviour
{
    [SerializeField] private ImageSpawner _imageSpawner;
    [SerializeField] private List<Letter> _letters;

    [SerializeField] private Transform _spawnPoint1;
    [SerializeField] private Transform _spawnPoint2;

    private List<Letter> _lettersSpawned = new List<Letter>();

    private void OnEnable()
    {
        _imageSpawner.ImageSpawned += DestroyLetters;
    }

    private void OnDisable()
    {
        _imageSpawner.ImageSpawned -= DestroyLetters;
    }

    private void SpawnLetters(string name)
    {
        for (int i = 0; i < name.Length; i++)
        {
            Letter letter = Instantiate(_letters.Find(letter => letter.Let == name[i].ToString()), Tools.GetRandomPosition(_spawnPoint1.position, _spawnPoint2.position), Quaternion.identity, transform);
            _lettersSpawned.Add(letter);
        }
    }

    private void DestroyLetters(string name)
    {
        if (_lettersSpawned.Count > 0)
        {
            foreach (Letter letter in _lettersSpawned)
            {
                Destroy(letter.gameObject);
            }
        }

        _lettersSpawned = new List<Letter>();

        SpawnLetters(name);
    }
}
