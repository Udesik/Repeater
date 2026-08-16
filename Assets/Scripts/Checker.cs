using UnityEngine;
using System;
using System.Collections.Generic;

public class Checker : MonoBehaviour
{
    [SerializeField] private ImageSpawner _imageSpawner;
    [SerializeField] private SlotsSpawner _slotsSpawner;

    private string _currentImageName;
    private List<Slot> _currentSlots;

    public event Action TrueAnswer;
    public event Action FalseAnswer;
    public event Action SpawnNextImage;

    private void OnEnable()
    {
        _imageSpawner.ImageSpawned += SetCurrentImageName;
        _slotsSpawner.SlotsSpawned += SetCurrentSlots;
    }

    private void OnDisable()
    {
        _imageSpawner.ImageSpawned -= SetCurrentImageName;
        _slotsSpawner.SlotsSpawned -= SetCurrentSlots;
    }

    private void SetCurrentImageName(string name)
    {
        _currentImageName = name;
    }

    private void SetCurrentSlots(List<Slot> slots)
    {
        _currentSlots = slots;
    }

    public void Check()
    {
        if (_currentImageName == GetAnswer())
        {
            Debug.Log("Correct");
            TrueAnswer?.Invoke();
            SpawnNextImage?.Invoke();
        }
        else
        {
            FalseAnswer?.Invoke();
        }
    }

    private string GetAnswer()
    {
        string answer = "";

        for (int i = 0; i < _currentSlots.Count; i++)
        {
            answer += _currentSlots[i].Name;
        }

        return answer;
    }
}
