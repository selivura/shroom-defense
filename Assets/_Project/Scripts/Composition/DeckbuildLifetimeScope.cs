using NaughtyAttributes;
using ShroomDefense.Gameplay;
using ShroomDefense.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ShroomDefense.Composition
{
    public class DeckbuildLifetimeScope : LifetimeScope
    {
        [SerializeField] [Required] private DeckBuilder _deckBuilder;
        [SerializeField] [Required] private TooltipManager _tooltipManager;
        [SerializeField] [Required] private DeckBuildView _deckBuildView;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_deckBuilder).As<DeckBuilder>();
            builder.RegisterInstance(_tooltipManager).As<TooltipManager>();
            builder.RegisterInstance(_deckBuildView).As<DeckBuildView>();
            builder.RegisterEntryPoint<DeckbuildComposer>(Lifetime.Singleton);
        }
    }
}
