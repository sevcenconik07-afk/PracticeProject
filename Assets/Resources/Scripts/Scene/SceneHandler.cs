using UnityEngine;

public class SceneHandler : MonoBehaviour
{
    [SerializeField] private string SceneId;

    public static GeneralLinksManager linksManager { get; private set; }


    private void Awake()
    {

        linksManager = new GeneralLinksManager(SceneId);
        Debug.Log("fd");
        
    }
}
