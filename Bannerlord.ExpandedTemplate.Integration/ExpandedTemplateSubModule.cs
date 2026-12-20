using System;
using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using Bannerlord.ExpandedTemplate.Domain.Logging.Port;
using Bannerlord.ExpandedTemplate.Infrastructure.Logging;
using Bannerlord.ExpandedTemplate.Integration.EquipmentPool;
using Bannerlord.ExpandedTemplate.Integration.HeroEquipment;
using Bannerlord.ExpandedTemplate.Integration.Module;
using Harmony.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.ExpandedTemplate.Integration
{
    public class ExpandedTemplateSubModule : MBSubModuleBase, IDisposable
    {
        // The game builds its own instance of this submodule after SubModuleInjector adds it, so routes given to the
        // API's instance must outlive that instance.
        private static readonly HeroEquipmentRoutes HeroEquipmentRoutes = new();

        private ServiceProvider _serviceProvider;
        private readonly SubModuleInjector _subModuleInjector;
        private readonly ServiceCollection _services;

        public ExpandedTemplateSubModule()
        {
            _services = new ServiceCollection();
            _services.AddSingleton<ILoggerFactory>(new ConsoleLoggerFactory());
            AddHeroEquipmentRoutes();
            ServiceConfiguration.ConfigureServices(_services);
            _services.AddHarmonyPatching();
            _serviceProvider = _services.BuildServiceProvider();
            _subModuleInjector = _serviceProvider.GetRequiredService<SubModuleInjector>();
        }

        public ExpandedTemplateSubModule(ILoggerFactory loggerFactory)
        {
            _services = new ServiceCollection();
            _services.AddSingleton(loggerFactory);
            AddHeroEquipmentRoutes();
            ServiceConfiguration.ConfigureServices(_services);
            _services.AddHarmonyPatching();
            _serviceProvider = _services.BuildServiceProvider();
            _subModuleInjector = _serviceProvider.GetRequiredService<SubModuleInjector>();
        }

        protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
        {
            if (game.GameType is not Campaign || starterObject is not CampaignGameStarter campaignGameStarter) return;

            ServiceConfiguration.RegisterGameDependencies(_services);
            _serviceProvider = _services.BuildServiceProvider();
            _serviceProvider.GetService<IHarmonyPatcher>().ApplyPatches();

            var behaviors = _serviceProvider.GetServices<CampaignBehaviorBase>();
            foreach (var behavior in behaviors) campaignGameStarter.AddBehavior(behavior);
        }

        public void Inject()
        {
            _subModuleInjector.Inject();
        }

        public void RouteHeroEquipment(EncounterType encounterType, IReadOnlyList<HeroEquipmentSlot> slots)
        {
            HeroEquipmentRoutes.Route(encounterType, slots);
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (Campaign.Current == null)
            {
                return;
            }

            mission.AddMissionBehavior(_serviceProvider.GetRequiredService<StealthOutfitRouteLogic>());
        }

        private void AddHeroEquipmentRoutes()
        {
            _services.AddSingleton(HeroEquipmentRoutes);
            _services.AddSingleton<IHeroEquipmentRouter>(HeroEquipmentRoutes);
            _services.AddSingleton<IHeroEquipmentRouteRegistry>(HeroEquipmentRoutes);
        }

        public override void OnGameEnd(Game game)
        {
            base.OnGameEnd(game);
            Dispose();
        }

        public void Dispose()
        {
            if (_serviceProvider != null) _serviceProvider.Dispose();
        }
    }
}
