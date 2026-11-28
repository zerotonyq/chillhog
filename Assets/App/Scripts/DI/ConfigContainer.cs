using System.Collections.Generic;
using App.Scripts.DI.Base;
using UnityEngine;

namespace App.Scripts.DI
{
    public class ConfigContainer : DiContainer<ScriptableObject>
    {
        public static ConfigContainer Instance { get; set; }
        [SerializeField] private List<ScriptableObject> configs = new();

        public override void Initialize()
        {
            Instance = this;
            base.Initialize();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            Instance = null;
        }

        public override void Register()
        {
            foreach (var config in configs) 
                locator.Add(config.GetType(), config);
        }
    }
}