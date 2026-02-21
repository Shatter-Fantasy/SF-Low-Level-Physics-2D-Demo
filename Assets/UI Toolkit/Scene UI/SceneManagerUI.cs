using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SF.PhysicsLowLevel.Demo
{
   
    public class SceneManagerUI : MonoBehaviour
    {
        private UIDocument _uiDocument;
        private VisualElement _sceneViewRoot;

        public List<SceneConfigurationData> SceneConfigurations = new();
        
        private void Awake()
        {
            TryGetComponent(out _uiDocument);
        }

        private void Start()
        {
            if (_uiDocument == null)
                return;

            _sceneViewRoot = _uiDocument.rootVisualElement.Q<VisualElement>("scene__view-root");

            FloatField spawnAmountField = new("Spawn Amount")
            {
                name = "spawn-count__input-field"
            };
            _sceneViewRoot.Add(spawnAmountField);
        }
    }
}
