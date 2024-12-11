using Unity.Sync.Relay.Transport;
using Unity.UOS.Common;
using Unity.UOS.Networking;

namespace Unity.Sync.Relay
{
    public class RelaySettings
    {
        // 环境变量
        public static string WebsocketProxy = Endpoints.WebsocketSecureEndpoint.ToString().Remove(Endpoints.WebsocketSecureEndpoint.ToString().Length - 1);
        public static string UosAppId = Settings.AppID;
        public static string UosAppSecret = Settings.AppSecret;

        public static string RoomProfileUUID = "";
#if MIRROR
        public static RelayTransportType TransportType = RelayTransportType.KCP;
#else
        public static RelayTransportType TransportType = RelayTransportType.UTP;
#endif
        public static bool DebugMode = false;
        public static int UtpQueueCapacity = 64;
    }
}