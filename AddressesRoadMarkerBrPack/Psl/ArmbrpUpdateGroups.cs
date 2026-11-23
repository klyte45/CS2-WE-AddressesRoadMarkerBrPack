namespace WE_ARMBRP.Psl
{
    public static class ArmbrpUpdateGroups
    {
        public const ushort Namespace = 0xF462;

        /// <summary>Foreign — owned by AddressesCS2 (<c>0xF450</c>).</summary>
        public const uint AdrRoadMarkerParams = 0xF4500101u;
        /// <summary>Foreign — owned by AddressesCS2 (<c>0xF450</c>).</summary>
        public const uint AdrHighwayRouteNaming = 0xF4500201u;

        public const uint RoadMarkerSignConfig = 0xF4620102u;
        public const uint UiUnitSystem = 0xF4620301u;

        public const uint BuildingAddress = 0x00001201u;
        public const uint GameLocale = 0x00000201u;
        public const uint WeFormatCulture = 0x00000202u;

        public static readonly uint[] TextContentGroups =
        [
            AdrRoadMarkerParams, RoadMarkerSignConfig, AdrHighwayRouteNaming,
            UiUnitSystem, BuildingAddress, GameLocale, WeFormatCulture
        ];

        public static string HexKey(uint id) => "0x" + id.ToString("X8");
    }
}
