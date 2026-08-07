using UnityEngine;
using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class ImageSpawner : MonoBehaviour
{
    [SerializeField] private Checker _checker;
    [SerializeField] private List<Image> _images;
    [SerializeField] private Transform _spawnPoint;

    public Image CurrentImage { get; private set; }

    public event Action<string> ImageSpawned;

    private void OnEnable()
    {
        _checker.SpawnNextImage += NextImage;
    }

    private void OnDisable()
    {
        _checker.SpawnNextImage -= NextImage;
    }

    private void Start()
    {
        SpawnImage();
    }

    private void SpawnImage()
    {
        if (CurrentImage != null)
        {
            Destroy(CurrentImage.gameObject);
        }

        int index = Random.Range(0, _images.Count);

        Image image = Instantiate(_images[index], _spawnPoint.position, _spawnPoint.rotation, transform);

        CurrentImage = image;
        ImageSpawned?.Invoke(CurrentImage.ImageName);
    }

    private void NextImage()
    {
        Destroy(CurrentImage.gameObject);
        SpawnImage();
    }
}
