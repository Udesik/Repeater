using UnityEngine;
using System.Collections.Generic;
using System;

public class SlotsSpawner : MonoBehaviour
{
    [SerializeField] private Slot _slotPrefab;
    [SerializeField] private ImageSpawner _imageSpawner;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _slotOffset;

    private int _slotCount;
    private List<Slot> _slots = new List<Slot>();

    public event Action<List<Slot>> SlotsSpawned;

    private void OnEnable()
    {
        _imageSpawner.ImageSpawned += SetSlotCount;
    }

    private void OnDisable()
    {
        _imageSpawner.ImageSpawned -= SetSlotCount;
    }

    private void SetSlotCount(string name)
    {
        Debug.Log(name);
        _slotCount = name.Length;
        
        DestroySlots();
    }

    private void SpawnSlots()
    {
        for (int i = 0; i < _slotCount; i++)
        {
            Vector3 position = _spawnPoint.position;
            position.x += _slotOffset * i;

            Slot slot = Instantiate(_slotPrefab, position, _spawnPoint.rotation, transform);
            _slots.Add(slot);
        }

        SlotsSpawned?.Invoke(_slots);
    }

    private void DestroySlots()
    {
        if (_slots.Count > 0)
        {
            foreach (Slot slot in _slots)
            {
                Destroy(slot.gameObject);
            }
        }

        _slots = new List<Slot>();

        SpawnSlots();
    }
}
