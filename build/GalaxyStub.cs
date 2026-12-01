using System;

[assembly: System.Reflection.AssemblyVersion("3.133.7.0")]

namespace Galaxy.Api
{
    public enum LobbyType { Private = 0, FriendsOnly = 1, Public = 2, Invisible = 3 }
    public enum LobbyTopologyType { Invalid = 0, FCM = 1, Star = 2, Connectionless = 3 }
    public enum P2PSendType { Unreliable = 0, UnreliableImmediate = 1, Reliable = 2, ReliableWithBuffering = 3 }
    public enum LobbyCreateResult { Success = 0, Failure = 1 }
    public enum LobbyEnterResult { Success = 0, Failure = 1 }
    public enum LobbyMemberStateChange { Entered = 0, Left = 1, Disconnected = 2, Banned = 3, Closed = 4 }
    public enum ListenerType
    {
        Invalid = 0, Auth = 1, GameJoinRequested = 2, LobbyCreated = 3, LobbyData = 4,
        LobbyDataRetrieve = 5, LobbyEntered = 6, LobbyLeft = 7, LobbyMemberState = 8,
        OperationalStateChange = 9, RichPresence = 10, SpecificUserData = 11
    }

    public class GalaxyID : IEquatable<GalaxyID>
    {
        public enum IDType { Invalid = 0, Steam = 1, Galaxy = 2 }
        private readonly ulong _id;
        public GalaxyID() { _id = 0; }
        public GalaxyID(ulong id) { _id = id; }
        public ulong ToUint64() => _id;
        public ulong GetRealID() => _id;
        public bool IsValid() => _id != 0;
        public static GalaxyID FromRealID(IDType type, ulong realId) => new GalaxyID(realId);
        public static bool operator ==(GalaxyID a, GalaxyID b) => a._id == b._id;
        public static bool operator !=(GalaxyID a, GalaxyID b) => a._id != b._id;
        public bool Equals(GalaxyID other) => _id == other._id;
        public override bool Equals(object obj) => obj is GalaxyID g && g._id == _id;
        public override int GetHashCode() => _id.GetHashCode();
        public override string ToString() => _id.ToString();
    }

    public class InitParams
    {
        public string ClientID { get; }
        public string ClientSecret { get; }
        public string Host { get; }
        public InitParams(string clientId, string clientSecret) { ClientID = clientId; ClientSecret = clientSecret; }
        public InitParams(string clientId, string clientSecret, string host) { ClientID = clientId; ClientSecret = clientSecret; Host = host; }
    }

    public interface IGalaxyListener
    {
        void Dispose();
    }

