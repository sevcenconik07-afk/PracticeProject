using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class GeneralLinksManager
{
    public readonly DiContainer sceneContainer;

    public string GamePath { get; private set; } 

    private string GamePathId = "Gamme";

    public string test34  = "0l";

    public GeneralLinksManager(string sceneTag)
    {
       GamePath =  Application.persistentDataPath;

       sceneContainer = new DiContainer();
       EventBus eventBus = new EventBus();

       sceneContainer.RegisterInstance(eventBus);

    }
   

}
