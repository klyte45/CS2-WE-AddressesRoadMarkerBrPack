using Game;
using Game.SceneFlow;
using Game.Settings;
using Unity.Entities;

namespace WE_ARMBRP.Psl
{
    /// <summary>Refreshes <see cref="ArmbrpUpdateGroups.UiUnitSystem"/> when game UI units change.</summary>
    public partial class ArmbrpUiUnitSystemObserver : GameSystemBase
    {
        private InterfaceSettings.UnitSystem m_lastUnitSystem;
        private bool m_hasLast;

        protected override void OnUpdate()
        {
            var settings = GameManager.instance?.settings?.userInterface;
            if (settings == null) return;

            var current = settings.unitSystem;
            if (!m_hasLast)
            {
                m_lastUnitSystem = current;
                m_hasLast = true;
                return;
            }

            if (current != m_lastUnitSystem)
            {
                m_lastUnitSystem = current;
                PslRegistration.Refresh(ArmbrpUpdateGroups.UiUnitSystem);
            }
        }
    }
}
