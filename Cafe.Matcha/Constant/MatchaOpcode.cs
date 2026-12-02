// Copyright (c) FFCafe. All rights reserved.
// Licensed under the AGPL-3.0 license. See LICENSE file in the project root for full license information.

namespace Cafe.Matcha.Constant
{
    using System.Collections.Generic;

    internal enum MatchaOpcode
    {
        ActorControl,
        ActorControlSelf,
        CEDirector,
        CompanyAirshipStatus,
        CompanySubmersibleStatus,
        ContentFinderNotifyPop,
        ResumeEventScene32,
        EventPlay,
        EventStart,
        Examine,
        FateInfo,
        InitZone,
        InventoryTransaction,
        ItemInfo,
        MarketBoardItemListing,
        MarketBoardItemListingCount,
        MarketBoardItemListingHistory,
        MarketBoardRequestItemListingInfo,
        NpcSpawn,
        PlayerSetup,
        PlayerSpawn,
        SubmarineStatusList,
        WorldVisitQueue,
        EventPlay4,
        SystemLogMessage,
        FishCaught,
        StatusEffectList,
        ClientTrigger,
        UpdateInventorySlot,
        Logout,
    }

    internal static class OpcodeStorage
    {
        /*
         * CompanyAirshipStatus -> AirshipTimers
         * CompanySubmersibleStatus -> SubmarineTimers
         * ResumeEventScene32 -> MiniCactpotInit (GROUP_EventResume)
         */
        public static Dictionary<ushort, MatchaOpcode> Global = new Dictionary<ushort, MatchaOpcode>
        {
            { 0x0175, MatchaOpcode.ActorControl },
            { 0x034E, MatchaOpcode.ActorControlSelf },
            { 0x0304, MatchaOpcode.CEDirector },
            { 0x0285, MatchaOpcode.CompanyAirshipStatus },
            { 0x0267, MatchaOpcode.CompanySubmersibleStatus },
            { 0x008B, MatchaOpcode.ContentFinderNotifyPop },
            { 0x0220, MatchaOpcode.ResumeEventScene32 },
            { 0x015C, MatchaOpcode.EventPlay },
            { 0x0152, MatchaOpcode.EventStart },
            { 0x008A, MatchaOpcode.Examine },
            { 0x031D, MatchaOpcode.FateInfo },
            { 0x00CA, MatchaOpcode.InitZone },
            { 0x023D, MatchaOpcode.InventoryTransaction },
            { 0x02F0, MatchaOpcode.ItemInfo },
            { 0x0163, MatchaOpcode.MarketBoardItemListing },
            { 0x02A8, MatchaOpcode.MarketBoardItemListingCount },
            { 0x03DA, MatchaOpcode.MarketBoardItemListingHistory },
            { 0x80ED, MatchaOpcode.MarketBoardRequestItemListingInfo },
            { 0x012C, MatchaOpcode.NpcSpawn },
            { 0x015F, MatchaOpcode.PlayerSetup },
            { 0x00D1, MatchaOpcode.PlayerSpawn },
            { 0x0150, MatchaOpcode.SubmarineStatusList },
            { 0x00CD, MatchaOpcode.WorldVisitQueue },
            { 0x03B4, MatchaOpcode.EventPlay4 },
            { 0x02E2, MatchaOpcode.SystemLogMessage },
            { 0x0235, MatchaOpcode.FishCaught },
            { 0x0393, MatchaOpcode.StatusEffectList },
            { 0x8125, MatchaOpcode.ClientTrigger },
            { 0x0397, MatchaOpcode.UpdateInventorySlot },
            { 0x01C8, MatchaOpcode.Logout },
        };
        public static Dictionary<ushort, MatchaOpcode> China = new Dictionary<ushort, MatchaOpcode>
        {
            { 0x0175, MatchaOpcode.ActorControl },
            { 0x034E, MatchaOpcode.ActorControlSelf },
            { 0x0304, MatchaOpcode.CEDirector },
            { 0x0285, MatchaOpcode.CompanyAirshipStatus },
            { 0x0267, MatchaOpcode.CompanySubmersibleStatus },
            { 0x008B, MatchaOpcode.ContentFinderNotifyPop },
            { 0x0220, MatchaOpcode.ResumeEventScene32 },
            { 0x015C, MatchaOpcode.EventPlay },
            { 0x0152, MatchaOpcode.EventStart },
            { 0x008A, MatchaOpcode.Examine },
            { 0x031D, MatchaOpcode.FateInfo },
            { 0x00CA, MatchaOpcode.InitZone },
            { 0x023D, MatchaOpcode.InventoryTransaction },
            { 0x02F0, MatchaOpcode.ItemInfo },
            { 0x0163, MatchaOpcode.MarketBoardItemListing },
            { 0x02A8, MatchaOpcode.MarketBoardItemListingCount },
            { 0x03DA, MatchaOpcode.MarketBoardItemListingHistory },
            { 0x80ED, MatchaOpcode.MarketBoardRequestItemListingInfo },
            { 0x012C, MatchaOpcode.NpcSpawn },
            { 0x015F, MatchaOpcode.PlayerSetup },
            { 0x00D1, MatchaOpcode.PlayerSpawn },
            { 0x0150, MatchaOpcode.SubmarineStatusList },
            { 0x00CD, MatchaOpcode.WorldVisitQueue },
            { 0x03B4, MatchaOpcode.EventPlay4 },
            { 0x02E2, MatchaOpcode.SystemLogMessage },
            { 0x0235, MatchaOpcode.FishCaught },
            { 0x0393, MatchaOpcode.StatusEffectList },
            { 0x8125, MatchaOpcode.ClientTrigger },
            { 0x0397, MatchaOpcode.UpdateInventorySlot },
            { 0x01C8, MatchaOpcode.Logout },
        };
    }
}