    public abstract class IAuthListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class IGameJoinRequestedListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class ILobbyCreatedListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class ILobbyDataListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class ILobbyDataRetrieveListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class ILobbyEnteredListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class ILobbyLeftListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public enum LobbyLeaveReason { None = 0, UserLeft = 1, Disconnected = 2, Closed = 3 }
        public virtual void Dispose() { } }
    public abstract class ILobbyMemberStateListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class IOperationalStateChangeListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class IRichPresenceListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }
    public abstract class ISpecificUserDataListener : IGalaxyListener {
        public enum FailureReason { None = 0, Failure = 1 }
        public virtual void Dispose() { } }

    public static class GalaxyTypeAwareListenerAuth { public static ListenerType GetListenerType() => ListenerType.Auth; }
    public static class GalaxyTypeAwareListenerGameJoinRequested { public static ListenerType GetListenerType() => ListenerType.GameJoinRequested; }
    public static class GalaxyTypeAwareListenerLobbyCreated { public static ListenerType GetListenerType() => ListenerType.LobbyCreated; }
    public static class GalaxyTypeAwareListenerLobbyData { public static ListenerType GetListenerType() => ListenerType.LobbyData; }
    public static class GalaxyTypeAwareListenerLobbyDataRetrieve { public static ListenerType GetListenerType() => ListenerType.LobbyDataRetrieve; }
    public static class GalaxyTypeAwareListenerLobbyEntered { public static ListenerType GetListenerType() => ListenerType.LobbyEntered; }
    public static class GalaxyTypeAwareListenerLobbyLeft { public static ListenerType GetListenerType() => ListenerType.LobbyLeft; }
    public static class GalaxyTypeAwareListenerLobbyMemberState { public static ListenerType GetListenerType() => ListenerType.LobbyMemberState; }
    public static class GalaxyTypeAwareListenerOperationalStateChange { public static ListenerType GetListenerType() => ListenerType.OperationalStateChange; }
    public static class GalaxyTypeAwareListenerRichPresence { public static ListenerType GetListenerType() => ListenerType.RichPresence; }
    public static class GalaxyTypeAwareListenerSpecificUserData { public static ListenerType GetListenerType() => ListenerType.SpecificUserData; }

    public interface IUser
    {
        GalaxyID GetGalaxyID();
        void SetUserData(string key, string value);
        string GetUserData(string key, GalaxyID userId);
        bool IsUserDataAvailable(GalaxyID userId);
        void RequestUserData(GalaxyID userId);
        void SignInSteam(byte[] steamAppTicket, uint steamAppTicketSize, string personaName);
        void SignInGalaxy(bool requireOnline);
    }

    public interface IMatchmaking
    {
        string GetLobbyData(GalaxyID lobbyId, string key);
        void LeaveLobby(GalaxyID lobbyId);
        void RequestLobbyData(GalaxyID lobbyId, ILobbyDataRetrieveListener listener);
        void RequestLobbyData(GalaxyID lobbyId);
        GalaxyID GetLobbyOwner(GalaxyID lobbyId);
        GalaxyID GetLobbyMemberByIndex(GalaxyID lobbyId, uint index);
        uint GetNumLobbyMembers(GalaxyID lobbyId);
        void CreateLobby(LobbyType lobbyType, uint maxMembers, bool joinable, LobbyTopologyType lobbyTopologyType);
        void JoinLobby(GalaxyID lobbyId);
        void SetLobbyData(GalaxyID lobbyId, string key, string value);
        void SetLobbyType(GalaxyID lobbyId, LobbyType lobbyType);
    }

    public interface IFriends
    {
        string GetFriendPersonaName(GalaxyID userId);
        uint GetFriendCount();
        GalaxyID GetFriendByIndex(uint index);
        void RequestRichPresence(GalaxyID userId);
        string GetRichPresence(string key, GalaxyID userId);
        void ShowOverlayInviteDialog(string connectionString);
    }

    public interface IStats
    {
        void ResetStatsAndAchievements();
    }

    public interface INetworking
    {
        int GetPingWith(GalaxyID userId);
        bool ReadP2PPacket(byte[] dest, uint destSize, out uint outSize, out GalaxyID outUserId);
        bool SendP2PPacket(GalaxyID userId, byte[] data, uint dataSize, P2PSendType sendType);
    }

    public interface IListenerRegistrar
    {
        void Register(ListenerType listenerType, IGalaxyListener listener);
        void Unregister(ListenerType listenerType, IGalaxyListener listener);
    }

    internal sealed class DummyUser : IUser
    {
        public GalaxyID GetGalaxyID() => new GalaxyID(0);
        public void SetUserData(string key, string value) { }
        public string GetUserData(string key, GalaxyID userId) => "";
        public bool IsUserDataAvailable(GalaxyID userId) => false;
        public void RequestUserData(GalaxyID userId) { }
        public void SignInSteam(byte[] t, uint s, string n) { }
        public void SignInGalaxy(bool requireOnline) { }
    }

    internal sealed class DummyMatchmaking : IMatchmaking
    {
        public string GetLobbyData(GalaxyID lobbyId, string key) => "";
        public void LeaveLobby(GalaxyID lobbyId) { }
        public void RequestLobbyData(GalaxyID lobbyId, ILobbyDataRetrieveListener listener) { }
        public void RequestLobbyData(GalaxyID lobbyId) { }
        public GalaxyID GetLobbyOwner(GalaxyID lobbyId) => new GalaxyID(0);
        public GalaxyID GetLobbyMemberByIndex(GalaxyID lobbyId, uint index) => new GalaxyID(0);
        public uint GetNumLobbyMembers(GalaxyID lobbyId) => 0;
        public void CreateLobby(LobbyType t, uint m, bool j, LobbyTopologyType tt) { }
        public void JoinLobby(GalaxyID lobbyId) { }
        public void SetLobbyData(GalaxyID lobbyId, string key, string value) { }
        public void SetLobbyType(GalaxyID lobbyId, LobbyType t) { }
    }

    internal sealed class DummyFriends : IFriends
    {
        public string GetFriendPersonaName(GalaxyID userId) => "";
        public uint GetFriendCount() => 0;
        public GalaxyID GetFriendByIndex(uint index) => new GalaxyID(0);
        public void RequestRichPresence(GalaxyID userId) { }
        public string GetRichPresence(string key, GalaxyID userId) => "";
        public void ShowOverlayInviteDialog(string cs) { }
    }

    internal sealed class DummyStats : IStats
    {
        public void ResetStatsAndAchievements() { }
    }

    internal sealed class DummyNetworking : INetworking
    {
        public int GetPingWith(GalaxyID userId) => 0;
        public bool ReadP2PPacket(byte[] dest, uint destSize, out uint outSize, out GalaxyID outUserId)
        { outSize = 0; outUserId = new GalaxyID(0); return false; }
        public bool SendP2PPacket(GalaxyID userId, byte[] data, uint dataSize, P2PSendType sendType) => false;
    }

    internal sealed class DummyRegistrar : IListenerRegistrar
    {
        public void Register(ListenerType t, IGalaxyListener l) { }
        public void Unregister(ListenerType t, IGalaxyListener l) { }
    }

    public static class GalaxyInstance
    {
        private static readonly IUser _user = new DummyUser();
        private static readonly IMatchmaking _mm = new DummyMatchmaking();
        private static readonly IFriends _friends = new DummyFriends();
        private static readonly IStats _stats = new DummyStats();
        private static readonly INetworking _net = new DummyNetworking();
        private static readonly IListenerRegistrar _reg = new DummyRegistrar();
        public static void Init(InitParams initParams) { }
        public static void ProcessData() { }
        public static void Shutdown() { }
        public static IUser User() => _user;
        public static IMatchmaking Matchmaking() => _mm;
        public static IFriends Friends() => _friends;
        public static IStats Stats() => _stats;
        public static INetworking Networking() => _net;
        public static IListenerRegistrar ListenerRegistrar() => _reg;
    }
}
