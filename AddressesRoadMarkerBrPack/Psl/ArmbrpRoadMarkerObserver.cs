using BridgeAdr;
using Game;
using Game.Common;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace WE_ARMBRP.Psl
{
    /// <summary>
    /// Local observer: when entities are Created/Updated, probe Addresses road-marker data and refresh PSL groups (city-wide).
    /// Throttled — follow-up: move refresh into AddressesCS2 under ns 0xF450.
    /// </summary>
    public partial class ArmbrpRoadMarkerObserver : GameSystemBase
    {
        private EntityQuery m_modifiedQuery;
        private uint m_frame;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_modifiedQuery = GetEntityQuery(new EntityQueryDesc
            {
                Any =
                [
                    ComponentType.ReadOnly<Created>(),
                    ComponentType.ReadOnly<Updated>(),
                ],
                None =
                [
                    ComponentType.ReadOnly<Temp>(),
                    ComponentType.ReadOnly<Deleted>(),
                ],
            });
            RequireForUpdate(m_modifiedQuery);
        }

        protected override void OnUpdate()
        {
            m_frame++;
            if ((m_frame & 15u) != 0) return; // every 16 frames
            if (m_modifiedQuery.IsEmptyIgnoreFilter) return;

            using var entities = m_modifiedQuery.ToEntityArray(Allocator.Temp);
            var found = false;
            for (int i = 0; i < entities.Length; i++)
            {
                Colossal.Hash128 routeDataIndex;
                int numericCustomParam1;
                try
                {
                    (routeDataIndex, _, numericCustomParam1, _) = ADRRoadMarkerInfoBridge.DesconstructRoadMarkerData(entities[i]);
                }
                catch
                {
                    continue;
                }

                if (numericCustomParam1 == 0 && routeDataIndex.Equals(default))
                    continue;

                found = true;
                break;
            }

            if (found)
                PslRegistration.Refresh(ArmbrpUpdateGroups.MarkerDataGroups);
        }
    }
}
