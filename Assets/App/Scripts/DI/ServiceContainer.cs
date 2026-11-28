using App.Scripts.Common.Services;
using App.Scripts.DI.Base;
using App.Scripts.Features;

namespace App.Scripts.DI
{
    public class ServiceContainer : DiContainer<IGameService>
    {
        public static ServiceContainer Instance { get; set; }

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
            locator.Add(new SimpleService2());
            locator.Add(new SimpleService());
        }
    }
}