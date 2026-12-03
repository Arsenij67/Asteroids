using UnityEngine;
using System;

namespace Asteroid.Database
{
    [CreateAssetMenu(fileName = "BootstrapSceneModel", menuName = "Scriptable Objects/BootstrapSceneModel")]
    public class BootstrapSceneData : BaseSceneData
    {
        [field: SerializeField] public string SceneGameName { get; private set; }

        public float UpdateProgress(params bool [] servicesReady)
        {
            int completedCount = 0;
            foreach (var serviceReady in servicesReady)
            {
                completedCount += Convert.ToInt16(serviceReady);
            }
            return (float)completedCount / (servicesReady.Length + 1);
        }
    }
}
