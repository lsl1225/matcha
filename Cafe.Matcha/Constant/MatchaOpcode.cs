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
            { 0x02DF, MatchaOpcode.ActorControl },
            { 0x00A9, MatchaOpcode.ActorControlSelf },
            { 0x026E, MatchaOpcode.CEDirector },
            { 0x014F, MatchaOpcode.CompanyAirshipStatus },
            { 0x0260, MatchaOpcode.CompanySubmersibleStatus },
            { 0x03BF, MatchaOpcode.ContentFinderNotifyPop },
            { 0x03B1, MatchaOpcode.ResumeEventScene32 },
            { 0x020B, MatchaOpcode.EventPlay },
            { 0x039F, MatchaOpcode.EventStart },
            { 0x0289, MatchaOpcode.Examine },
            { 0x0374, MatchaOpcode.FateInfo },
            { 0x00AB, MatchaOpcode.InitZone },
            { 0x033D, MatchaOpcode.InventoryTransaction },
            { 0x03DA, MatchaOpcode.ItemInfo },
            { 0x00B5, MatchaOpcode.MarketBoardItemListing },
            { 0x0265, MatchaOpcode.MarketBoardItemListingCount },
            { 0x01EB, MatchaOpcode.MarketBoardItemListingHistory },
            { 0x83C7, MatchaOpcode.MarketBoardRequestItemListingInfo },
            { 0x0176, MatchaOpcode.NpcSpawn },
            { 0x01AE, MatchaOpcode.PlayerSetup },
            { 0x02FC, MatchaOpcode.PlayerSpawn },
            { 0x00F2, MatchaOpcode.SubmarineStatusList },
            { 0x0356, MatchaOpcode.WorldVisitQueue },
            { 0x0108, MatchaOpcode.EventPlay4 },
            { 0x01DE, MatchaOpcode.SystemLogMessage },
            { 0x0127, MatchaOpcode.FishCaught },
            { 0x015D, MatchaOpcode.StatusEffectList },
            { 0x8235, MatchaOpcode.ClientTrigger },
            { 0x013B, MatchaOpcode.UpdateInventorySlot },
            { 0x00C7, MatchaOpcode.Logout },
        };
        public static Dictionary<ushort, MatchaOpcode> China = new Dictionary<ushort, MatchaOpcode>
        {
            { 0x02DF, MatchaOpcode.ActorControl },
            { 0x00A9, MatchaOpcode.ActorControlSelf },
            { 0x026E, MatchaOpcode.CEDirector },
            { 0x014F, MatchaOpcode.CompanyAirshipStatus },
            { 0x0260, MatchaOpcode.CompanySubmersibleStatus },
            { 0x03BF, MatchaOpcode.ContentFinderNotifyPop },
            { 0x03B1, MatchaOpcode.ResumeEventScene32 },
            { 0x020B, MatchaOpcode.EventPlay },
            { 0x039F, MatchaOpcode.EventStart },
            { 0x0289, MatchaOpcode.Examine },
            { 0x0374, MatchaOpcode.FateInfo },
            { 0x00AB, MatchaOpcode.InitZone },
            { 0x033D, MatchaOpcode.InventoryTransaction },
            { 0x03DA, MatchaOpcode.ItemInfo },
            { 0x00B5, MatchaOpcode.MarketBoardItemListing },
            { 0x0265, MatchaOpcode.MarketBoardItemListingCount },
            { 0x01EB, MatchaOpcode.MarketBoardItemListingHistory },
            { 0x83C7, MatchaOpcode.MarketBoardRequestItemListingInfo },
            { 0x0176, MatchaOpcode.NpcSpawn },
            { 0x01AE, MatchaOpcode.PlayerSetup },
            { 0x02FC, MatchaOpcode.PlayerSpawn },
            { 0x00F2, MatchaOpcode.SubmarineStatusList },
            { 0x0356, MatchaOpcode.WorldVisitQueue },
            { 0x0108, MatchaOpcode.EventPlay4 },
            { 0x01DE, MatchaOpcode.SystemLogMessage },
            { 0x0127, MatchaOpcode.FishCaught },
            { 0x015D, MatchaOpcode.StatusEffectList },
            { 0x8235, MatchaOpcode.ClientTrigger },
            { 0x013B, MatchaOpcode.UpdateInventorySlot },
            { 0x00C7, MatchaOpcode.Logout },
        };
    }
}
