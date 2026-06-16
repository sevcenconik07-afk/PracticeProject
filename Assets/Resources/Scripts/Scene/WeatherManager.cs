using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class WeatherManager : MonoBehaviour
{
    [SerializeField] private float dayCicleTimer;
    [SerializeField] private GameObject notificationObject;
    [SerializeField] private TextMeshProUGUI notificationText;

    private float currentTimer;
    private float numberOfDay = 0;
    private EventBus eventBus;
    void Start()
    {
        currentTimer = dayCicleTimer;
        eventBus = SceneHandler.linksManager.sceneContainer.Resolve<EventBus>();
        StartCoroutine(ToShowNumberOfDay());
    }

 
    void Update()
    {
        DayCiclyChange();
    }

    private void DayCiclyChange()
    {
        currentTimer -= Time.deltaTime;

        if (currentTimer < 0)
        {
            numberOfDay++;
            StartCoroutine(ToShowNumberOfDay());
            eventBus.Invoke(new WeatherChangedEvent());
            currentTimer = dayCicleTimer;

        }
    }
    private IEnumerator ToShowNumberOfDay()
    {
        yield return new WaitForSeconds(4);

        notificationText.text = "Day: " + numberOfDay;
        notificationObject.SetActive(true);

        yield return new WaitForSeconds(1);

        notificationObject.SetActive(false);
    }
}
