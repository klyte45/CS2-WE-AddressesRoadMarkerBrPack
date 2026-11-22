namespace WE_ARMBRP.Psl
{
    public static class ArmbrpUpdateGroups
    {
        public const ushort Namespace = 0xF462;

        public const uint RoadMarkerParams = 0xF4620101u;
        public const uint RoadMarkerSignConfig = 0xF4620102u;
        public const uint HighwayRouteNaming = 0xF4620201u;
        public const uint UiUnitSystem = 0xF4620301u;

        public const uint BuildingAddress = 0x00001201u;
        public const uint GameLocale = 0x00000201u;
        public const uint WeFormatCulture = 0x00000202u;

        public static readonly uint[] MarkerDataGroups =
        [
            RoadMarkerParams, RoadMarkerSignConfig, HighwayRouteNaming
        ];

        public static readonly uint[] TextContentGroups =
        [
            RoadMarkerParams, RoadMarkerSignConfig, HighwayRouteNaming,
            UiUnitSystem, BuildingAddress, GameLocale, WeFormatCulture
        ];

        public static string HexKey(uint id) => "0x" + id.ToString("X8");
    }
}
