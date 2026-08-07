using UnityEngine;

public class Image : MonoBehaviour
{
    [SerializeField] private string _imageName;

    public string ImageName { get; private set; }

    private void Awake()
    {
        ImageName = _imageName;
    }
}
