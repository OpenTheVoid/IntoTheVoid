// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.RoomManagerDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using CODEROR.Scripts.Battle.Multiplayer.Input;
using GameFramework;
using Google.Protobuf;
using MEC;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Movement;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UnityEngine;



#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class RoomManagerDemo : Singleton<RoomManagerDemo>
{
  public NetworkedUnitManager _networkedUnitManager;
  private const int NetworkedIdMultiplier = 10;
  public int myNetworkedId;
  public Dictionary<int, PlayerTeam> playerTeams;
  private RoomManagerDemo.SyncMode syncMode = RoomManagerDemo.SyncMode.Town;
  private bool _lastMultiplayerState;
  public S_GameStateChange.Types.GameState RoomGameState;
  public static bool SinglePlayerTestMode = false;
  private bool entered;
  private Dictionary<int, Vector3> _cityPos = new Dictionary<int, Vector3>(4);
  private Vector3 _firstPos = Vector3.zero;
  private MultiplayerRoom multiplayerRoom;
  private MultiplayerBattleRoom multiplayerBattleRoom;
  private static bool allowSendBattleMsg = false;
  private List<int> alertLevelBuffMods = new List<int>();
  public List<int> alertLevelMods = new List<int>();
  public CancellationTokenSource cts = new CancellationTokenSource();
  private static List<SubPlayerAction> frameMsgBuf = new List<SubPlayerAction>();
  private static Dictionary<int, int> damageBufferDic = new Dictionary<int, int>();
  private static Dictionary<int, int> damageAttackerBufferDic = new Dictionary<int, int>();
  private static Dictionary<int, List<C_AddOrRemoveBuff>> buffBufferDic = new Dictionary<int, List<C_AddOrRemoveBuff>>();
  private static CS_DamageBatch cs_damageBatch = new CS_DamageBatch();
  public static int a = 100;
  public static int damageTicker = 0;
  private Dictionary<int, PetUnit> _cityPetUnits;
  public Dictionary<PetUnit, PetItemData> petUnitToPetItemData = new Dictionary<PetUnit, PetItemData>();
  private bool dontLeaveRoom;
  private bool _isStopSkill;
  private bool _hasEndlessContinue;
  private bool _socketStop;
  public static TownMultiplayerLodManager townMultiplayerLodManager;
  private TownMultiplayerShowManager _townMultiplayerShowManager;
  private static readonly Dictionary<System.Type, RoomManagerDemo.PlayerActionMsgId> ActionMsgIdDic = new Dictionary<System.Type, RoomManagerDemo.PlayerActionMsgId>()
  {
    {
      typeof (SubPlayerActionFuck),
      RoomManagerDemo.PlayerActionMsgId.SubPlayerActionFuck
    },
    {
      typeof (CS_InputData),
      RoomManagerDemo.PlayerActionMsgId.CS_InputData
    },
    {
      typeof (S_EntityCreate),
      RoomManagerDemo.PlayerActionMsgId.S_EntityCreate
    },
    {
      typeof (S_EntityStatus),
      RoomManagerDemo.PlayerActionMsgId.S_EntityStatus
    },
    {
      typeof (CS_RandomSkill),
      RoomManagerDemo.PlayerActionMsgId.CS_RandomSkill
    },
    {
      typeof (CS_BtActionChange),
      RoomManagerDemo.PlayerActionMsgId.CS_BtActionChange
    },
    {
      typeof (CS_MonsterMove),
      RoomManagerDemo.PlayerActionMsgId.CS_MonsterMove
    },
    {
      typeof (CS_QuestMonitorEvent),
      RoomManagerDemo.PlayerActionMsgId.CS_QuestMonitorEvent
    },
    {
      typeof (S_InteractiveUnitBind),
      RoomManagerDemo.PlayerActionMsgId.S_InteractiveUnitBind
    },
    {
      typeof (S_CreateDrop),
      RoomManagerDemo.PlayerActionMsgId.S_CreateDrop
    },
    {
      typeof (S_GameStateChange),
      RoomManagerDemo.PlayerActionMsgId.S_GameStateChange
    },
    {
      typeof (S_EntityDestroy),
      RoomManagerDemo.PlayerActionMsgId.S_EntityDestroy
    },
    {
      typeof (S_AddOrRemoveBuff),
      RoomManagerDemo.PlayerActionMsgId.S_AddOrRemoveBuff
    },
    {
      typeof (S_SettleStatus),
      RoomManagerDemo.PlayerActionMsgId.S_SettleStatus
    },
    {
      typeof (CS_BtSharedVar),
      RoomManagerDemo.PlayerActionMsgId.CS_BtSharedVar
    },
    {
      typeof (S_AiHostChange),
      RoomManagerDemo.PlayerActionMsgId.S_AiHostChange
    },
    {
      typeof (S_EndlessNextQuest),
      RoomManagerDemo.PlayerActionMsgId.S_EndlessNextQuest
    },
    {
      typeof (S_InteractionTaskStayTimeEvent),
      RoomManagerDemo.PlayerActionMsgId.S_InteractionTaskStayTimeEvent
    },
    {
      typeof (C_CreateWoodenMonster),
      RoomManagerDemo.PlayerActionMsgId.C_CreateWoodenMonster
    },
    {
      typeof (CS_Damage),
      RoomManagerDemo.PlayerActionMsgId.CS_Damage
    },
    {
      typeof (C_GM),
      RoomManagerDemo.PlayerActionMsgId.C_GM
    },
    {
      typeof (C_PickDrop),
      RoomManagerDemo.PlayerActionMsgId.C_PickDrop
    },
    {
      typeof (C_PlayerCommand),
      RoomManagerDemo.PlayerActionMsgId.C_PlayerCommand
    },
    {
      typeof (C_ReportAttr),
      RoomManagerDemo.PlayerActionMsgId.C_ReportAttr
    },
    {
      typeof (C_Interact),
      RoomManagerDemo.PlayerActionMsgId.C_Interact
    },
    {
      typeof (CS_EndlessChoose),
      RoomManagerDemo.PlayerActionMsgId.CS_EndlessChoose
    },
    {
      typeof (S_CharCamp),
      RoomManagerDemo.PlayerActionMsgId.S_CharCamp
    },
    {
      typeof (S_PlayerLeave),
      RoomManagerDemo.PlayerActionMsgId.S_PlayerLeave
    },
    {
      typeof (S_EndlessWillLeave),
      RoomManagerDemo.PlayerActionMsgId.S_EndlessWillLeave
    },
    {
      typeof (CS_ReportModBuffAndSkillLv),
      RoomManagerDemo.PlayerActionMsgId.CS_ReportModBuffAndSkillLv
    },
    {
      typeof (CS_BeAttachPointDamage),
      RoomManagerDemo.PlayerActionMsgId.CS_BeAttachPointDamage
    },
    {
      typeof (CS_Resurrection),
      RoomManagerDemo.PlayerActionMsgId.CS_Resurrection
    },
    {
      typeof (S_PlayerDead),
      RoomManagerDemo.PlayerActionMsgId.S_PlayerDead
    },
    {
      typeof (CS_FalterEvent),
      RoomManagerDemo.PlayerActionMsgId.CS_FalterEvent
    },
    {
      typeof (CS_CreateAlliedEntity),
      RoomManagerDemo.PlayerActionMsgId.CS_CreateAlliedEntity
    },
    {
      typeof (S_OpenQuest),
      RoomManagerDemo.PlayerActionMsgId.S_OpenQuest
    },
    {
      typeof (S_TagThresholdEvent),
      RoomManagerDemo.PlayerActionMsgId.S_TagThresholdEvent
    },
    {
      typeof (CS_CreateTower),
      RoomManagerDemo.PlayerActionMsgId.CS_CreateTower
    },
    {
      typeof (S_InteractionTaskDiggingEvent),
      RoomManagerDemo.PlayerActionMsgId.S_InteractionTaskDiggingEvent
    },
    {
      typeof (S_CharEnterNotify),
      RoomManagerDemo.PlayerActionMsgId.S_CharEnterNotify
    },
    {
      typeof (S_DropShow),
      RoomManagerDemo.PlayerActionMsgId.S_DropShow
    },
    {
      typeof (CS_HitFlyNotify),
      RoomManagerDemo.PlayerActionMsgId.CS_HitFlyNotify
    },
    {
      typeof (CS_ShieldDataSync),
      RoomManagerDemo.PlayerActionMsgId.CS_ShieldDataSync
    },
    {
      typeof (CS_CreateEnemyByEnemy),
      RoomManagerDemo.PlayerActionMsgId.CS_CreateEnemyByEnemy
    },
    {
      typeof (CS_DamageBatch),
      RoomManagerDemo.PlayerActionMsgId.CS_DamageBatch
    },
    {
      typeof (S_EnemyRemove),
      RoomManagerDemo.PlayerActionMsgId.S_EnemyRemove
    },
    {
      typeof (S_QuestTagSync),
      RoomManagerDemo.PlayerActionMsgId.S_QuestTagSync
    },
    {
      typeof (S_NotifyEntityEvent),
      RoomManagerDemo.PlayerActionMsgId.S_NotifyEntityEvent
    },
    {
      typeof (C_WheelCreateInteractive),
      RoomManagerDemo.PlayerActionMsgId.C_WheelCreateInteractive
    },
    {
      typeof (CS_Settle),
      RoomManagerDemo.PlayerActionMsgId.CS_Settle
    },
    {
      typeof (C_AddOrRemoveBuff),
      RoomManagerDemo.PlayerActionMsgId.C_AddOrRemoveBuff
    },
    {
      typeof (S_AsyncSettleNotify),
      RoomManagerDemo.PlayerActionMsgId.S_AsyncSettleNotify
    },
    {
      typeof (CS_SwitchChara),
      RoomManagerDemo.PlayerActionMsgId.CS_SwitchChara
    },
    {
      typeof (S_CharaDead),
      RoomManagerDemo.PlayerActionMsgId.S_CharaDead
    },
    {
      typeof (CS_HitFlyAdsorbedNotify),
      RoomManagerDemo.PlayerActionMsgId.CS_HitFlyAdsorbedNotify
    },
    {
      typeof (S_ExpRateNotify),
      RoomManagerDemo.PlayerActionMsgId.S_ExpRateNotify
    },
    {
      typeof (S_PickUpDrop),
      RoomManagerDemo.PlayerActionMsgId.S_PickUpDrop
    },
    {
      typeof (S_EnemyGroupThreatBox),
      RoomManagerDemo.PlayerActionMsgId.S_EnemyGroupThreatBox
    },
    {
      typeof (S_GameStart),
      RoomManagerDemo.PlayerActionMsgId.S_GameStart
    },
    {
      typeof (C_LoadingProgress),
      RoomManagerDemo.PlayerActionMsgId.C_LoadingProgress
    },
    {
      typeof (C_SettleDataReq),
      RoomManagerDemo.PlayerActionMsgId.C_SettleDataReq
    },
    {
      typeof (S_UnitDead),
      RoomManagerDemo.PlayerActionMsgId.S_UnitDead
    }
  };
  private static HashSet<int> AiOnThisMachine = new HashSet<int>();
  private HashSet<EntityUnit> _interactEventFromSvr = new HashSet<EntityUnit>();
  private List<RORMultiplayerEnemyGroupSpawner> multiplayerEnemyThreatBoxes = new List<RORMultiplayerEnemyGroupSpawner>();
  private Dictionary<int, int> LastAttackerRecord = new Dictionary<int, int>();
  private Dictionary<int, int> InteractionTaskStayTimeEventType = new Dictionary<int, int>();
  private Dictionary<int, int> CharaCampMapField;
  private bool ignoreFrameUpdateMsg;
  private readonly Dictionary<BeUnit, BeUnitCamp> campCache = new Dictionary<BeUnit, BeUnitCamp>();
  private Dictionary<System.Type, Action<IMessage>> ActionMsgDic = new Dictionary<System.Type, Action<IMessage>>();

  public static int ComposeNetworkedId(int uid, RoomManagerDemo.NetworkedIdSuffix suffix)
  {
    return (int) (uid * 10 + suffix);
  }

  public static int GetPlayerIdByCharaNetworkedId(int charaNetId) => charaNetId / 10;

  public int GetPlayerIdByCharacterUnit(CharacterUnit a)
  {
    return RoomManagerDemo.GetPlayerIdByCharaNetworkedId(Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) a));
  }

  public static int GetPrimaryCharacterNetId(int uid)
  {
    return RoomManagerDemo.ComposeNetworkedId(uid, RoomManagerDemo.NetworkedIdSuffix.PrimaryCharacter);
  }

  public static int GetSecondaryCharacterNetId(int uid)
  {
    return RoomManagerDemo.ComposeNetworkedId(uid, RoomManagerDemo.NetworkedIdSuffix.SecondaryCharacter);
  }

  public static int GetMechaCharacterNetId(int uid)
  {
    return RoomManagerDemo.ComposeNetworkedId(uid, RoomManagerDemo.NetworkedIdSuffix.MechaCharacter);
  }

  public static int GetPetNetId(int uid)
  {
    return RoomManagerDemo.ComposeNetworkedId(uid, RoomManagerDemo.NetworkedIdSuffix.Pet);
  }

  public static int GetTempNetId(int uid)
  {
    return RoomManagerDemo.ComposeNetworkedId(uid, RoomManagerDemo.NetworkedIdSuffix.Temp);
  }

  public static bool IsNetworkedIdOf(
    int candidate,
    int uid,
    RoomManagerDemo.NetworkedIdSuffix suffix)
  {
    return candidate == RoomManagerDemo.ComposeNetworkedId(uid, suffix);
  }

  public bool isInMultiplayerBattle
  {
    get
    {
      bool multiplayerBattle = RoomManagerDemo.IsInRoom && Singleton<RoomManagerDemo>.instance.syncMode == RoomManagerDemo.SyncMode.Battle;
      if (multiplayerBattle != this._lastMultiplayerState)
      {
        this._lastMultiplayerState = multiplayerBattle;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("OnMultiplayerStateChanged", multiplayerBattle);
      }
      return multiplayerBattle;
    }
  }

  public bool IsInTown
  {
    get
    {
      return RoomManagerDemo.IsInRoom && Singleton<RoomManagerDemo>.instance.syncMode == RoomManagerDemo.SyncMode.Town;
    }
  }

  public bool isInMultiplayer => this.isInMultiplayerBattle || this.IsInTown;

  public static bool IsProcedureBattleLoadOk
  {
    get
    {
      return RoomManagerDemo.IsInMultiplayerGameOrWaiting() && Singleton<RoomManagerDemo>.instance.RoomGameState == S_GameStateChange.Types.GameState.Start;
    }
  }

  public MultiplayerRoomStateMachine StateMachine { get; private set; }

  public float PastTime { set; get; }

  public override void Init()
  {
    base.Init();
    this.StateMachine = new MultiplayerRoomStateMachine();
    this.StateMachine.OnStateChanged += new Action<MultiplayerRoomState>(this.OnStateChanged);
    this.StateMachine.OnRoomEntered += new Action<string>(this.OnRoomEntered);
    this.StateMachine.OnRoomLeft += new Action(this.OnRoomLeft);
    this.StateMachine.OnPlayerCreated += new Action<int>(this.OnPlayerCreated);
    this.StateMachine.OnPlayerDeleted += new Action<int>(this.OnPlayerDeleted);
    NetworkManager.AddNetworkStateEvent(new InputEventHandle<InputNetworkConnectStatusEvent>(this.OnNetworkConnectStatus));
  }

  public bool IsNetIdMine(string id)
  {
    int result;
    return int.TryParse(id, out result) && this.IsNetIdMine(result);
  }

  public bool IsNetIdMine(int id)
  {
    return id == this.myNetworkedId || RoomManagerDemo.IsNetworkedIdOf(id, this.myNetworkedId, RoomManagerDemo.NetworkedIdSuffix.PrimaryCharacter) || RoomManagerDemo.IsNetworkedIdOf(id, this.myNetworkedId, RoomManagerDemo.NetworkedIdSuffix.SecondaryCharacter) || RoomManagerDemo.IsNetworkedIdOf(id, this.myNetworkedId, RoomManagerDemo.NetworkedIdSuffix.MechaCharacter);
  }

  private void OnNetworkConnectStatus(InputNetworkConnectStatusEvent msg)
  {
    if (!this.isInMultiplayerBattle || (NetworkManager.curNetworkState & NetworkState.NetBreaked) == (NetworkState) 0)
      return;
    LuaCSharpBridgeUtil.ShowTips("您已掉线", true, TipType.Tips, new Action(LuaCSharpBridgeUtil.LeaveCityToMainCity), new Action(LuaCSharpBridgeUtil.LeaveCityToMainCity));
  }

  private void OnStateChanged(MultiplayerRoomState newState)
  {
  }

  private void OnRoomEntered(string roomId)
  {
    this.PastTime = 0.0f;
    MultiplayerDamageReporter.Open();
    VirtualInputManager.first20Frame = 20;
  }

  private void OnRoomLeft()
  {
    this._networkedUnitManager.ClearUnits();
    RoomManagerDemo.townMultiplayerLodManager?.OnDestroy();
    this._townMultiplayerShowManager?.OnDestroy();
    MultiplayerDamageReporter.Close();
  }

  private void OnPlayerCreated(int networkedId)
  {
  }

  private void OnPlayerDeleted(int networkedId)
  {
    PlayerUnit p;
    if (!this._networkedUnitManager.TryRmPlayerUnit(networkedId, out p))
      return;
    RoomManagerDemo.townMultiplayerLodManager?.UnRegisterObj(p);
    p.OnDestroy();
  }

  public void OnEnter()
  {
    if (this.entered)
      return;
    this.entered = true;
    RoomManagerDemo.allowSendBattleMsg = false;
    RoomManagerDemo.damageBufferDic.Clear();
    RoomManagerDemo.damageAttackerBufferDic.Clear();
    RoomManagerDemo.buffBufferDic.Clear();
    RoomManagerDemo.frameMsgBuf.Clear();
    this.playerTeams = new Dictionary<int, PlayerTeam>();
    this.dontLeaveRoom = false;
    this.ignoreFrameUpdateMsg = false;
    this._networkedUnitManager = new NetworkedUnitManager();
    this.myNetworkedId = int.Parse(Singleton<CharacterManager>.instance.accountData.uid);
    RoomManagerDemo.AiOnThisMachine = new HashSet<int>();
    this.RegisterEvent();
    MonoEventManager.s_OnApplicationUpdate += new ApplicationVoidCallback(this.Update);
    MonoEventManager.s_OnApplicationFixedUpdate += new ApplicationVoidCallback(this.FixedUpdate);
  }

  private void FixedUpdate()
  {
    if (!RoomManagerDemo.IsInRoom && !Singleton<RoomManagerDemo>.instance.StateMachine.IsWaitingToJoin)
      return;
    this.multiplayerRoom?.FixedUpdate();
    this._networkedUnitManager?.OnUpdate();
    foreach (KeyValuePair<int, PlayerTeam> playerTeam in this.playerTeams)
      playerTeam.Value.FixedUpdate();
    RoomManagerDemo.RealSendPlayerAction();
  }

  private void Update()
  {
    if (!RoomManagerDemo.IsInRoom)
      return;
    this.PastTime += Time.deltaTime;
    if (this._networkedUnitManager.Count == 0)
      return;
    this.RefreshSocketDelay();
    VirtualInputManager.Update();
    Singleton<NetworkedBehaviorTreeManager>.instance.Update();
    if (!this.IsInTown)
      return;
    RoomManagerDemo.townMultiplayerLodManager?.Update();
    this._townMultiplayerShowManager?.Update();
  }

  public override void UnInit() => base.UnInit();

  protected override void OnExit()
  {
    if (!this.entered)
      return;
    this.entered = false;
    this.QuitRoomMsg();
    NetworkManager.RmvNetworkStateEvent(new InputEventHandle<InputNetworkConnectStatusEvent>(this.OnNetworkConnectStatus));
    MonoEventManager.s_OnApplicationUpdate -= new ApplicationVoidCallback(this.Update);
    MonoEventManager.s_OnApplicationFixedUpdate -= new ApplicationVoidCallback(this.FixedUpdate);
    this.UnRegisterEvent();
  }

  public static bool IsInMultiplayerGameOrWaiting()
  {
    return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || Singleton<RoomManagerDemo>.instance.StateMachine.IsWaitingToJoin;
  }

  public static string roomId => Singleton<RoomManagerDemo>.instance.StateMachine.RoomId;

  public static bool IsInRoom => Singleton<RoomManagerDemo>.instance.StateMachine.IsInRoom;

  public static void DelaySendDamage(int netId, int damage, int attacker = 0)
  {
    int num;
    RoomManagerDemo.damageBufferDic[netId] = !RoomManagerDemo.damageBufferDic.TryGetValue(netId, out num) ? damage : num + damage;
    RoomManagerDemo.damageAttackerBufferDic[netId] = attacker;
  }

  public static void DelaySendBuff(
    int netId,
    int buffId,
    bool isAdd,
    int layer,
    int creatorNetId)
  {
    if (!RoomManagerDemo.buffBufferDic.ContainsKey(netId))
      RoomManagerDemo.buffBufferDic[netId] = new List<C_AddOrRemoveBuff>();
    RoomManagerDemo.buffBufferDic[netId].Add(new C_AddOrRemoveBuff()
    {
      NetworkedId = netId,
      BuffId = buffId,
      Type = isAdd ? 1 : 0,
      Layer = layer,
      CreatorNetId = creatorNetId
    });
  }

  public static void SendActionSubMsg<T>(T msg) where T : IMessage
  {
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !RoomManagerDemo.IsInRoom && !Singleton<RoomManagerDemo>.instance.StateMachine.IsWaitingToJoin)
      return;
    byte msgId = RoomManagerDemo.GetMsgId(msg.GetType());
    ByteString byteString = MessageExtensions.ToByteString((IMessage) msg);
    byte[] numArray = new byte[1]{ msgId };
    SubPlayerAction subPlayerAction = new SubPlayerAction()
    {
      MsgHead = ByteString.CopyFrom(numArray),
      MsgBody = byteString
    };
    RoomManagerDemo.frameMsgBuf.Add(subPlayerAction);
  }

  private static void AddAllDamageMsg()
  {
    CS_DamageBatch csDamageBatch = RoomManagerDemo.cs_damageBatch;
    if (RoomManagerDemo.FillDamageBatch(csDamageBatch))
    {
      byte msgId = RoomManagerDemo.GetMsgId(csDamageBatch.GetType());
      ByteString byteString = MessageExtensions.ToByteString((IMessage) csDamageBatch);
      byte[] numArray = new byte[1]{ msgId };
      SubPlayerAction subPlayerAction = new SubPlayerAction()
      {
        MsgHead = ByteString.CopyFrom(numArray),
        MsgBody = byteString
      };
      RoomManagerDemo.frameMsgBuf.Add(subPlayerAction);
    }
    RoomManagerDemo.damageBufferDic.Clear();
    RoomManagerDemo.damageAttackerBufferDic.Clear();
  }

  private static bool FillDamageBatch(CS_DamageBatch msg)
  {
    msg.Nid.Clear();
    msg.Damage.Clear();
    msg.Attacker.Clear();
    bool flag = false;
    foreach (KeyValuePair<int, int> keyValuePair in RoomManagerDemo.damageBufferDic)
    {
      if (keyValuePair.Value != 0)
      {
        flag = true;
        msg.Nid.Add(keyValuePair.Key);
        msg.Damage.Add(keyValuePair.Value);
        int num;
        msg.Attacker.Add(RoomManagerDemo.damageAttackerBufferDic.TryGetValue(keyValuePair.Key, out num) ? num : 0);
      }
    }
    return flag;
  }

  private static void AddAllBuffMsg()
  {
    foreach (KeyValuePair<int, List<C_AddOrRemoveBuff>> keyValuePair1 in RoomManagerDemo.buffBufferDic)
    {
      int key1 = keyValuePair1.Key;
      List<C_AddOrRemoveBuff> cAddOrRemoveBuffList = keyValuePair1.Value;
      Dictionary<long, int> dictionary = new Dictionary<long, int>();
      foreach (C_AddOrRemoveBuff cAddOrRemoveBuff in cAddOrRemoveBuffList)
      {
        long key2 = (long) cAddOrRemoveBuff.BuffId << 32 /*0x20*/ | (long) (uint) cAddOrRemoveBuff.CreatorNetId;
        int num = cAddOrRemoveBuff.Type == 1 ? cAddOrRemoveBuff.Layer : -cAddOrRemoveBuff.Layer;
        if (dictionary.ContainsKey(key2))
          dictionary[key2] += num;
        else
          dictionary[key2] = num;
      }
      foreach (KeyValuePair<long, int> keyValuePair2 in dictionary)
      {
        int num1 = keyValuePair2.Value;
        if (num1 != 0)
        {
          int num2 = (int) (keyValuePair2.Key >> 32 /*0x20*/);
          int num3 = (int) (keyValuePair2.Key & (long) uint.MaxValue);
          C_AddOrRemoveBuff cAddOrRemoveBuff = new C_AddOrRemoveBuff();
          cAddOrRemoveBuff.NetworkedId = key1;
          cAddOrRemoveBuff.BuffId = num2;
          cAddOrRemoveBuff.Type = num1 > 0 ? 1 : 0;
          cAddOrRemoveBuff.Layer = Math.Abs(num1);
          cAddOrRemoveBuff.CreatorNetId = num3;
          byte msgId = RoomManagerDemo.GetMsgId(cAddOrRemoveBuff.GetType());
          ByteString byteString = MessageExtensions.ToByteString((IMessage) cAddOrRemoveBuff);
          byte[] numArray = new byte[1]{ msgId };
          SubPlayerAction subPlayerAction = new SubPlayerAction()
          {
            MsgHead = ByteString.CopyFrom(numArray),
            MsgBody = byteString
          };
          RoomManagerDemo.frameMsgBuf.Add(subPlayerAction);
        }
      }
    }
    RoomManagerDemo.buffBufferDic.Clear();
  }

  public static bool IsAiOnThisMachine(int networkedId)
  {
    BeUnit unit = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetUnit(networkedId);
    return unit != null && RoomManagerDemo.IsAiOnThisMachine(unit);
  }

  public static bool IsAiOnThisMachine(BeUnit unit)
  {
    switch (unit)
    {
      case PetUnit _:
        return true;
      case AlliedUnit _:
        return true;
      default:
        int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(unit);
        return RoomManagerDemo.AiOnThisMachine.Contains(networkedId);
    }
  }

  public static void SendMultiplayerWaitingMsg<T>(T msg) where T : IMessage
  {
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    byte msgId = RoomManagerDemo.GetMsgId(msg.GetType());
    ByteString byteString = MessageExtensions.ToByteString((IMessage) msg);
    byte[] numArray = new byte[1]{ msgId };
    SubPlayerAction subPlayerAction = new SubPlayerAction()
    {
      MsgHead = ByteString.CopyFrom(numArray),
      MsgBody = byteString
    };
    RoomManagerDemo.frameMsgBuf.Add(subPlayerAction);
  }

  private static void RealSendPlayerAction()
  {
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !RoomManagerDemo.allowSendBattleMsg)
      return;
    ++RoomManagerDemo.damageTicker;
    if (RoomManagerDemo.damageTicker >= 25)
    {
      RoomManagerDemo.AddAllDamageMsg();
      RoomManagerDemo.damageTicker = 0;
      RoomManagerDemo.AddAllBuffMsg();
    }
    if (RoomManagerDemo.frameMsgBuf.Count == 0)
      return;
    PlayerAction playerAction = new PlayerAction();
    playerAction.RoomId = RoomManagerDemo.roomId;
    playerAction.ActionTimestamp = (long) RoomManagerDemo.a++;
    playerAction.Foobar.AddRange((IEnumerable<SubPlayerAction>) RoomManagerDemo.frameMsgBuf);
    RoomManagerDemo.frameMsgBuf.Clear();
    NetworkManager.SendProtoMessage((IMessage) playerAction);
  }

  public static void SendSharedVar(int networkedEntityId, string name, object value)
  {
    if (value == null)
      return;
    System.Type type = value.GetType();
    num3 = 0;
    flag = false;
    num4 = 0.0f;
    float num1 = 0.0f;
    float num2 = 0.0f;
    string str = "";
    if (type == typeof (GameObject))
      num3 = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(value as GameObject);
    else if (type == typeof (Transform))
    {
      num3 = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId((value as Transform).gameObject);
    }
    else
    {
      switch (value)
      {
        case BeUnit a:
          num3 = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(a);
          break;
        case Vector3 vector3:
          num4 = vector3.x;
          num1 = vector3.y;
          num2 = vector3.z;
          break;
        case int num3:
        case bool flag:
        case float num4:
          break;
        case string _:
          str = (string) value;
          break;
        case SharedPBeUnit _:
          num3 = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId((value as SharedPBeUnit).Value);
          break;
        default:
          LogManager.LogError("kkkkkkkkk SharedVarTypeDic not found type:" + type?.ToString());
          str = GameFramework.Utility.Json.ToJson(value);
          break;
      }
    }
    RoomManagerDemo.SharedVarType sharedVarType = RoomManagerDemo.GetSharedVarType(value);
    BtSharedVar btSharedVar = new BtSharedVar()
    {
      NetworkedId = networkedEntityId,
      Name = name,
      Type = (int) sharedVarType,
      IntValue = num3,
      StringValue = str,
      V3X = num4,
      V3Y = num1,
      V3Z = num2,
      BoolValue = flag
    };
    RoomManagerDemo.SendActionSubMsg<CS_BtSharedVar>(new CS_BtSharedVar()
    {
      Var = btSharedVar
    });
  }

  public static void SendCreateRoomReq()
  {
    NetworkManager.SendProtoMessage((IMessage) new CreateSceneRoomRequest());
  }

  public static void SendLeaveRoomReq()
  {
    NetworkManager.SendProtoMessage((IMessage) new LeaveSceneRoomRequest());
  }

  public static void SendJoinRoomReq()
  {
    NetworkManager.SendProtoMessage((IMessage) new JoinSceneRoomRequest()
    {
      SceneRoomID = "test"
    });
  }

  public static void SendJoinRoomReq(string id)
  {
    NetworkManager.SendProtoMessage((IMessage) new JoinSceneRoomRequest()
    {
      SceneRoomID = id
    });
  }

  public static void SendSceneMoveReq(Vector3 topos)
  {
    NetworkManager.SendProtoMessage((IMessage) new SceneMoveRequest()
    {
      SceneRoomID = RoomManagerDemo.roomId,
      X = topos.x,
      Y = topos.y,
      Z = topos.z
    });
  }

  public static void SendEnterSceneRoomRequest(SceneRoomType type)
  {
    EnterSceneRoomRequest sceneRoomRequest = new EnterSceneRoomRequest();
    sceneRoomRequest.Type = type;
    if (Singleton<LevelManager>.instance.levelSht != null)
      sceneRoomRequest.ID = Singleton<LevelManager>.instance.levelSht.ID.ToString();
    NetworkManager.SendProtoMessage((IMessage) sceneRoomRequest);
  }

  public static void SendSceneInteractiveChangeRequest(RoomInteractiveStatus status)
  {
    NetworkManager.SendProtoMessage((IMessage) new SceneInteractiveChangeRequest()
    {
      Status = status,
      SceneRoomID = RoomManagerDemo.roomId
    });
  }

  private void SendExitRoom()
  {
    if (!this.isInMultiplayerBattle || this.CharaCampMapField == null || this.CharaCampMapField.Count <= 1)
      return;
    NetworkManager.SendProtoMessage((IMessage) new OperateTeamRequest()
    {
      Type = TeamOperateType.ExitTeam
    });
  }

  public static PlayerUnit CreatePlayer(
    int networkedId,
    int characterId,
    ItemData itemData,
    Vector3 bornPos,
    Quaternion quaternion)
  {
    PlayerUnit playerUnit = Singleton<PlayerManager>.GetInstance().CreatePlayerUnit<PlayerUnit>(networkedId, characterId, bornPos, quaternion);
    Singleton<LevelManager>.instance.AddOtherPlayerData((BeUnit) playerUnit, itemData);
    Singleton<PlayerManager>.GetInstance().ShowPrefab(characterId, SkillIndex.Null, playerUnit);
    return playerUnit;
  }

  public int GetNetworkedId(BeUnit a) => this._networkedUnitManager.GetNetworkedId(a);

  public int GetNetworkedId(GameObject obj) => this._networkedUnitManager.GetNetworkedId(obj);

  public BeUnit GetUnit(int id) => this._networkedUnitManager.GetUnit(id);

  public void UnRegisterEvent()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.JoinSceneRoomResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.CreateSceneRoomResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.LeaveSceneRoomResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.LeaveSceneRoomPush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.SceneRoomStatusPush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.StatusResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.FrameUpdate);
    GlobalEvent.RemoveEvent((Enum) NetRspType.EnterSceneRoomResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.SceneRoomPlayerStatusPush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.SceneInteractiveStatusAllPush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.SceneInteractiveStatusChangePush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.ScenePlayerActionPush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.SceneCreateGameRoomPush, new EventHandle(this.OnSceneCreateGameRoomPush));
    this.UnRegisterActionMsg();
  }

  private void RegisterEvent()
  {
    this.RegisterActionMsg();
    GlobalEvent.AddEvent((Enum) NetRspType.JoinSceneRoomResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is JoinSceneRoomResponse sceneRoomResponse2))
        return;
      this.EnterRoomMsg(sceneRoomResponse2.SceneRoomID);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.CreateSceneRoomResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is CreateSceneRoomResponse sceneRoomResponse4))
        return;
      this.EnterRoomMsg(sceneRoomResponse4.SceneRoomID);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.LeaveSceneRoomResponse, (EventHandle) (resp => this.QuitRoomMsg()));
    GlobalEvent.AddEvent((Enum) NetRspType.LeaveSceneRoomPush, (EventHandle) (resp => this.QuitRoomMsg()));
    GlobalEvent.AddEvent((Enum) NetRspType.SceneRoomStatusPush, (EventHandle) (resp =>
    {
      if (!(resp[0] is SceneRoomStatusPush sceneRoomStatusPush2))
        return;
      this.EnterRoomMsg(sceneRoomStatusPush2.SceneRoomID);
      if (!RoomManagerDemo.IsInRoom)
        return;
      if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      {
        foreach (SceneRoomPlayerStatus player in sceneRoomStatusPush2.Players)
        {
          if (player != null && !(player.UID == ""))
          {
            int num = int.Parse(player.UID);
            if (!this.IsNetIdMine(num))
            {
              PlayerTeam battlePlayerTeam = this.CreateBattlePlayerTeam(num);
              this.playerTeams[num] = battlePlayerTeam;
              List<PlayerUnit> battlePlayer = this.CreateBattlePlayer(player, num);
              battlePlayerTeam.SetChara(battlePlayer);
              this.CreateBattlePet(num, player.Pet);
            }
          }
        }
        this.PreparationGame();
      }
      else
      {
        foreach (SceneRoomPlayerStatus player in sceneRoomStatusPush2.Players)
        {
          if (player != null && !(player.UID == ""))
          {
            int num = int.Parse(player.UID);
            if (!this.IsNetIdMine(num) && !this._networkedUnitManager.Contains(num))
              this.CreateUnitMsg(player, num);
          }
        }
      }
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.StatusResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is StatusResponse statusResponse2))
        return;
      foreach (PlayerStatus status in statusResponse2.StatusList)
      {
        Vector3 dest = new Vector3(status.Position.X, status.Position.Y, status.Position.Z);
        string uid = Singleton<CharacterManager>.instance.accountData.uid;
        if (!(status.PlayerId == uid))
        {
          int num = int.Parse(status.PlayerId);
          PlayerUnit p;
          if (this._networkedUnitManager.TryGetPlayerUnit(num, out p))
            p.townPathMoveScheduler?.SetDest(dest);
          else if (!this._cityPos.TryAdd(num, dest))
            this._cityPos[num] = dest;
        }
      }
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.FrameUpdate, (EventHandle) (resp =>
    {
      if (!(resp[0] is FrameUpdate p2))
        return;
      this.OnFrameUpdateMsg(p2);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.EnterSceneRoomResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is EnterSceneRoomResponse sceneRoomResponse6))
        return;
      this.EnterRoomMsg(sceneRoomResponse6.SceneRoomID);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.SceneRoomPlayerStatusPush, (EventHandle) (resp =>
    {
      if (!(resp[0] is SceneRoomPlayerStatusPush playerStatusPush2) || !RoomManagerDemo.IsInRoom)
        return;
      int num = int.Parse(playerStatusPush2.UID);
      if (this.IsNetIdMine(num))
        return;
      if (playerStatusPush2.Type == SceneRoomPlayerStatusPushType.SceneRoomJoin)
        this.CreateUnitMsg(playerStatusPush2.PlayerStatus, num);
      else if (playerStatusPush2.Type == SceneRoomPlayerStatusPushType.SceneRoomLeave)
      {
        this.DeleteUnitMsg(num);
        if (!this.IsInTown || !LuaCSharpBridgeUtil.GetIsMainCity() || !this.IsRoomOwner(num))
          return;
        LuaCSharpBridgeUtil.LeaveCityToMainCity();
      }
      else
      {
        PlayerUnit p3;
        if (playerStatusPush2.Type != SceneRoomPlayerStatusPushType.SceneRoomUpdate || !this._networkedUnitManager.TryGetPlayerUnit(num, out p3))
          return;
        this.ChangeUnitMsg(playerStatusPush2.PlayerStatus, p3, num);
      }
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.SceneInteractiveStatusAllPush, (EventHandle) (resp =>
    {
      if (!(resp[0] is SceneInteractiveStatusAllPush interactiveStatusAllPush2) || interactiveStatusAllPush2.InteractiveList.Count == 0)
        return;
      LinqExtensions.Sort<RoomInteractiveStatus>((IList<RoomInteractiveStatus>) interactiveStatusAllPush2.InteractiveList, (Comparison<RoomInteractiveStatus>) ((param1, param2) => param1.Time.CompareTo(param2.Time)));
      int num = 0;
      for (int count = interactiveStatusAllPush2.InteractiveList.Count; num < count; ++num)
        this.InteractiveMsg(interactiveStatusAllPush2.InteractiveList[num]);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.SceneInteractiveStatusChangePush, (EventHandle) (resp =>
    {
      if (!(resp[0] is SceneInteractiveStatusChangePush statusChangePush2))
        return;
      this.InteractiveMsg(statusChangePush2.Status);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.ScenePlayerActionPush, (EventHandle) (resp =>
    {
      PlayerUnit p4;
      if (!(resp[0] is ScenePlayerActionPush playerActionPush2) || !this._networkedUnitManager.TryGetPlayerUnit(int.Parse(playerActionPush2.UID), out p4))
        return;
      if (playerActionPush2.Type == SceneActionType.Wheel)
      {
        WheelActionSht sht = Singleton<ExcelDataLoader>.instance.Get<WheelActionSht>(int.Parse(playerActionPush2.ActionID));
        p4.beObject.SetPlayable(sht);
      }
      else
      {
        if (playerActionPush2.Type != SceneActionType.WheelExpression)
          return;
        WheelExpressionSht wheelExpressionSht = Singleton<ExcelDataLoader>.instance.Get<WheelExpressionSht>(int.Parse(playerActionPush2.ActionID));
        Opsive.Shared.Events.EventHandler.ExecuteEvent<WheelExpressionSht>((object) p4, "PlayerExpressionChangeInfo", wheelExpressionSht);
      }
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.SceneCreateGameRoomPush, new EventHandle(this.OnSceneCreateGameRoomPush));
  }

  private void OnSceneCreateGameRoomPush(object[] args)
  {
    if (!(args[0] is SceneCreateGameRoomPush createGameRoomPush))
      return;
    this.alertLevelBuffMods = ((IEnumerable<int>) createGameRoomPush.AlertLevelBuffIds).ToList<int>();
    this.alertLevelMods = this.alertLevelBuffMods.Where<int>((Func<int, bool>) (x => Singleton<ExcelDataLoader>.GetInstance().Get<ModSht>(x) != null)).ToList<int>();
    Singleton<LevelManager>.instance.levelModData.AddAlertMods(this.alertLevelMods);
  }

  private void EnterRoomMsg(string sceneRoomID)
  {
    this.StateMachine.EnterRoom(sceneRoomID, this.syncMode == RoomManagerDemo.SyncMode.Battle);
    this._townMultiplayerShowManager?.SetSceneRoomID(sceneRoomID);
    if (this.syncMode != RoomManagerDemo.SyncMode.Battle)
      return;
    this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetPrimaryCharacterNetId(this.myNetworkedId), (BeUnit) Singleton<CharacterManager>.instance.Character).SetHp(300);
    CharacterUnit unit = Singleton<TeamManager>.instance.AllCharacter[1];
    if (unit != Singleton<CharacterManager>.instance.Character)
      this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetSecondaryCharacterNetId(this.myNetworkedId), (BeUnit) unit).SetHp(300);
    if (Singleton<TeamManager>.instance.GetMechaUnit() != null)
      this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetMechaCharacterNetId(this.myNetworkedId), (BeUnit) Singleton<TeamManager>.instance.GetMechaUnit()).SetHp(300);
    MultiplayerDamageReporter.ReportDmg().Forget();
  }

  private void CreateUnitMsg(SceneRoomPlayerStatus x, int uid, Quaternion quaternion = default (Quaternion))
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting() || x.Frame == null || this._networkedUnitManager.Contains(uid))
      return;
    Dictionary<int, int> servantColors = new Dictionary<int, int>();
    Dictionary<int, string> networkedColors = Singleton<PlayerManager>.GetInstance().GetNetworkedColors(x.Frame.SkinInfo.ColorInfos, ref servantColors);
    Dictionary<CommonAccessoryType, NetworkAccessoryData> networkedAccessory1 = new Dictionary<CommonAccessoryType, NetworkAccessoryData>();
    Dictionary<int, int> networkedAccessory2 = Singleton<PlayerManager>.GetInstance().GetNetworkedAccessory(x.Frame.SkinInfo.Accessory, x.Frame.SkinInfo.AccessoryColorInfos, ref networkedAccessory1);
    int result;
    ItemData itemData = new ItemData()
    {
      ItemID = x.Frame.ItemID,
      Rank = x.Frame.Rank,
      CurrentSkin = x.Frame.SkinInfo.ItemID,
      IsNetworkedPlayer = true,
      NetworkedId = uid,
      NetworkedPlayerWeaponId = x.Weapon.ItemID,
      NetworkedColors = networkedColors,
      NetworkedServantColors = servantColors,
      Accessory = networkedAccessory2,
      NetworkedAccessory = networkedAccessory1,
      GuildName = x.GuildName,
      PlayerName = x.Nickname,
      Icon = x.Icon,
      IconFrame = x.IconFrame,
      RRLevel = x.RRLevel,
      MRLevel = x.MRLevel,
      TitleID = int.TryParse(x.Title, out result) ? result : 0
    };
    Vector3 vector3;
    Vector3 bornPos;
    if (this._cityPos.TryGetValue(uid, out vector3))
    {
      bornPos = vector3;
      this._cityPos.Remove(uid);
    }
    else
    {
      bornPos = new Vector3(x.PlayerPos.X, x.PlayerPos.Y, x.PlayerPos.Z);
      if (bornPos == Vector3.zero)
        bornPos = this._firstPos;
    }
    PlayerUnit player = RoomManagerDemo.CreatePlayer(uid, x.CharacterID, itemData, bornPos, quaternion);
    this._networkedUnitManager.RegisterNetworkedUnit(uid, (BeUnit) player).SetHp(300);
    this.CreateCityPet(uid, x.Pet, player);
  }

  private void CreateCityPet(int uid, PetS petItemData, PlayerUnit playerUnit)
  {
    if (petItemData == null || LinqExtensions.IsNullOrEmpty<int>((IList<int>) petItemData.Gene) || Singleton<ExcelDataLoader>.instance.Get<PetSht>(petItemData.PetID) == null)
      return;
    List<PetAppearanceSht> otherPetAppearanceSht = new List<PetAppearanceSht>(petItemData.Gene.Count - 1);
    PetAppearanceSht bodyAppearanceSht = (PetAppearanceSht) null;
    int colorIndex = -1;
    foreach (int key in petItemData.Gene)
    {
      PetAppearanceSht petAppearanceSht = Singleton<ExcelDataLoader>.instance.Get<PetAppearanceSht>(key);
      if (petAppearanceSht != null)
      {
        if (petAppearanceSht.PetPartType == PetPartType.Body)
          bodyAppearanceSht = petAppearanceSht;
        else if (petAppearanceSht != null && petAppearanceSht.PetPartType == PetPartType.Color)
          colorIndex = petAppearanceSht.ColorIndex - 1;
        else
          otherPetAppearanceSht.Add(petAppearanceSht);
      }
    }
    if (bodyAppearanceSht == null || LinqExtensions.IsNullOrEmpty<PetAppearanceSht>((IList<PetAppearanceSht>) otherPetAppearanceSht))
      return;
    if (this._cityPetUnits == null)
      this._cityPetUnits = new Dictionary<int, PetUnit>();
    Vector3 pos = Singleton<AlliedManager>.instance.GetPetRandomPosAroundCharacter() + this._firstPos;
    PetUnit petAsync = Singleton<AlliedManager>.instance.CreatePetAsync(petItemData.PetID, petItemData.Light, petItemData.Scale, colorIndex, pos, bodyAppearanceSht, otherPetAppearanceSht, (BeUnit) playerUnit);
    this._cityPetUnits.TryAdd(uid, petAsync);
    this.petUnitToPetItemData[petAsync] = new PetItemData()
    {
      PetID = petItemData.PetID,
      EggID = 0,
      Light = petItemData.Light,
      Scale = petItemData.Scale,
      Figure = petItemData.Figure,
      Gene = ((IEnumerable<int>) petItemData.Gene).ToList<int>()
    };
  }

  private void DeleteCityPet(int uid)
  {
    PetUnit petUnit;
    if (this._cityPetUnits == null || !this._cityPetUnits.TryGetValue(uid, out petUnit))
      return;
    petUnit.OnDestroy();
    this._cityPetUnits.Remove(uid);
  }

  private void CreateBattlePet(int uid, PetS petItemData)
  {
    if (petItemData == null || LinqExtensions.IsNullOrEmpty<int>((IList<int>) petItemData.Gene) || Singleton<ExcelDataLoader>.instance.Get<PetSht>(petItemData.PetID) == null)
      return;
    List<PetAppearanceSht> otherAppearance = new List<PetAppearanceSht>(petItemData.Gene.Count - 1);
    PetAppearanceSht bodyAppearance = (PetAppearanceSht) null;
    int colorIndex = -1;
    foreach (int key in petItemData.Gene)
    {
      PetAppearanceSht petAppearanceSht = Singleton<ExcelDataLoader>.instance.Get<PetAppearanceSht>(key);
      if (petAppearanceSht != null)
      {
        if (petAppearanceSht.PetPartType == PetPartType.Body)
          bodyAppearance = petAppearanceSht;
        else if (petAppearanceSht != null && petAppearanceSht.PetPartType == PetPartType.Color)
          colorIndex = petAppearanceSht.ColorIndex - 1;
        else
          otherAppearance.Add(petAppearanceSht);
      }
    }
    if (bodyAppearance == null || LinqExtensions.IsNullOrEmpty<PetAppearanceSht>((IList<PetAppearanceSht>) otherAppearance))
      return;
    this.playerTeams[uid].OnAllLoadDone += (Action) (() =>
    {
      PetUnit petAsync = Singleton<AlliedManager>.instance.CreatePetAsync(petItemData.PetID, petItemData.Light, petItemData.Scale, colorIndex, Singleton<AlliedManager>.instance.GetPetRandomPosAroundCharacter() + Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position, bodyAppearance, otherAppearance, (BeUnit) this.playerTeams[uid].CurPlayer);
      this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetPetNetId(uid), (BeUnit) petAsync);
      this.petUnitToPetItemData[petAsync] = new PetItemData()
      {
        PetID = petItemData.PetID,
        EggID = 0,
        Light = petItemData.Light,
        Scale = petItemData.Scale,
        Figure = petItemData.Figure,
        Gene = ((IEnumerable<int>) petItemData.Gene).ToList<int>()
      };
    });
  }

  private List<PlayerUnit> CreateBattlePlayer(
    SceneRoomPlayerStatus x,
    int uid,
    Quaternion quaternion = default (Quaternion))
  {
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return (List<PlayerUnit>) null;
    if (x.Frame == null)
      return (List<PlayerUnit>) null;
    Dictionary<int, int> servantColors1 = new Dictionary<int, int>();
    Dictionary<int, string> networkedColors1 = Singleton<PlayerManager>.GetInstance().GetNetworkedColors(x.Frame.SkinInfo.ColorInfos, ref servantColors1);
    Dictionary<CommonAccessoryType, NetworkAccessoryData> networkedAccessory1 = new Dictionary<CommonAccessoryType, NetworkAccessoryData>();
    Dictionary<int, int> networkedAccessory2 = Singleton<PlayerManager>.GetInstance().GetNetworkedAccessory(x.Frame.SkinInfo.Accessory, x.Frame.SkinInfo.AccessoryColorInfos, ref networkedAccessory1);
    List<PlayerUnit> battlePlayer = new List<PlayerUnit>();
    int result;
    ItemData itemData1 = new ItemData()
    {
      ItemID = x.Frame.ItemID,
      Rank = x.Frame.Rank,
      CurrentSkin = x.Frame.SkinInfo.ItemID,
      IsNetworkedPlayer = true,
      NetworkedId = RoomManagerDemo.GetPrimaryCharacterNetId(uid),
      NetworkedPlayerWeaponId = x.Weapon.ItemID,
      NetworkedColors = networkedColors1,
      NetworkedServantColors = servantColors1,
      Accessory = networkedAccessory2,
      NetworkedAccessory = networkedAccessory1,
      GuildName = x.GuildName,
      PlayerName = x.Nickname,
      Icon = x.Icon,
      IconFrame = x.IconFrame,
      RRLevel = x.RRLevel,
      MRLevel = x.MRLevel,
      TitleID = int.TryParse(x.Title, out result) ? result : 0
    };
    Vector3 bornPos = new Vector3(x.PlayerPos.X, x.PlayerPos.Y, x.PlayerPos.Z);
    if (bornPos == Vector3.zero)
      bornPos = this._firstPos;
    PlayerUnit player1 = RoomManagerDemo.CreatePlayer(RoomManagerDemo.GetPrimaryCharacterNetId(uid), x.CharacterID, itemData1, bornPos, quaternion);
    player1.itemData = itemData1;
    player1.SetTreeSkill(x.Frame.SkillMap);
    battlePlayer.Add(player1);
    this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetPrimaryCharacterNetId(uid), (BeUnit) battlePlayer[0]).SetHp(300);
    if (x.Frame2 != null)
    {
      Dictionary<int, int> servantColors2 = new Dictionary<int, int>();
      Dictionary<int, string> networkedColors2 = Singleton<PlayerManager>.GetInstance().GetNetworkedColors(x.Frame2.SkinInfo.ColorInfos, ref servantColors2);
      Dictionary<CommonAccessoryType, NetworkAccessoryData> networkedAccessory3 = new Dictionary<CommonAccessoryType, NetworkAccessoryData>();
      Dictionary<int, int> networkedAccessory4 = Singleton<PlayerManager>.GetInstance().GetNetworkedAccessory(x.Frame2.SkinInfo.Accessory, x.Frame2.SkinInfo.AccessoryColorInfos, ref networkedAccessory3);
      ItemData itemData2 = new ItemData()
      {
        ItemID = x.Frame2.ItemID,
        Rank = x.Frame2.Rank,
        CurrentSkin = x.Frame2.SkinInfo.ItemID,
        IsNetworkedPlayer = true,
        NetworkedId = RoomManagerDemo.GetSecondaryCharacterNetId(uid),
        NetworkedPlayerWeaponId = x.Weapon2.ItemID,
        NetworkedColors = networkedColors2,
        NetworkedServantColors = servantColors2,
        Accessory = networkedAccessory4,
        NetworkedAccessory = networkedAccessory3,
        GuildName = x.GuildName,
        PlayerName = x.Nickname,
        Icon = x.Icon,
        IconFrame = x.IconFrame,
        RRLevel = x.RRLevel,
        MRLevel = x.MRLevel
      };
      bornPos = new Vector3(x.PlayerPos.X, x.PlayerPos.Y, x.PlayerPos.Z);
      if (bornPos == Vector3.zero)
        bornPos = this._firstPos;
      PlayerUnit player2 = RoomManagerDemo.CreatePlayer(RoomManagerDemo.GetSecondaryCharacterNetId(uid), x.CharacterID2, itemData2, bornPos, quaternion);
      player2.itemData = itemData2;
      player2.SetTreeSkill(x.Frame2.SkillMap);
      battlePlayer.Add(player2);
      this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetSecondaryCharacterNetId(uid), (BeUnit) battlePlayer[1]).SetHp(301);
    }
    if (x.MechaArr.Count > 0)
    {
      MechaS mechaS = x.MechaArr[0];
      ItemData itemData3 = new ItemData()
      {
        ItemID = mechaS.ItemID,
        Rank = mechaS.Rank,
        IsNetworkedPlayer = true,
        NetworkedId = RoomManagerDemo.GetMechaCharacterNetId(uid),
        PlayerName = x.Nickname
      };
      bornPos = new Vector3(x.PlayerPos.X, x.PlayerPos.Y, x.PlayerPos.Z);
      if (bornPos == Vector3.zero)
        bornPos = this._firstPos;
      ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(mechaS.ItemID);
      if (itemSht != null)
      {
        FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(itemSht.LinkID);
        PlayerUnit player3 = RoomManagerDemo.CreatePlayer(RoomManagerDemo.GetMechaCharacterNetId(uid), frameSht.Character, itemData3, bornPos, quaternion);
        player3.itemData = itemData3;
        battlePlayer.Add(player3);
        this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetMechaCharacterNetId(uid), (BeUnit) player3).SetHp(300);
      }
    }
    return battlePlayer;
  }

  private PlayerTeam CreateBattlePlayerTeam(int uid)
  {
    PlayerTeam unit = new PlayerTeam(uid);
    VirtualInputManager.AddPlayer(unit);
    return unit;
  }

  private void ChangeUnitMsg(SceneRoomPlayerStatus x, PlayerUnit unit, int uid)
  {
    if (x.Frame == null || unit == null)
      return;
    if (unit.ExcelID != x.CharacterID || unit.frameItemID != x.Frame.ItemID)
    {
      PlayerObject beObject = unit.beObject;
      Quaternion quaternion = Quaternion.identity;
      if ((bool) (UnityEngine.Object) beObject && (bool) (UnityEngine.Object) beObject.transform)
      {
        Vector3 position = beObject.transform.position;
        if (!this._cityPos.TryAdd(uid, position))
          this._cityPos[uid] = position;
        quaternion = beObject.transform.rotation;
      }
      this.DeleteUnitMsg(uid);
      this.CreateUnitMsg(x, uid, quaternion);
    }
    else
    {
      if (x.Pet != null)
      {
        PetUnit petUnit;
        if (this._cityPetUnits == null || !this._cityPetUnits.TryGetValue(uid, out petUnit) || petUnit.PetID != x.Pet.PetID)
        {
          this.DeleteCityPet(uid);
          this.CreateCityPet(uid, x.Pet, unit);
          return;
        }
      }
      else if (this._cityPetUnits != null && this._cityPetUnits.TryGetValue(uid, out PetUnit _))
      {
        this.DeleteCityPet(uid);
        return;
      }
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) unit);
      if (itemDataByCharacter == null)
        return;
      itemDataByCharacter.CurrentSkin = x.Frame.SkinInfo.ItemID;
      if (itemDataByCharacter.NetworkedPlayerWeaponId != x.Weapon.ItemID)
      {
        unit.ReplaceWeaponByItemID(x.Weapon.ItemID);
        itemDataByCharacter.NetworkedPlayerWeaponId = x.Weapon.ItemID;
      }
      else
      {
        int result;
        int num = int.TryParse(x.Title, out result) ? result : 0;
        if (num != itemDataByCharacter.TitleID)
        {
          itemDataByCharacter.TitleID = num;
          LuaCSharpBridgeUtil.SetPlayerTitle((CharacterUnit) unit);
        }
        else
        {
          PlayerManager instance = Singleton<PlayerManager>.GetInstance();
          Dictionary<int, int> servantColors = new Dictionary<int, int>();
          Dictionary<int, string> networkedColors = Singleton<PlayerManager>.GetInstance().GetNetworkedColors(x.Frame.SkinInfo.ColorInfos, ref servantColors);
          if (!instance.DictionaryEqual<int, string>(networkedColors, itemDataByCharacter.NetworkedColors))
          {
            itemDataByCharacter.NetworkedColors = networkedColors;
            itemDataByCharacter.NetworkedServantColors = servantColors;
            PlayerObject beObject = unit.beObject;
            unit.characterAccessoryData?.ResetAccessoryFrameColor();
          }
          else
          {
            Dictionary<int, int> networkedAccessory = instance.GetNetworkedAccessory(x.Frame.SkinInfo.Accessory, x.Frame.SkinInfo.AccessoryColorInfos, ref itemDataByCharacter.NetworkedAccessory);
            if (!instance.DictionaryEqual<int, int>(networkedAccessory, itemDataByCharacter.Accessory))
            {
              itemDataByCharacter.Accessory = networkedAccessory;
              unit.ReplaceAccessoryModel(networkedAccessory);
            }
            unit.ReplaceNetWorkCommonAccessoryModel();
          }
        }
      }
    }
  }

  private void DeleteUnitMsg(int uid)
  {
    PlayerUnit p;
    if (!this._networkedUnitManager.TryRmPlayerUnit(uid, out p))
      return;
    RoomManagerDemo.townMultiplayerLodManager?.UnRegisterObj(p);
    this._townMultiplayerShowManager?.UnRegisterObj(p);
    p.OnDestroy();
    if (this.isInMultiplayerBattle)
    {
      foreach (AlliedUnit alliedUnit in (IEnumerable<AlliedUnit>) Singleton<AlliedManager>.instance.GetAllUnit())
      {
        if (alliedUnit.OriginalCreator == p)
          alliedUnit.OnDestroy();
      }
    }
    else
    {
      if (!(GameEntry.Procedure.CurrentProcedure is ProcedureCity))
        return;
      foreach (AlliedUnit alliedUnit in (IEnumerable<AlliedUnit>) Singleton<AlliedManager>.instance.GetAllUnit())
      {
        if (alliedUnit.OriginalCreator == p)
        {
          if (alliedUnit is PetUnit)
            this.DeleteCityPet(uid);
          else
            alliedUnit.OnDestroy();
        }
      }
    }
  }

  private void QuitRoomMsg()
  {
    if (AnimStateController.PathInfo != null)
      AnimStateController.PathInfo.Clear();
    if (!RoomManagerDemo.IsInRoom)
      return;
    if (!this.dontLeaveRoom)
      RoomManagerDemo.SendLeaveRoomReq();
    this._socketStop = false;
    this.HasEndlessContinue = false;
    this.IsStopSkill = false;
    this.StateMachine.LeaveRoom();
    this.RoomGameState = S_GameStateChange.Types.GameState.None;
    this._networkedUnitManager.ClearUnits();
    RoomManagerDemo.townMultiplayerLodManager?.OnDestroy();
    RoomManagerDemo.townMultiplayerLodManager = (TownMultiplayerLodManager) null;
    this._townMultiplayerShowManager?.OnDestroy();
    this._townMultiplayerShowManager = (TownMultiplayerShowManager) null;
    this._cityPetUnits?.Clear();
    this.petUnitToPetItemData?.Clear();
  }

  public void LevelAgain()
  {
    this.dontLeaveRoom = true;
    this.OnExit();
    this.OnEnter();
    this.dontLeaveRoom = false;
  }

  private void InteractiveMsg(RoomInteractiveStatus status)
  {
    List<BeUnit> unitListByExcelId = Singleton<EntityManager>.instance.GetBeUnitListByExcelID(status.ExcelID, false);
    int num1 = 0;
    for (int count1 = unitListByExcelId.Count; num1 < count1; ++num1)
    {
      int[] numArray = new int[5];
      int num2 = 1;
      for (int count2 = status.Param.Count; num2 < count2; ++num2)
        numArray[num2 - 1] = status.Param[num2];
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int, int>((object) unitListByExcelId[0], "SendEntityUniversalEvent", status.Param[0], numArray[0], numArray[1], numArray[2], numArray[3], numArray[4]);
    }
  }

  private void ForwardMessage<T>(T msg) where T : class
  {
    this.multiplayerRoom?.ReceiveMessage<T>(msg);
  }

  public void TeamInformationInit()
  {
    string awaitRoomId = this.StateMachine.AwaitRoomID;
    if (LevelManager.InCity)
    {
      if (Singleton<GuildSceneManager>.instance.IsGuildScene())
      {
        Singleton<GuildSceneManager>.instance.EnterGuildSceneHandle();
        RoomManagerDemo.SendEnterSceneRoomRequest(SceneRoomType.SceneRoomGuild);
      }
      else if (!LuaCSharpBridgeUtil.GetIsMainCity())
      {
        if (awaitRoomId != "")
          RoomManagerDemo.SendJoinRoomReq(awaitRoomId);
        else
          RoomManagerDemo.SendEnterSceneRoomRequest(SceneRoomType.SceneRoomCity);
      }
      else if (awaitRoomId != "")
        RoomManagerDemo.SendJoinRoomReq(awaitRoomId);
      this.multiplayerRoom = (MultiplayerRoom) new MultiplayerTownRoom();
      this.syncMode = RoomManagerDemo.SyncMode.Town;
      if (RoomManagerDemo.townMultiplayerLodManager == null)
        RoomManagerDemo.townMultiplayerLodManager = new TownMultiplayerLodManager();
      if (this._townMultiplayerShowManager == null)
        this._townMultiplayerShowManager = new TownMultiplayerShowManager();
    }
    else if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InFullyBattle)
    {
      if (awaitRoomId != "")
        RoomManagerDemo.SendJoinRoomReq(awaitRoomId);
      this.multiplayerBattleRoom = new MultiplayerBattleRoom();
      this.multiplayerRoom = (MultiplayerRoom) this.multiplayerBattleRoom;
      this.syncMode = RoomManagerDemo.SyncMode.Battle;
      RoomManagerDemo.allowSendBattleMsg = true;
    }
    if (!((UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj != (UnityEngine.Object) null) || !(bool) (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj.transform)
      return;
    this._firstPos = Singleton<CharacterManager>.instance.CharacterObj.transform.position;
  }

  public void WaitingComeRoom(SceneRoomType type, string awaitRoomID)
  {
    if (awaitRoomID == "" || RoomManagerDemo.roomId == awaitRoomID || awaitRoomID == this.StateMachine.AwaitRoomID)
      return;
    if (this.IsInTown)
      this.QuitRoomMsg();
    this.StateMachine.EnterWaitingState(awaitRoomID);
    switch (type)
    {
      case SceneRoomType.SceneRoomBase:
        if (!LevelManager.InCity)
          break;
        LuaCSharpBridgeUtil.LeaveCityToMainCity();
        break;
    }
  }

  public void PreparationGame()
  {
    (int num, bool flag) = this.StateMachine.PlayerLoadDoneCounter(this._networkedUnitManager.GetPlayerUnitCount() + 1);
    RoomManagerDemo.SendMultiplayerWaitingMsg<C_LoadingProgress>(new C_LoadingProgress()
    {
      Progress = num
    });
    if (!(this.syncMode == RoomManagerDemo.SyncMode.Battle & flag))
      return;
    if (!RoomManagerDemo.SinglePlayerTestMode && !this.IsInTeam())
    {
      if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !(GameEntry.Procedure.CurrentProcedure is ProcedureBattle currentProcedure))
        return;
      this.RoomGameState = S_GameStateChange.Types.GameState.Start;
      currentProcedure.CombatReadiness();
      GlobalEvent.DispatchEvent("GameStart");
      Timing.CallDelayed(1f, (Action) (() => LuaCSharpBridgeUtil.ShowTips("队伍已解散", true, TipType.Tips, (Action) (() =>
      {
        LuaCSharpBridgeUtil.LeaveCityToMainCity();
        Singleton<QuestManager>.instance.ClearAllQuest();
      }), (Action) null)));
    }
    else
      RoomManagerDemo.SendMultiplayerWaitingMsg<C_PlayerCommand>(new C_PlayerCommand()
      {
        Cmd = C_PlayerCommand.Types.Command.Ready
      });
  }

  public int LoadProgressMaxCount()
  {
    int num1 = 50;
    int maxPlayerCount = this._networkedUnitManager.GetPlayerUnitCount() + 1;
    int num2 = this.StateMachine.CheckIsPlayerLoad(maxPlayerCount) ? 1 : 0;
    bool flag = false;
    if (GameEntry.Procedure.CurrentProcedure is ProcedureBattle currentProcedure)
      flag = currentProcedure.GetCombatReadiness();
    int num3 = flag ? 1 : 0;
    int num4;
    if ((num2 & num3) != 0)
    {
      num4 = 100;
    }
    else
    {
      if (flag)
        num1 = 75;
      num4 = num1 + Mathf.FloorToInt(this.StateMachine.LoadPlayerRate(maxPlayerCount) * 25f);
    }
    return num4;
  }

  public void ExitRoom(int uid)
  {
    if (this.IsInTown && LuaCSharpBridgeUtil.GetIsMainCity())
    {
      if (this.IsNetIdMine(uid) || this.IsRoomOwner(uid))
        LuaCSharpBridgeUtil.LeaveCityToMainCity();
      else
        this.DeleteUnitMsg(uid);
    }
    else
    {
      if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting())
        return;
      this.DeleteCharaCamp(uid);
      if (this.IsNetIdMine(uid))
      {
        foreach (KeyValuePair<int, PlayerTeam> playerTeam in this.playerTeams)
        {
          int primaryCharacterNetId = RoomManagerDemo.GetPrimaryCharacterNetId(playerTeam.Key);
          int secondaryCharacterNetId = RoomManagerDemo.GetSecondaryCharacterNetId(playerTeam.Key);
          int mechaCharacterNetId = RoomManagerDemo.GetMechaCharacterNetId(playerTeam.Key);
          this.DeleteUnitMsg(primaryCharacterNetId);
          this.DeleteUnitMsg(secondaryCharacterNetId);
          this.DeleteUnitMsg(mechaCharacterNetId);
        }
      }
      else
      {
        int primaryCharacterNetId = RoomManagerDemo.GetPrimaryCharacterNetId(uid);
        int secondaryCharacterNetId = RoomManagerDemo.GetSecondaryCharacterNetId(uid);
        int mechaCharacterNetId = RoomManagerDemo.GetMechaCharacterNetId(uid);
        this.DeleteUnitMsg(primaryCharacterNetId);
        this.DeleteUnitMsg(secondaryCharacterNetId);
        this.DeleteUnitMsg(mechaCharacterNetId);
      }
    }
  }

  public bool MyIsRoomOwner() => this.IsRoomOwner(this.myNetworkedId);

  public bool IsRoomOwner(int uid)
  {
    return this.IsInTown && LuaCSharpBridgeUtil.GetIsMainCity() && int.Parse(this.StateMachine.RoomId.Split('_', StringSplitOptions.None)[1]) == uid;
  }

  public string GetRoomOwner()
  {
    if (LuaCSharpBridgeUtil.GetIsMainCity())
    {
      if (this.IsInTown)
        return this.StateMachine.RoomId.Split('_', StringSplitOptions.None)[1];
      if (this.StateMachine.AwaitRoomID != "")
        return this.StateMachine.AwaitRoomID.Split('_', StringSplitOptions.None)[1];
    }
    return this.myNetworkedId.ToString();
  }

  private bool CanRunBehaviorOnThisMachine(BeUnit unit)
  {
    return !RoomManagerDemo.IsInMultiplayerGameOrWaiting() || unit is AlliedUnit || RoomManagerDemo.IsAiOnThisMachine(unit);
  }

  public bool IsSkipBehavior(BeUnit beUnit) => !this.CanRunBehaviorOnThisMachine(beUnit);

  public bool IsStopSkill
  {
    get => this._isStopSkill;
    set
    {
      this._isStopSkill = value;
      if (value)
        Singleton<CharacterManager>.GetInstance().Character.AddState(RoomManagerDemo.BlockFlag);
      else
        Singleton<CharacterManager>.GetInstance().Character.RemoveState(RoomManagerDemo.BlockFlag);
    }
  }

  private static StateFlag BlockFlag
  {
    get => StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.BlockShootSkill;
  }

  public void TownInteractCreate(int levelID, Vector3 bornPos, Quaternion rot)
  {
    this._townMultiplayerShowManager?.TownInteractCreate(levelID, bornPos, rot);
  }

  public void TownInteractOperate(BeUnit beUnit, EntityTriggerType eType)
  {
    this._townMultiplayerShowManager?.TownInteractOperate(beUnit, eType);
  }

  public void TownInteractDelete(BeUnit beUnit)
  {
    this._townMultiplayerShowManager?.TownInteractDelete(beUnit);
  }

  public int TownInteractCount()
  {
    TownMultiplayerShowManager multiplayerShowManager = this._townMultiplayerShowManager;
    return multiplayerShowManager == null ? 0 : multiplayerShowManager.GetInteractCount();
  }

  public bool HasEndlessContinue
  {
    get => this._hasEndlessContinue;
    set => this._hasEndlessContinue = value;
  }

  public void SocketDisConnect()
  {
    if (!this.isInMultiplayerBattle)
      return;
    this._socketStop = true;
  }

  private void RefreshSocketDelay()
  {
    if (!this._socketStop)
      return;
    this._socketStop = false;
    this.SceneLoginStop(105000110);
  }

  public void SceneLoginStop(int code)
  {
    if (!RoomManagerDemo.IsInRoom)
      return;
    this.SendExitRoom();
    this.QuitRoomMsg();
    GameEntry.Lua.ShowErrorCodeTips(string.Empty, code, (Action) (() =>
    {
      LuaCSharpBridgeUtil.LeaveCityToMainCity();
      if (LevelManager.InCity)
        return;
      Singleton<QuestManager>.instance.ClearAllQuest();
    }), awakePos: true);
  }

  public void ChangeTempCharacter(int preinstallID)
  {
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"找不到临时角色配置 id={preinstallID}");
    }
    else
    {
      foreach (KeyValuePair<int, PlayerTeam> playerTeam1 in this.playerTeams)
      {
        int num;
        PlayerTeam playerTeam2;
        playerTeam1.Deconstruct(out num, out playerTeam2);
        int uid = num;
        PlayerTeam playerTeam3 = playerTeam2;
        ItemData itemData = new ItemData();
        itemData.ItemID = characterPreinstallSht.ItemID;
        itemData.Rank = characterPreinstallSht.FrameLevel;
        itemData.PreinstallID = preinstallID;
        itemData.SeqID = 0;
        itemData.NetworkedId = RoomManagerDemo.GetTempNetId(uid);
        FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID);
        int character = shtByItemLinkId.Character;
        if (characterPreinstallSht.WeaponItemID > 0)
        {
          int id = ExcelUtility.GetShtByItemLinkID<WeaponSht>(characterPreinstallSht.WeaponItemID).ID;
        }
        PlayerUnit player = RoomManagerDemo.CreatePlayer(RoomManagerDemo.GetTempNetId(uid), shtByItemLinkId.Character, itemData, playerTeam3.CurPlayer.beObject.transform.position, playerTeam3.CurPlayer.beObject.transform.rotation);
        playerTeam3.AddTempChara(player);
        this._networkedUnitManager.RegisterNetworkedUnit(RoomManagerDemo.GetTempNetId(uid), (BeUnit) player).SetHp(300);
        playerTeam3.SwitchToTempChara();
      }
    }
  }

  public void ExitTempCharacter()
  {
    foreach (KeyValuePair<int, PlayerTeam> playerTeam1 in this.playerTeams)
    {
      int num;
      PlayerTeam playerTeam2;
      playerTeam1.Deconstruct(out num, out playerTeam2);
      playerTeam2.SwitchFromTempChara();
    }
  }

  public bool TryGetPlayerTeam(CharacterUnit c, out PlayerTeam team)
  {
    team = (PlayerTeam) null;
    int charaNetworkedId = RoomManagerDemo.GetPlayerIdByCharaNetworkedId(this.GetNetworkedId((BeUnit) c));
    return charaNetworkedId != 0 && this.playerTeams.TryGetValue(charaNetworkedId, out team);
  }

  private static byte GetMsgId(System.Type t)
  {
    RoomManagerDemo.PlayerActionMsgId playerActionMsgId;
    return RoomManagerDemo.ActionMsgIdDic.TryGetValue(t, out playerActionMsgId) ? (byte) playerActionMsgId : (byte) 0;
  }

  public void OnFrameUpdateMsg(FrameUpdate p, params object[] obj)
  {
    if (this.ignoreFrameUpdateMsg || !RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    foreach (SubPlayerAction subPlayerAction in p.Foobar)
    {
      ByteString msgBody = subPlayerAction.MsgBody;
      ByteString msgHead = subPlayerAction.MsgHead;
      if (msgHead.Length != 0)
      {
        switch (msgHead[0])
        {
          case 1:
            this.DispatchActionEvent<SubPlayerActionFuck>(SubPlayerActionFuck.Descriptor.Parser.ParseFrom(msgBody) as SubPlayerActionFuck);
            continue;
          case 2:
            this.DispatchActionEvent<CS_InputData>(CS_InputData.Descriptor.Parser.ParseFrom(msgBody) as CS_InputData);
            continue;
          case 3:
            this.DispatchActionEvent<S_EntityCreate>(S_EntityCreate.Descriptor.Parser.ParseFrom(msgBody) as S_EntityCreate);
            continue;
          case 4:
            this.DispatchActionEvent<S_EntityStatus>(S_EntityStatus.Descriptor.Parser.ParseFrom(msgBody) as S_EntityStatus);
            continue;
          case 5:
            this.DispatchActionEvent<CS_RandomSkill>(CS_RandomSkill.Descriptor.Parser.ParseFrom(msgBody) as CS_RandomSkill);
            continue;
          case 6:
            this.DispatchActionEvent<CS_BtActionChange>(CS_BtActionChange.Descriptor.Parser.ParseFrom(msgBody) as CS_BtActionChange);
            continue;
          case 7:
            this.DispatchActionEvent<CS_MonsterMove>(CS_MonsterMove.Descriptor.Parser.ParseFrom(msgBody) as CS_MonsterMove);
            continue;
          case 8:
            this.DispatchActionEvent<CS_QuestMonitorEvent>(CS_QuestMonitorEvent.Descriptor.Parser.ParseFrom(msgBody) as CS_QuestMonitorEvent);
            continue;
          case 9:
            this.DispatchActionEvent<S_InteractiveUnitBind>(S_InteractiveUnitBind.Descriptor.Parser.ParseFrom(msgBody) as S_InteractiveUnitBind);
            continue;
          case 10:
            this.DispatchActionEvent<S_CreateDrop>(S_CreateDrop.Descriptor.Parser.ParseFrom(msgBody) as S_CreateDrop);
            continue;
          case 11:
            this.DispatchActionEvent<S_GameStateChange>(S_GameStateChange.Descriptor.Parser.ParseFrom(msgBody) as S_GameStateChange);
            continue;
          case 12:
            this.DispatchActionEvent<S_EntityDestroy>(S_EntityDestroy.Descriptor.Parser.ParseFrom(msgBody) as S_EntityDestroy);
            continue;
          case 13:
            this.DispatchActionEvent<S_AddOrRemoveBuff>(S_AddOrRemoveBuff.Descriptor.Parser.ParseFrom(msgBody) as S_AddOrRemoveBuff);
            continue;
          case 14:
            this.DispatchActionEvent<S_SettleStatus>(S_SettleStatus.Descriptor.Parser.ParseFrom(msgBody) as S_SettleStatus);
            continue;
          case 15:
            this.DispatchActionEvent<CS_BtSharedVar>(CS_BtSharedVar.Descriptor.Parser.ParseFrom(msgBody) as CS_BtSharedVar);
            continue;
          case 16 /*0x10*/:
            this.DispatchActionEvent<S_AiHostChange>(S_AiHostChange.Descriptor.Parser.ParseFrom(msgBody) as S_AiHostChange);
            continue;
          case 17:
            this.DispatchActionEvent<S_EndlessNextQuest>(S_EndlessNextQuest.Descriptor.Parser.ParseFrom(msgBody) as S_EndlessNextQuest);
            continue;
          case 18:
            this.DispatchActionEvent<S_InteractionTaskStayTimeEvent>(S_InteractionTaskStayTimeEvent.Descriptor.Parser.ParseFrom(msgBody) as S_InteractionTaskStayTimeEvent);
            continue;
          case 19:
            this.DispatchActionEvent<C_CreateWoodenMonster>(C_CreateWoodenMonster.Descriptor.Parser.ParseFrom(msgBody) as C_CreateWoodenMonster);
            continue;
          case 20:
            this.DispatchActionEvent<CS_Damage>(CS_Damage.Descriptor.Parser.ParseFrom(msgBody) as CS_Damage);
            continue;
          case 21:
            this.DispatchActionEvent<C_GM>(C_GM.Descriptor.Parser.ParseFrom(msgBody) as C_GM);
            continue;
          case 22:
            this.DispatchActionEvent<C_PickDrop>(C_PickDrop.Descriptor.Parser.ParseFrom(msgBody) as C_PickDrop);
            continue;
          case 23:
            this.DispatchActionEvent<C_PlayerCommand>(C_PlayerCommand.Descriptor.Parser.ParseFrom(msgBody) as C_PlayerCommand);
            continue;
          case 24:
            this.DispatchActionEvent<C_ReportAttr>(C_ReportAttr.Descriptor.Parser.ParseFrom(msgBody) as C_ReportAttr);
            continue;
          case 25:
            this.DispatchActionEvent<C_Interact>(C_Interact.Descriptor.Parser.ParseFrom(msgBody) as C_Interact);
            continue;
          case 26:
            this.DispatchActionEvent<CS_EndlessChoose>(CS_EndlessChoose.Descriptor.Parser.ParseFrom(msgBody) as CS_EndlessChoose);
            continue;
          case 27:
            this.DispatchActionEvent<S_CharCamp>(S_CharCamp.Descriptor.Parser.ParseFrom(msgBody) as S_CharCamp);
            continue;
          case 28:
            this.DispatchActionEvent<S_PlayerLeave>(S_PlayerLeave.Descriptor.Parser.ParseFrom(msgBody) as S_PlayerLeave);
            continue;
          case 29:
            this.DispatchActionEvent<S_EndlessWillLeave>(S_EndlessWillLeave.Descriptor.Parser.ParseFrom(msgBody) as S_EndlessWillLeave);
            continue;
          case 30:
            this.DispatchActionEvent<CS_ReportModBuffAndSkillLv>(CS_ReportModBuffAndSkillLv.Descriptor.Parser.ParseFrom(msgBody) as CS_ReportModBuffAndSkillLv);
            continue;
          case 31 /*0x1F*/:
            this.DispatchActionEvent<CS_BeAttachPointDamage>(CS_BeAttachPointDamage.Descriptor.Parser.ParseFrom(msgBody) as CS_BeAttachPointDamage);
            continue;
          case 32 /*0x20*/:
            this.DispatchActionEvent<CS_Resurrection>(CS_Resurrection.Descriptor.Parser.ParseFrom(msgBody) as CS_Resurrection);
            continue;
          case 33:
            this.DispatchActionEvent<S_PlayerDead>(S_PlayerDead.Descriptor.Parser.ParseFrom(msgBody) as S_PlayerDead);
            continue;
          case 34:
            this.DispatchActionEvent<CS_FalterEvent>(CS_FalterEvent.Descriptor.Parser.ParseFrom(msgBody) as CS_FalterEvent);
            continue;
          case 35:
            this.DispatchActionEvent<CS_CreateAlliedEntity>(CS_CreateAlliedEntity.Descriptor.Parser.ParseFrom(msgBody) as CS_CreateAlliedEntity);
            continue;
          case 36:
            this.DispatchActionEvent<S_OpenQuest>(S_OpenQuest.Descriptor.Parser.ParseFrom(msgBody) as S_OpenQuest);
            continue;
          case 37:
            this.DispatchActionEvent<S_TagThresholdEvent>(S_TagThresholdEvent.Descriptor.Parser.ParseFrom(msgBody) as S_TagThresholdEvent);
            continue;
          case 38:
            this.DispatchActionEvent<CS_CreateTower>(CS_CreateTower.Descriptor.Parser.ParseFrom(msgBody) as CS_CreateTower);
            continue;
          case 39:
            this.DispatchActionEvent<S_InteractionTaskDiggingEvent>(S_InteractionTaskDiggingEvent.Descriptor.Parser.ParseFrom(msgBody) as S_InteractionTaskDiggingEvent);
            continue;
          case 40:
            this.DispatchActionEvent<S_CharEnterNotify>(S_CharEnterNotify.Descriptor.Parser.ParseFrom(msgBody) as S_CharEnterNotify);
            continue;
          case 41:
            this.DispatchActionEvent<S_DropShow>(S_DropShow.Descriptor.Parser.ParseFrom(msgBody) as S_DropShow);
            continue;
          case 42:
            this.DispatchActionEvent<CS_HitFlyNotify>(CS_HitFlyNotify.Descriptor.Parser.ParseFrom(msgBody) as CS_HitFlyNotify);
            continue;
          case 43:
            this.DispatchActionEvent<CS_ShieldDataSync>(CS_ShieldDataSync.Descriptor.Parser.ParseFrom(msgBody) as CS_ShieldDataSync);
            continue;
          case 44:
            this.DispatchActionEvent<CS_CreateEnemyByEnemy>(CS_CreateEnemyByEnemy.Descriptor.Parser.ParseFrom(msgBody) as CS_CreateEnemyByEnemy);
            continue;
          case 45:
            this.DispatchActionEvent<CS_DamageBatch>(CS_DamageBatch.Descriptor.Parser.ParseFrom(msgBody) as CS_DamageBatch);
            continue;
          case 46:
            this.DispatchActionEvent<S_EnemyRemove>(S_EnemyRemove.Descriptor.Parser.ParseFrom(msgBody) as S_EnemyRemove);
            continue;
          case 47:
            this.DispatchActionEvent<S_QuestTagSync>(S_QuestTagSync.Descriptor.Parser.ParseFrom(msgBody) as S_QuestTagSync);
            continue;
          case 48 /*0x30*/:
            this.DispatchActionEvent<S_NotifyEntityEvent>(S_NotifyEntityEvent.Descriptor.Parser.ParseFrom(msgBody) as S_NotifyEntityEvent);
            continue;
          case 49:
            this.DispatchActionEvent<C_WheelCreateInteractive>(C_WheelCreateInteractive.Descriptor.Parser.ParseFrom(msgBody) as C_WheelCreateInteractive);
            continue;
          case 50:
            this.DispatchActionEvent<CS_Settle>(CS_Settle.Descriptor.Parser.ParseFrom(msgBody) as CS_Settle);
            continue;
          case 51:
            this.DispatchActionEvent<C_AddOrRemoveBuff>(C_AddOrRemoveBuff.Descriptor.Parser.ParseFrom(msgBody) as C_AddOrRemoveBuff);
            continue;
          case 52:
            this.DispatchActionEvent<S_AsyncSettleNotify>(S_AsyncSettleNotify.Descriptor.Parser.ParseFrom(msgBody) as S_AsyncSettleNotify);
            continue;
          case 53:
            this.DispatchActionEvent<CS_SwitchChara>(CS_SwitchChara.Descriptor.Parser.ParseFrom(msgBody) as CS_SwitchChara);
            continue;
          case 54:
            this.DispatchActionEvent<S_CharaDead>(S_CharaDead.Descriptor.Parser.ParseFrom(msgBody) as S_CharaDead);
            continue;
          case 55:
            this.DispatchActionEvent<CS_HitFlyAdsorbedNotify>(CS_HitFlyAdsorbedNotify.Descriptor.Parser.ParseFrom(msgBody) as CS_HitFlyAdsorbedNotify);
            continue;
          case 56:
            this.DispatchActionEvent<S_ExpRateNotify>(S_ExpRateNotify.Descriptor.Parser.ParseFrom(msgBody) as S_ExpRateNotify);
            continue;
          case 57:
            this.DispatchActionEvent<S_PickUpDrop>(S_PickUpDrop.Descriptor.Parser.ParseFrom(msgBody) as S_PickUpDrop);
            continue;
          case 58:
            this.DispatchActionEvent<S_EnemyGroupThreatBox>(S_EnemyGroupThreatBox.Descriptor.Parser.ParseFrom(msgBody) as S_EnemyGroupThreatBox);
            continue;
          case 59:
            this.DispatchActionEvent<S_GameStart>(S_GameStart.Descriptor.Parser.ParseFrom(msgBody) as S_GameStart);
            continue;
          case 60:
            this.DispatchActionEvent<C_LoadingProgress>(C_LoadingProgress.Descriptor.Parser.ParseFrom(msgBody) as C_LoadingProgress);
            continue;
          case 61:
            this.DispatchActionEvent<C_SettleDataReq>(C_SettleDataReq.Descriptor.Parser.ParseFrom(msgBody) as C_SettleDataReq);
            continue;
          case 62:
            this.DispatchActionEvent<S_UnitDead>(S_UnitDead.Descriptor.Parser.ParseFrom(msgBody) as S_UnitDead);
            continue;
          default:
            continue;
        }
      }
    }
  }

  private void CreateInteractionMsg(S_EntityCreate data)
  {
    int enemyId = data.EnemyId;
    Vector3 pos = new Vector3(data.Pos.X, data.Pos.Y, data.Pos.Z);
    Quaternion rot = Quaternion.Euler(data.Rot.X, data.Rot.Y, data.Rot.Z);
    if (enemyId == 20161201)
      pos = pos.AstarPosFixed(false);
    InteractiveUnit unit = Singleton<InteractiveManager>.GetInstance().Create(enemyId, pos, rot, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      NetworkedEntity ne1;
      if (this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne1))
        ne1.AsyncObj.SetValue(beObject.gameObject);
      else
        this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, beObject.beUnit).AsyncObj.SetValue(beObject.gameObject);
      NetworkedEntity ne2;
      if (this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne2))
      {
        ne2.SetMaxHp(data.Hp);
        ne2.SetHp(data.Hp);
      }
      if (data.ExtraInfo == null || ((IEnumerable<int>) data.ExtraInfo).Count<int>() <= 0)
        return;
      InteractiveUnit interUnit = (InteractiveUnit) beObject.beUnit;
      int num1 = ((IEnumerable<int>) data.ExtraInfo).Count<int>();
      for (int index = 0; index < num1; index += 2)
      {
        int id = data.ExtraInfo[index];
        int num2 = data.ExtraInfo[index + 1];
        EntityUnit entityAsync = Singleton<EntityManager>.GetInstance().CreateEntityAsync(id, pos, rot, beObject, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObjectEntity =>
        {
          ((EntityUnit) beObjectEntity.beUnit).SharedDestParamsArray = SharedParamsArray.New(interUnit.LinkEntityDestParamsArray);
          ((EntityUnit) beObjectEntity.beUnit).SharedDestParamsArray.Use();
          ((EntityUnit) beObjectEntity.beUnit).linkInteractiveUnit = interUnit;
          BeUnitSnapShot.SnapShotAndUse(beObjectEntity.beUnit);
          float interactTime = interUnit.InteractionLevelSht.InteractTime;
          ((EntityUnit) beObjectEntity.beUnit).SetAttrValue(EntityAttr.AttrType.InteractCD, interactTime);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>((object) interUnit, "OnLinkEntityCreate", (BeUnit) interUnit);
        }));
        ((InteractiveObject) beObject).MultiplayerSetLinkEntity(entityAsync);
        this._networkedUnitManager.RegisterNetworkedUnit(data.ExtraInfo[index + 1], (BeUnit) entityAsync);
      }
    }));
    if (this._networkedUnitManager.Contains(data.NetworkedId))
      return;
    this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) unit);
    unit.AddLuaDirty(LuaDirty.Hp);
  }

  private void CreateEnemyMsg(S_EntityCreate data)
  {
    NetworkedBehaviorTree nt = Singleton<NetworkedBehaviorTreeManager>.instance.MkNetworkedBehaviorTree(data.NetworkedId);
    Vector3 spawnerPos = new Vector3(data.Pos.X, data.Pos.Y, data.Pos.Z);
    Quaternion rot = Quaternion.Euler(data.Rot.X, data.Rot.Y, data.Rot.Z);
    EnemyUnit enemyAsync = Singleton<EnemyManager>.instance.CreateEnemyAsync(data.EnemyId, spawnerPos, CallBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      beObject.CachedTransform.rotation = rot;
      nt.AsyncObj.SetValue(beObject.gameObject);
      NetworkedEntity ne1;
      if (this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne1))
      {
        beObject.gameObject.name += $"_{data.NetworkedId}";
        ne1.AsyncObj.SetValue(beObject.gameObject);
      }
      else
        this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, beObject.beUnit).AsyncObj.SetValue(beObject.gameObject);
      NetworkedEntity ne2;
      if (this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne2))
      {
        ne2.SetMaxHp(data.Hp);
        ne2.SetHp(data.Hp);
      }
      if (data.Td <= 0)
        return;
      ((EnemyObject) beObject).beUnit.AddComp((IEnemyComponent) new TDEmyComp(data.Td));
    }), enemyLv: data.Level);
    if (data.Td == -111)
      enemyAsync.AddComp((IEnemyComponent) new StalkerComp(0, (SingleEnemyDrop) null));
    if (!this._networkedUnitManager.Contains(data.NetworkedId))
    {
      this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) enemyAsync);
      enemyAsync.AddLuaDirty(LuaDirty.Hp);
    }
    if (data.ExtraInfo == null || data.ExtraInfo.Count <= 0 || data.ExtraInfo[0] >= this.multiplayerEnemyThreatBoxes.Count)
      return;
    enemyAsync.SpawnerObjCounter = (ICounter) this.multiplayerEnemyThreatBoxes[data.ExtraInfo[0]];
  }

  private void CreateEntityMsg(S_EntityCreate data)
  {
    int enemyId = data.EnemyId;
    Vector3 pos = new Vector3(data.Pos.X, data.Pos.Y, data.Pos.Z);
    Quaternion rot = Quaternion.Euler(data.Rot.X, data.Rot.Y, data.Rot.Z);
    EntityUnit entityAsync = Singleton<EntityManager>.GetInstance().CreateEntityAsync(enemyId, pos, rot, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      NetworkedEntity ne1;
      if (this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne1))
        ne1.AsyncObj.SetValue(beObject.gameObject);
      else
        this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, beObject.beUnit).AsyncObj.SetValue(beObject.gameObject);
      NetworkedEntity ne2;
      if (!this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne2))
        return;
      ne2.SetMaxHp(data.Hp);
      ne2.SetHp(data.Hp);
    }));
    if (this._networkedUnitManager.Contains(data.NetworkedId))
      return;
    this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) entityAsync);
    entityAsync.AddLuaDirty(LuaDirty.Hp);
  }

  private void CreateAlliedMsg(S_EntityCreate msg)
  {
    foreach (AlliedUnit unit in (IEnumerable<AlliedUnit>) Singleton<AlliedManager>.GetInstance().GetAllUnit())
    {
      if (!unit.Invalid() && unit.AlliedLevelID == msg.EnemyId)
      {
        bool flag = false;
        foreach (KeyValuePair<int, NetworkedEntity> networkedUnit in this._networkedUnitManager.NetworkedUnits)
        {
          if (networkedUnit.Value.unit == unit)
          {
            flag = true;
            break;
          }
        }
        if (!flag)
        {
          this._networkedUnitManager.RegisterNetworkedUnit(msg.NetworkedId, (BeUnit) unit);
          break;
        }
      }
    }
  }

  private void OnCreateTower(CS_CreateTower msg)
  {
    if (msg.Remove)
    {
      if (this.IsNetIdMine(msg.CreatorNetId))
        return;
      AlliedUnit alliedUnit1 = (AlliedUnit) null;
      foreach (AlliedUnit alliedUnit2 in (IEnumerable<AlliedUnit>) Singleton<AlliedManager>.instance.GetAllUnit())
      {
        if (alliedUnit2.AlliedType == CampType.Tower && (double) Vector3.Distance(alliedUnit2.beObject.GetBeObjectPos(), new Vector3(msg.Pos.X, msg.Pos.Y, msg.Pos.Z)) < 1.0)
        {
          alliedUnit1 = alliedUnit2;
          break;
        }
      }
      alliedUnit1?.SetDead();
    }
    else
    {
      if (this.IsNetIdMine(msg.CreatorNetId))
        return;
      Vector3 bornPos = new Vector3(msg.Pos.X, msg.Pos.Y, msg.Pos.Z);
      Quaternion rot = Quaternion.Euler(msg.Rot.X, msg.Rot.Y, msg.Rot.Z);
      Singleton<AlliedManager>.instance.CreateTowerFromSvr(msg.AlliedEntityId, bornPos, rot, msg.ModBuffLayer);
    }
  }

  private void OnServerDrivenCharEnter(S_CharEnterNotify msg)
  {
    NetworkedEntity networkedEntity1 = this._networkedUnitManager.GetNetworkedEntity(msg.CharNetId);
    if (networkedEntity1 == null || !(networkedEntity1.unit is CharacterUnit))
      return;
    NetworkedEntity networkedEntity2 = this._networkedUnitManager.GetNetworkedEntity(msg.ObjNetId);
    if (networkedEntity2 == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) networkedEntity2.unit, "ServerDrivenAnyCharEnter");
  }

  private void OnDropShow(S_DropShow msg)
  {
    if (msg.DropItems == null)
      return;
    Dictionary<int, int> itemDict = new Dictionary<int, int>();
    foreach (KeyValuePair<int, int> dropItem in msg.DropItems)
    {
      itemDict[dropItem.Key] = dropItem.Value;
      FightDataManager.AddDropAwardItems(dropItem.Key, dropItem.Value);
    }
    GameEntry.Lua.ShowAwardItemTipsByDict(itemDict);
  }

  private void OnHitFlyNotify(CS_HitFlyNotify msg)
  {
    BeUnit unit = this.GetUnit(msg.NetId);
    if (unit == null)
      return;
    MoveData hitFlyRequest = MoveDataExtensions.CreateHitFlyRequest(new Vector3(msg.Data.Velocity.X, msg.Data.Velocity.Y, msg.Data.Velocity.Z), msg.Data.Duration, (LayerMask) msg.Data.StopLayer, (LayerMask) msg.Data.StuckLayer, msg.Data.Gravity, msg.Data.DamageValue);
    if (!(unit is BeAIUnit enemyUnit))
      return;
    Singleton<AIMovementManager>.GetInstance().RequestMovement(enemyUnit, hitFlyRequest);
  }

  private void OnHitFlyAdsorbedNotify(CS_HitFlyAdsorbedNotify msg)
  {
    BeUnit unit = this.GetUnit(msg.NetId);
    BeObject beObject = this.GetUnit(msg.Data.FollowTargetNid)?.beObject;
    if (unit == null || (UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    Vector3 vector3 = new Vector3(msg.Data.Velocity.X, msg.Data.Velocity.Y, msg.Data.Velocity.Z);
    GameObject pointGameObject = beObject.GetPointGameObject(TPSData.PointType.chest);
    MoveData hitFlyAdsorbedData = MoveDataExtensions.CreateHitFlyAdsorbedData(vector3.normalized, (LayerMask) msg.Data.StopLayer, (LayerMask) msg.Data.StuckLayer, msg.Data.Force, msg.Data.Duration, pointGameObject, msg.Data.StickOnGround, msg.Data.HitFlyDuration, msg.Data.AdsorptionInterval, (float) msg.Data.AdsorbMoveDuration, msg.Data.UseRealtimeTarget);
    Singleton<AIMovementManager>.GetInstance().RequestMovement((BeAIUnit) unit, hitFlyAdsorbedData);
  }

  private void OnEnemyRemove(S_EnemyRemove msg)
  {
    foreach (int id in msg.NetworkedId)
    {
      if (this._networkedUnitManager.GetUnit(id) is EnemyUnit unit)
        unit.NoTriggerDying();
    }
  }

  private void OnQuestTagSync(S_QuestTagSync msg)
  {
    for (int index = 0; index < msg.Tags.Count; index += 2)
    {
      int tag1 = msg.Tags[index];
      int tag2 = msg.Tags[index + 1];
      QuestTagSht questTagSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(tag1);
      if (questTagSht != null)
        TagHandle.ChangeTag(questTagSht.QuestTag, tag2, ActionTag.Update);
    }
  }

  public bool CanSendInteractMsg(EntityUnit e) => !this._interactEventFromSvr.Contains(e);

  private void OnSwitchChara(CS_SwitchChara msg)
  {
    int num = int.Parse(msg.PlayerId);
    int characterId = msg.CharacterId;
    if (!this.IsNetIdMine(num))
    {
      PlayerTeam playerTeam = PlayerTeam.test1[num];
      if (!playerTeam.CurPlayer.isDestroyed && !playerTeam.CurPlayer.IsDead)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) playerTeam.CurPlayer, "OnCharacterExitBattle");
        playerTeam.CurPlayer.TryStopSkillAbility(SkillIndex.Skill_N, true);
      }
      playerTeam.SwitchChara(characterId);
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) playerTeam.CurPlayer, "OnCharacterLoginBattle");
      GlobalEvent.DispatchEvent("TeammateSwitchChara", (object) num, (object) this.GetNetworkedId((BeUnit) playerTeam.CurPlayer));
    }
    else
    {
      foreach (CharacterUnit a in Singleton<TeamManager>.instance.AllCharacter)
      {
        if (a.ExcelID == msg.CharacterId)
          GlobalEvent.DispatchEvent("TeammateSwitchChara", (object) num, (object) this.GetNetworkedId((BeUnit) a));
      }
    }
  }

  private void NotifyEntityEvent(S_NotifyEntityEvent msg)
  {
    int entityId = msg.EntityId;
    int eventId = msg.EventId;
    List<EntityUnit> entityUnitList1;
    if (msg.NetworkedId == 0)
    {
      entityUnitList1 = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(entityId);
    }
    else
    {
      entityUnitList1 = new List<EntityUnit>();
      entityUnitList1.Add(this._networkedUnitManager.GetUnit(msg.NetworkedId) as EntityUnit);
    }
    List<EntityUnit> entityUnitList2 = entityUnitList1;
    if (entityUnitList2 == null)
      return;
    foreach (EntityUnit entityUnit in entityUnitList2)
    {
      if (entityUnit != null)
      {
        string str = "";
        if (eventId < 0)
        {
          if (eventId == -6)
          {
            this._interactEventFromSvr.Add(entityUnit);
            entityUnit.OnInteractEventFunc(0);
            this._interactEventFromSvr.Remove(entityUnit);
          }
        }
        else
        {
          switch (eventId)
          {
            case 1:
              str = "EntityUniversalEvent1";
              break;
            case 2:
              str = "EntityUniversalEvent2";
              break;
            case 3:
              str = "EntityUniversalEvent3";
              break;
            case 4:
              str = "EntityUniversalEvent4";
              break;
            case 5:
              str = "EntityUniversalEvent5";
              break;
            case 6:
              str = "EntityUniversalEvent6";
              break;
            case 7:
              str = "EntityUniversalEvent7";
              break;
            case 8:
              str = "EntityUniversalEvent8";
              break;
            case 59:
              str = "EntitySpawnerEvent1";
              break;
            case 60:
              str = "EntityUniversalEvent2";
              break;
            case 61:
              str = "EntityUniversalEvent3";
              break;
            case 62:
              str = "EntityUniversalEvent4";
              break;
            case 63 /*0x3F*/:
              str = "EntityUniversalEvent5";
              break;
            case 64 /*0x40*/:
              str = "EntityUniversalEvent6";
              break;
            default:
              LogManager.LogError($"未实现派发事件类型QuestEntityUniversalEvent{eventId}");
              break;
          }
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) entityUnit, str, 0, 0, 0, 0, 0);
        }
      }
    }
  }

  private void OnShieldDataSync(CS_ShieldDataSync msg)
  {
  }

  private void BindEntityUnit(S_InteractiveUnitBind data)
  {
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.GetInstance().GetAllUnit();
    EntityUnit unit = (EntityUnit) null;
    foreach (EntityUnit entityUnit in (IEnumerable<EntityUnit>) allUnit)
    {
      if (entityUnit.linkInteractiveUnit != null)
      {
        if (entityUnit.linkInteractiveUnit.Id4BindNetworkedUnit == data.Id4BindNetworkedUnit && entityUnit.ExcelID == data.InteractiveId)
        {
          unit = entityUnit;
          break;
        }
      }
      else if (entityUnit.Id4BindNetworkedUnit == data.Id4BindNetworkedUnit)
      {
        unit = entityUnit;
        break;
      }
    }
    if (unit == null)
      return;
    NetworkedEntity networkedEntity = this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) unit);
    networkedEntity?.AsyncObj.SetValue(unit.beObject.gameObject);
    networkedEntity?.SetMaxHp(data.Hp);
    networkedEntity?.SetHp(data.Hp);
    unit.AddLuaDirty(LuaDirty.Hp);
  }

  private void BindInteractiveUnit(S_InteractiveUnitBind data)
  {
    IReadOnlyList<InteractiveUnit> allUnit = Singleton<InteractiveManager>.GetInstance().GetAllUnit();
    InteractiveUnit unit = (InteractiveUnit) null;
    foreach (InteractiveUnit interactiveUnit in (IEnumerable<InteractiveUnit>) allUnit)
    {
      if (interactiveUnit.Id4BindNetworkedUnit == data.Id4BindNetworkedUnit)
      {
        unit = interactiveUnit;
        break;
      }
    }
    if (unit == null)
      return;
    NetworkedEntity networkedEntity = this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) unit);
    networkedEntity.AsyncObj.SetValue(unit.beObject.gameObject);
    networkedEntity.SetMaxHp(data.Hp);
    networkedEntity.SetHp(data.Hp);
    unit.AddLuaDirty(LuaDirty.Hp);
  }

  private void On_InteractionUnitBind(S_InteractiveUnitBind data)
  {
    if (data.EntityType == SCreateEntityType.Entity)
    {
      this.BindEntityUnit(data);
    }
    else
    {
      if (data.EntityType != SCreateEntityType.Interaction)
        return;
      this.BindInteractiveUnit(data);
    }
  }

  private void On_EntityCreate(S_EntityCreate data)
  {
    int result;
    if (int.TryParse(data.AiHost, out result) && this.IsNetIdMine(result))
      RoomManagerDemo.AiOnThisMachine.Add(data.NetworkedId);
    if (data.EntityType == SCreateEntityType.Enemy)
      this.CreateEnemyMsg(data);
    else if (data.EntityType == SCreateEntityType.Interaction)
      this.CreateInteractionMsg(data);
    else if (data.EntityType == SCreateEntityType.Entity)
    {
      this.CreateEntityMsg(data);
    }
    else
    {
      if (data.EntityType != SCreateEntityType.Allied)
        return;
      this.CreateAlliedMsg(data);
    }
  }

  private void On_EntityStatus(S_EntityStatus data)
  {
    NetworkedEntity ne;
    if (!this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne))
      return;
    ne.SetHp(data.Hp);
    if (data.MaxHp > 0)
      ne.SetMaxHp(data.MaxHp);
    if (!(ne.unit is EnemyUnit unit) || data.AttachPointHp == null || data.AttachPointHp.Count <= 0)
      return;
    BeAttachPointUnit[] attachPoints = unit.GetAttachPoints();
    if (LinqExtensions.IsNullOrEmpty<BeAttachPointUnit>((IList<BeAttachPointUnit>) attachPoints))
      return;
    foreach (KeyValuePair<int, int> keyValuePair in data.AttachPointHp)
    {
      int num1;
      int index;
      keyValuePair.Deconstruct(out num1, out index);
      int num2 = num1;
      int num3 = index;
      BeAttachPointUnit[] beAttachPointUnitArray = attachPoints;
      for (index = 0; index < beAttachPointUnitArray.Length; ++index)
      {
        BeAttachPointUnit beAttachPointUnit = beAttachPointUnitArray[index];
        if (beAttachPointUnit.ExcelID == num2)
          beAttachPointUnit.NetSetHp((float) num3);
      }
    }
  }

  private void OnEntityDestroy(S_EntityDestroy data)
  {
    if (!string.IsNullOrEmpty(data.PlayerId) && !(data.PlayerId == Singleton<CharacterManager>.instance.accountData.uid))
      return;
    if (this._networkedUnitManager.TryGetValue(data.NetworkedId, out NetworkedEntity _))
    {
      this._networkedUnitManager.DestroyUnit(data.NetworkedId);
    }
    else
    {
      if (data.FallbackEntityId <= 0)
        return;
      EntityUnit unitByExcelId = Singleton<EntityManager>.GetInstance().GetUnitByExcelID(data.FallbackEntityId);
      if (unitByExcelId == null || unitByExcelId.isDestroyed)
        return;
      unitByExcelId.OnDestroy();
      EntityExtension.HideEntityWithLoading(unitByExcelId.UID);
    }
  }

  private void OnSettleStatus(S_SettleStatus data)
  {
    if (Singleton<LevelManager>.instance.levelSht.IsAsynchronousEvacuation == 1)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("AddEndlessWave");
    }
    else
    {
      int num = this.StateMachine.SettleStatus == null ? 1 : (this.StateMachine.SettleStatus.Deadline != data.Deadline ? 1 : 0);
      this.StateMachine.SettleStatus = data;
      if (num != 0)
      {
        if (Singleton<LevelManager>.instance.levelSht.LevelType == LevelType.Endless)
        {
          if (FightDataManager.GameState == TPS.RunTime.Battle.GameState.GamePass)
            return;
          FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.EndlessWaveContinue, true);
        }
        else
          Timing.CallDelayed(0.2f, (Action) (() => FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass, true)));
      }
      GlobalEvent.DispatchEvent("MultiplayerBattleEndEvent", (object) data);
    }
  }

  private void OnAsyncSettleNotify(S_AsyncSettleNotify data)
  {
    GlobalEvent.DispatchEvent("EvacuateChangeInfoEvent", (object) data);
  }

  private void OnAddOrRemoveBuff(S_AddOrRemoveBuff data)
  {
    NetworkedEntity networkedEntity = this._networkedUnitManager.GetNetworkedEntity(data.NetworkedId);
    if (networkedEntity == null)
      return;
    BeUnit unit = networkedEntity.unit;
    if (unit is EnemyUnit enemyUnit)
    {
      if (!enemyUnit.IsInitialized)
        enemyUnit.MultiplayerAddBuff += new Action(Exec);
      else
        Exec();
    }
    else if (GameEntry.Entity.IsLoadingEntity(unit.UID))
      unit.SuccessCallBack += (TPS.RunTime.CreateBeObjectSuccessCallback) (_ => Exec());
    else
      Exec();

    void Exec()
    {
      BeUnit originalCreator = (BeUnit) null;
      if (data.CreatorNetId != 0)
        originalCreator = this.GetUnit(data.CreatorNetId);
      if (data.Type == 1)
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) unit, data.BuffId, data.Layer, originalCreator: originalCreator, isFromServer: true);
      else if (data.Layer == 0)
        Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) unit, data.BuffId);
      else
        Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) unit, data.BuffId, data.Layer);
    }
  }

  private void On_BtActionChange(CS_BtActionChange data)
  {
    if (RoomManagerDemo.IsAiOnThisMachine(data.NetworkedId))
      return;
    int nodeId = data.NodeId;
    NetworkedEntity ne;
    if (!this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne) || ne.unit.Invalid() || ne.unit is AlliedUnit)
      return;
    if (data.IsEnd)
      Singleton<NetworkedBehaviorTreeManager>.instance.RmActiveNode(data.NetworkedId, nodeId);
    else
      Singleton<NetworkedBehaviorTreeManager>.instance.AddActiveNode(data.NetworkedId, nodeId);
  }

  private void On_MonsterMove(CS_MonsterMove data)
  {
    NetworkedEntity ne;
    if (data == null || RoomManagerDemo.IsAiOnThisMachine(data.NetworkedId) || !this._networkedUnitManager.TryGetValue(data.NetworkedId, out ne))
      return;
    Vector3 curPos = new Vector3(data.X, data.Y, data.Z);
    Vector3 rot = new Vector3(data.Rx, data.Ry, data.Rz);
    Vector3 dest = new Vector3(data.RichAiDestX, data.RichAiDestY, data.RichAiDestZ);
    ne.UpdatePos(dest, curPos, rot, data.RichAiSpeed);
  }

  public void OnBtSharedVar(CS_BtSharedVar msg) => this.OnSyncSharedVar(msg.Var);

  public void OnAiHostChange(S_AiHostChange msg)
  {
    if (RoomManagerDemo.AiOnThisMachine.Contains(msg.NetworkedId))
    {
      if (!(msg.AiHost != Singleton<CharacterManager>.instance.accountData.uid))
        return;
      RoomManagerDemo.AiOnThisMachine.Remove(msg.NetworkedId);
      Singleton<NetworkedBehaviorTreeManager>.instance.Stop(msg.NetworkedId);
    }
    else
    {
      if (!(msg.AiHost == Singleton<CharacterManager>.instance.accountData.uid))
        return;
      RoomManagerDemo.AiOnThisMachine.Add(msg.NetworkedId);
      Singleton<NetworkedBehaviorTreeManager>.instance.Run(msg.NetworkedId);
    }
  }

  private void On_QuestMonitorEvent(CS_QuestMonitorEvent data)
  {
    if (!string.IsNullOrEmpty(data.Player) && data.Player != Singleton<CharacterManager>.instance.accountData.uid)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>(((MonitorName) data.MonitorNameEnum).ToString(), data.Val1, data.Val2, 0, 0, 0);
  }

  private void OnFuck(SubPlayerActionFuck data)
  {
    if (data.K == 0)
      return;
    int k = data.K;
  }

  private void OnServerDrop(S_CreateDrop data)
  {
    if (data.ToPlayerId != Singleton<CharacterManager>.instance.accountData.uid)
      return;
    Vector3 pos = new Vector3(data.Pos.X, data.Pos.Y, data.Pos.Z);
    int dropEntityId = data.DropEntityId;
    int fromNetworkedId = data.FromNetworkedId;
    if (fromNetworkedId == 0)
      return;
    BeUnit unit = this._networkedUnitManager.GetUnit(fromNetworkedId);
    if (data.DropItemId > 0)
    {
      EntityUnit entityAsync = Singleton<EntityManager>.GetInstance().CreateEntityAsync(dropEntityId, pos, Quaternion.identity, userdata: (object) new Tuple<int, int>(data.DropItemId, data.DropItemNum));
      this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) entityAsync);
    }
    else
    {
      EntityUnit entityAsync = Singleton<EntityManager>.GetInstance().CreateEntityAsync(dropEntityId, pos, Quaternion.identity, unit.beObject);
      this._networkedUnitManager.RegisterNetworkedUnit(data.NetworkedId, (BeUnit) entityAsync);
    }
  }

  private void OnGameStateChange(S_GameStateChange data)
  {
    this.RoomGameState = data.State;
    if (data.State == S_GameStateChange.Types.GameState.Start)
    {
      if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !(GameEntry.Procedure.CurrentProcedure is ProcedureBattle currentProcedure))
        return;
      currentProcedure.CombatReadiness();
      GlobalEvent.DispatchEvent("GameStart");
      foreach (CharacterUnit characterUnit in Singleton<TeamManager>.instance.AllCharacter)
      {
        if (characterUnit is SelfUnit selfUnit)
          selfUnit.TrySyncAttrsToSvr();
      }
    }
    else
    {
      if (data.State != S_GameStateChange.Types.GameState.Fail)
        return;
      QuestEvent.DefeatByServer(new ValuePars());
    }
  }

  private void OnInteractionTaskStayTimeEvent(S_InteractionTaskStayTimeEvent data)
  {
    if (Singleton<EntityManager>.GetInstance().GetUnitByExcelID(data.EntityId) == null)
    {
      this.InteractionTaskStayTimeEventType[data.EntityId] = data.EventType;
      Timing.CallDelayed(1f, (Action) (() =>
      {
        int num;
        if (!this.InteractionTaskStayTimeEventType.TryGetValue(data.EntityId, out num))
          return;
        this.InteractionTaskStayTimeEventType.Remove(data.EntityId);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) data.EntityId, "MultiplayerTaskStayTimeEvent", num, data.EntityId);
      }));
    }
    else
    {
      if (this.InteractionTaskStayTimeEventType.ContainsKey(data.EntityId))
        this.InteractionTaskStayTimeEventType.Remove(data.EntityId);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) data.EntityId, "MultiplayerTaskStayTimeEvent", data.EventType, data.EntityId);
    }
  }

  private void OnInteractionTaskDiggingEvent(S_InteractionTaskDiggingEvent data)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int>((object) data.EntityId, "MultiplayerTaskDiggineEvent", data.EventType, data.EntityId, data.CurDigginTime);
  }

  private void OnEndlessNextQuest(S_EndlessNextQuest data)
  {
    if (data.QuestId == 0)
      return;
    Singleton<QuestManager>.instance.MultiplayerEndlessNextTurnQuest(data.QuestId);
  }

  private void OnOpenQuest(S_OpenQuest msg)
  {
    if (msg.QuestId == 0)
      return;
    if (!string.IsNullOrEmpty(msg.PlayerId) && !(msg.PlayerId == Singleton<CharacterManager>.instance.accountData.uid))
      return;
    Singleton<QuestManager>.instance.MultiplayerOpenQuestByServer(msg.QuestId);
  }

  private void OnTagThresholdEvent(S_TagThresholdEvent msg)
  {
    if (msg.MonitorId > 0)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>("QuestStepResetCountdown", msg.MonitorId, msg.Val);
    else
      GlobalEvent.DispatchEvent("MpQuestTagThresholdEvent", (object) Math.Abs(msg.MonitorId), (object) msg.Val);
  }

  public bool IsInTeam() => this.CharaCampMapField != null && this.CharaCampMapField.Count > 1;

  private void OnCharaCampMsg(S_CharCamp camp)
  {
  }

  private void OnPlayerLeave(S_PlayerLeave camp)
  {
    if (camp.PlayerId == Singleton<CharacterManager>.instance.accountData.uid)
    {
      if (camp.Reason == 1)
        return;
      this.SendExitRoom();
      LuaCSharpBridgeUtil.ShowTips("您已掉线", true, TipType.Tips, (Action) (() =>
      {
        LuaCSharpBridgeUtil.LeaveCityToMainCity();
        Singleton<QuestManager>.instance.ClearAllQuest();
      }), (Action) null);
    }
    else
    {
      int num = int.Parse(camp.PlayerId);
      if (this.CharaCampMapField != null)
        this.CharaCampMapField.TryGetValue(num, out int _);
      if (!this.isInMultiplayerBattle)
        return;
      this.DeleteUnitMsg(num);
    }
  }

  private void OnEndlessWillLeave(S_EndlessWillLeave msg)
  {
    if (msg.PlayerId == Singleton<CharacterManager>.instance.accountData.uid)
    {
      foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) this._networkedUnitManager.GetAllCharacter())
      {
        if (!characterUnit.IsLocalPlayer())
          this.DeleteUnitMsg(this.GetNetworkedId((BeUnit) characterUnit));
      }
      if (Singleton<LevelManager>.instance.levelSht.IsAsynchronousEvacuation == 1)
        return;
      if (this.StateMachine.SettleStatus == null)
        this.StateMachine.SettleStatus = new S_SettleStatus();
      this.StateMachine.SettleStatus.Deadline = msg.Reason;
      Timing.CallDelayed(1.1f, (Action) (() =>
      {
        this.StateMachine.EndlessVoteCompleted = true;
        Singleton<FightCalculateService>.instance.ExitEndlessStage();
        FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass, true);
      }));
    }
    else
    {
      if (!this.isInMultiplayerBattle)
        return;
      int uid = int.Parse(msg.PlayerId);
      this.DeleteUnitMsg(RoomManagerDemo.GetPrimaryCharacterNetId(uid));
      this.DeleteUnitMsg(RoomManagerDemo.GetSecondaryCharacterNetId(uid));
    }
  }

  private void OnPlayerDeadNotify(S_PlayerDead msg)
  {
    int remainCount = msg.RemainCount;
    long willDieTimestamp = msg.WillDieTimestamp;
    if (!this.IsNetIdMine(msg.NetworkedId))
      return;
    GlobalEvent.DispatchEvent("MultiplayerSelfDeadEvent", (object) msg);
    Singleton<SkillUIManager>.GetInstance().SetOnlineDeadUIActive(false);
  }

  private void OnCharaDeadNotify(S_CharaDead msg)
  {
    if (!(this._networkedUnitManager.GetUnit(msg.NetworkedId) is CharacterUnit unit))
      return;
    if (msg.RealDead)
    {
      unit.SetRealDead();
      unit.ServerMarkDemiDead = false;
      unit.ServerMarkDead = true;
    }
    else
    {
      unit.SetDemiDead();
      unit.ServerMarkDemiDead = true;
      unit.ServerMarkDead = false;
    }
  }

  private void OnResurrection(CS_Resurrection msg)
  {
    int networkedId = msg.NetworkedId;
    int primaryCharacterNetId = RoomManagerDemo.GetPrimaryCharacterNetId(networkedId);
    int secondaryCharacterNetId = RoomManagerDemo.GetSecondaryCharacterNetId(networkedId);
    CharacterUnit unit1 = this._networkedUnitManager.GetUnit(primaryCharacterNetId) as CharacterUnit;
    CharacterUnit unit2 = this._networkedUnitManager.GetUnit(secondaryCharacterNetId) as CharacterUnit;
    if (!msg.Ok)
      return;
    if (unit1 != null)
    {
      unit1.ServerMarkDemiDead = false;
      unit1.ServerMarkDead = false;
      unit1.Resurrect();
    }
    if (unit2 == null)
      return;
    unit2.ServerMarkDemiDead = false;
    unit2.ServerMarkDead = false;
    unit2.Resurrect();
  }

  private void OnClientReportAttr(C_ReportAttr msg)
  {
    BeUnit unit = this.GetUnit(msg.NetworkedId);
    if (unit == null || !(unit is PlayerUnit playerUnit))
      return;
    for (int index = 0; index < msg.Attrs.Count; index += 2)
    {
      if (msg.Attrs[index] >= 0)
      {
        AttributeType attr1 = (AttributeType) msg.Attrs[index];
        int attr2 = msg.Attrs[index + 1];
        switch (attr1)
        {
          case AttributeType.MaxHp:
          case AttributeType.CurHp:
            playerUnit.SetAttrValue(attr1, (float) attr2);
            continue;
          case AttributeType.ExpRate:
            continue;
          default:
            int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType((int) attr1));
            float num = attr2.FromPrecision(precisionLevel);
            playerUnit.SetAttrValue(attr1, num);
            continue;
        }
      }
    }
  }

  private void OnReportModSkill(CS_ReportModBuffAndSkillLv msg)
  {
    BeUnit unit = this.GetUnit(msg.NetworkedId);
    if (unit == null || !(unit is PlayerUnit playerUnit))
      return;
    playerUnit.modLvDic = ((IEnumerable<KeyValuePair<int, int>>) msg.ModBuffs).ToDictionary<KeyValuePair<int, int>, int, int>((Func<KeyValuePair<int, int>, int>) (x => x.Key), (Func<KeyValuePair<int, int>, int>) (x => x.Value));
    foreach (KeyValuePair<int, int> modBuff in msg.ModBuffs)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(modBuff.Key);
      if (modSht != null && modSht.ModBuff > 0)
      {
        playerUnit.SetBuff2ModDict(new Dictionary<int, int>()
        {
          {
            modSht.ID,
            1
          }
        });
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) playerUnit, modSht.ModBuff, originalCreator: (BeUnit) playerUnit);
      }
    }
  }

  private void OnMonsterFalterEvent(CS_FalterEvent msg)
  {
    BeUnit unit = this._networkedUnitManager.GetUnit(msg.NetworkedId);
    if (unit == null || unit.Invalid())
      return;
    switch (msg.EventType)
    {
      case 1:
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) unit, "OnBeginFalter");
        break;
      case 2:
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) unit, "OnFalterEnd");
        break;
      case 3:
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) unit, "OnEnemyBeginFalter");
        break;
    }
  }

  public bool IsEndlessVoteCompleted() => this.StateMachine.EndlessVoteCompleted;

  public void SetEvacuationSettlement()
  {
    if (this.StateMachine != null)
      this.StateMachine.EndlessVoteCompleted = true;
    FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GamePass, true);
  }

  public void SetCharaCampMapField(Dictionary<int, int> charaCampMapField)
  {
    if (charaCampMapField == null || charaCampMapField.Count == 0)
    {
      if (this.CharaCampMapField == null)
        return;
      for (int index = this.CharaCampMapField.Keys.Count - 1; index >= 0; --index)
      {
        int num = this.CharaCampMapField.Keys.ElementAt<int>(index);
        if (!this.IsNetIdMine(num))
          this.CharaCampMapField.Remove(num);
      }
    }
    else
      this.CharaCampMapField = charaCampMapField;
  }

  public void DeleteCharaCamp(int uid)
  {
    if (this.IsNetIdMine(uid))
    {
      this.SetCharaCampMapField((Dictionary<int, int>) null);
    }
    else
    {
      if (this.CharaCampMapField == null || !this.CharaCampMapField.ContainsKey(uid))
        return;
      this.CharaCampMapField.Remove(uid);
    }
  }

  public bool TryGetCamp(BeUnit beUnit, out BeUnitCamp camp)
  {
    camp = BeUnitCamp.None;
    if (this.campCache.TryGetValue(beUnit, out camp))
      return true;
    if (this.CharaCampMapField == null)
      return false;
    switch (beUnit)
    {
      case CharacterUnit _:
        if (!this.TryGetCampByNid(RoomManagerDemo.GetPlayerIdByCharaNetworkedId(this.GetNetworkedId(beUnit)), out camp))
          return false;
        this.campCache.Add(beUnit, camp);
        return true;
      case AlliedUnit _:
        if (beUnit.OriginalCreator is CharacterUnit && this.TryGetCampByNid(RoomManagerDemo.GetPlayerIdByCharaNetworkedId(this.GetNetworkedId(beUnit.OriginalCreator)), out camp))
        {
          this.campCache.Add(beUnit, camp);
          return true;
        }
        break;
    }
    return false;
  }

  private static RoomManagerDemo.SharedVarType GetSharedVarType(object value)
  {
    switch (value)
    {
      case null:
        return RoomManagerDemo.SharedVarType.None;
      case BeUnit _:
        return RoomManagerDemo.SharedVarType.BeUnit;
      case Transform _:
        return RoomManagerDemo.SharedVarType.Transform;
      case GameObject _:
        return RoomManagerDemo.SharedVarType.GameObject;
      case Vector3 _:
        return RoomManagerDemo.SharedVarType.Vector3;
      case string _:
        return RoomManagerDemo.SharedVarType.String;
      case int _:
        return RoomManagerDemo.SharedVarType.Int;
      case SharedBeUnit _:
        return RoomManagerDemo.SharedVarType.SharedBeUnit;
      case bool _:
        return RoomManagerDemo.SharedVarType.Boolean;
      case float _:
        return RoomManagerDemo.SharedVarType.Float;
      default:
        LogManager.LogError($"SharedVarType not found for {value.GetType()}");
        return RoomManagerDemo.SharedVarType.None;
    }
  }

  private bool TryGetCampByNid(int nid, out BeUnitCamp camp)
  {
    camp = BeUnitCamp.None;
    int num;
    if (!this.CharaCampMapField.TryGetValue(nid, out num))
    {
      string str = "";
      foreach (KeyValuePair<int, int> keyValuePair in this.CharaCampMapField)
      {
        string[] strArray = new string[5]
        {
          str,
          null,
          null,
          null,
          null
        };
        int key = keyValuePair.Key;
        strArray[1] = key.ToString();
        strArray[2] = " ";
        key = keyValuePair.Value;
        strArray[3] = key.ToString();
        strArray[4] = " ";
        str = string.Concat(strArray);
      }
      return false;
    }
    switch (num)
    {
      case 0:
        camp = BeUnitCamp.Character1;
        return true;
      case 1:
        camp = BeUnitCamp.Character2;
        return true;
      case 2:
        camp = BeUnitCamp.Character3;
        return true;
      default:
        return false;
    }
  }

  private void LogSharedVar(string owner, string name, string type, string info)
  {
  }

  private void OnSyncSharedVar(BtSharedVar msg)
  {
    if (RoomManagerDemo.IsAiOnThisMachine(msg.NetworkedId) || msg.NetworkedId == 0)
      return;
    NetworkedEntity networkedEntity1 = this._networkedUnitManager.GetNetworkedEntity(msg.NetworkedId);
    if (networkedEntity1 == null || networkedEntity1.unit.beObject.IsNull() || networkedEntity1.unit.beObject.gameObject.IsNull())
      return;
    GameObject gameObject = networkedEntity1.unit.beObject.gameObject;
    if (networkedEntity1.unit is AlliedUnit)
      return;
    Behavior component = gameObject.GetComponent<Behavior>();
    if (msg.Type == 0)
      component.SetVariableValue(msg.Name, (object) null);
    else if (msg.Type == 6)
      component.SetVariableValue(msg.Name, (object) msg.IntValue);
    else if (msg.Type == 5)
      component.SetVariableValue(msg.Name, (object) msg.StringValue);
    else if (msg.Type == 4)
    {
      Vector3 vector3 = new Vector3(msg.V3X, msg.V3Y, msg.V3Z);
      component.SetVariableValue(msg.Name, (object) vector3);
    }
    else if (msg.Type == 3)
    {
      NetworkedEntity networkedEntity2 = this._networkedUnitManager.GetNetworkedEntity(msg.IntValue);
      if (networkedEntity2 == null || !((UnityEngine.Object) networkedEntity2.unit.beObject != (UnityEngine.Object) null))
        return;
      if (!((UnityEngine.Object) networkedEntity2.unit.beObject.gameObject != (UnityEngine.Object) null))
        return;
      try
      {
        component.SetVariableValue(msg.Name, (object) networkedEntity2.unit.beObject.gameObject);
      }
      catch (Exception ex)
      {
        string str = !((UnityEngine.Object) networkedEntity2.unit.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) networkedEntity2.unit.beObject.gameObject != (UnityEngine.Object) null) ? "null" : networkedEntity2.unit.beObject.gameObject.name;
        LogManager.LogError($"联机 SetVariableValue {msg.Name} {str} {ex}");
      }
    }
    else if (msg.Type == 2)
    {
      NetworkedEntity networkedEntity3 = this._networkedUnitManager.GetNetworkedEntity(msg.IntValue);
      if (networkedEntity3 == null || !((UnityEngine.Object) networkedEntity3.unit.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) networkedEntity3.unit.beObject.gameObject != (UnityEngine.Object) null))
        return;
      component.SetVariableValue(msg.Name, (object) networkedEntity3.unit.beObject.transform);
    }
    else if (msg.Type == 1)
    {
      NetworkedEntity networkedEntity4 = this._networkedUnitManager.GetNetworkedEntity(msg.IntValue);
      if (networkedEntity4 == null || !((UnityEngine.Object) networkedEntity4.unit.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) networkedEntity4.unit.beObject.gameObject != (UnityEngine.Object) null))
        return;
      component.SetVariableValue(msg.Name, (object) networkedEntity4.unit);
    }
    else if (msg.Type == 7)
    {
      NetworkedEntity networkedEntity5 = this._networkedUnitManager.GetNetworkedEntity(msg.IntValue);
      if (networkedEntity5 == null || !((UnityEngine.Object) networkedEntity5.unit.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) networkedEntity5.unit.beObject.gameObject != (UnityEngine.Object) null))
        return;
      SharedBeUnit sharedBeUnit = new SharedBeUnit();
      sharedBeUnit.SetValue((object) networkedEntity5.unit);
      component.SetVariableValue(msg.Name, (object) sharedBeUnit);
    }
    else if (msg.Type == 8)
    {
      component.SetVariableValue(msg.Name, (object) msg.BoolValue);
    }
    else
    {
      if (msg.Type != 9)
        return;
      component.SetVariableValue(msg.Name, (object) msg.V3X);
    }
  }

  private void OnInputData(CS_InputData data)
  {
    if (this.IsNetIdMine(data.NetworkedId))
      return;
    VirtualInputManager.AddFrameInput(PlayerTeam.test1[data.NetworkedId], (Action<InputFrameData>) (receiver => InputFrameData.FromPb(data, receiver)));
  }

  public void AddActionEvent<T>(Action<T> foo) where T : IMessage
  {
    this.ActionMsgDic.Add(typeof (T), (Action<IMessage>) (m => foo((T) m)));
  }

  public void DispatchActionEvent<T>(T msg) where T : IMessage
  {
    Action<IMessage> action;
    if (!this.ActionMsgDic.TryGetValue(msg.GetType(), out action))
      return;
    action((IMessage) msg);
  }

  public void RegisterActionMsg()
  {
    this.AddActionEvent<SubPlayerActionFuck>(new Action<SubPlayerActionFuck>(this.OnFuck));
    this.AddActionEvent<CS_InputData>(new Action<CS_InputData>(this.OnInputData));
    this.AddActionEvent<S_EntityCreate>(new Action<S_EntityCreate>(this.On_EntityCreate));
    this.AddActionEvent<S_InteractiveUnitBind>(new Action<S_InteractiveUnitBind>(this.On_InteractionUnitBind));
    this.AddActionEvent<S_EntityStatus>(new Action<S_EntityStatus>(this.On_EntityStatus));
    this.AddActionEvent<CS_BtActionChange>(new Action<CS_BtActionChange>(this.On_BtActionChange));
    this.AddActionEvent<CS_MonsterMove>(new Action<CS_MonsterMove>(this.On_MonsterMove));
    this.AddActionEvent<CS_BtSharedVar>(new Action<CS_BtSharedVar>(this.OnBtSharedVar));
    this.AddActionEvent<S_AiHostChange>(new Action<S_AiHostChange>(this.OnAiHostChange));
    this.AddActionEvent<CS_QuestMonitorEvent>(new Action<CS_QuestMonitorEvent>(this.On_QuestMonitorEvent));
    this.AddActionEvent<S_CreateDrop>(new Action<S_CreateDrop>(this.OnServerDrop));
    this.AddActionEvent<S_GameStateChange>(new Action<S_GameStateChange>(this.OnGameStateChange));
    this.AddActionEvent<S_EntityDestroy>(new Action<S_EntityDestroy>(this.OnEntityDestroy));
    this.AddActionEvent<S_AddOrRemoveBuff>(new Action<S_AddOrRemoveBuff>(this.OnAddOrRemoveBuff));
    this.AddActionEvent<S_SettleStatus>(new Action<S_SettleStatus>(this.OnSettleStatus));
    this.AddActionEvent<S_AsyncSettleNotify>(new Action<S_AsyncSettleNotify>(this.OnAsyncSettleNotify));
    this.AddActionEvent<S_InteractionTaskStayTimeEvent>(new Action<S_InteractionTaskStayTimeEvent>(this.OnInteractionTaskStayTimeEvent));
    this.AddActionEvent<S_InteractionTaskDiggingEvent>(new Action<S_InteractionTaskDiggingEvent>(this.OnInteractionTaskDiggingEvent));
    this.AddActionEvent<S_EndlessNextQuest>(new Action<S_EndlessNextQuest>(this.OnEndlessNextQuest));
    this.AddActionEvent<S_CharCamp>(new Action<S_CharCamp>(this.OnCharaCampMsg));
    this.AddActionEvent<S_PlayerLeave>(new Action<S_PlayerLeave>(this.OnPlayerLeave));
    this.AddActionEvent<S_EndlessWillLeave>(new Action<S_EndlessWillLeave>(this.OnEndlessWillLeave));
    this.AddActionEvent<CS_ReportModBuffAndSkillLv>(new Action<CS_ReportModBuffAndSkillLv>(this.OnReportModSkill));
    this.AddActionEvent<C_ReportAttr>(new Action<C_ReportAttr>(this.OnClientReportAttr));
    this.AddActionEvent<CS_Resurrection>(new Action<CS_Resurrection>(this.OnResurrection));
    this.AddActionEvent<S_PlayerDead>(new Action<S_PlayerDead>(this.OnPlayerDeadNotify));
    this.AddActionEvent<S_CharaDead>(new Action<S_CharaDead>(this.OnCharaDeadNotify));
    this.AddActionEvent<CS_FalterEvent>(new Action<CS_FalterEvent>(this.OnMonsterFalterEvent));
    this.AddActionEvent<S_OpenQuest>(new Action<S_OpenQuest>(this.OnOpenQuest));
    this.AddActionEvent<S_TagThresholdEvent>(new Action<S_TagThresholdEvent>(this.OnTagThresholdEvent));
    this.AddActionEvent<CS_CreateTower>(new Action<CS_CreateTower>(this.OnCreateTower));
    this.AddActionEvent<S_CharEnterNotify>(new Action<S_CharEnterNotify>(this.OnServerDrivenCharEnter));
    this.AddActionEvent<S_DropShow>(new Action<S_DropShow>(this.OnDropShow));
    this.AddActionEvent<CS_ShieldDataSync>(new Action<CS_ShieldDataSync>(this.OnShieldDataSync));
    this.AddActionEvent<CS_HitFlyNotify>(new Action<CS_HitFlyNotify>(this.OnHitFlyNotify));
    this.AddActionEvent<CS_HitFlyAdsorbedNotify>(new Action<CS_HitFlyAdsorbedNotify>(this.OnHitFlyAdsorbedNotify));
    this.AddActionEvent<S_EnemyRemove>(new Action<S_EnemyRemove>(this.OnEnemyRemove));
    this.AddActionEvent<S_QuestTagSync>(new Action<S_QuestTagSync>(this.OnQuestTagSync));
    this.AddActionEvent<S_NotifyEntityEvent>(new Action<S_NotifyEntityEvent>(this.NotifyEntityEvent));
    this.AddActionEvent<CS_SwitchChara>(new Action<CS_SwitchChara>(this.OnSwitchChara));
    this.AddActionEvent<S_ExpRateNotify>(new Action<S_ExpRateNotify>(this.OnExpRateNotify));
    this.AddActionEvent<S_GameStart>(new Action<S_GameStart>(this.OnGameStart));
    this.AddActionEvent<S_EnemyGroupThreatBox>(new Action<S_EnemyGroupThreatBox>(this.OnEnemyGroupThreatBoxInit));
    this.AddActionEvent<S_PickUpDrop>(new Action<S_PickUpDrop>(this.OnPickupDrop));
    this.AddActionEvent<S_UnitDead>(new Action<S_UnitDead>(this.OnUnitDead));
  }

  public void UnRegisterActionMsg() => this.ActionMsgDic.Clear();

  public bool TrySendReportAttr(BeUnit unit, AttributeType attr)
  {
    C_ReportAttr msg = new C_ReportAttr();
    msg.NetworkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(unit);
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType((int) attr));
    switch (attr)
    {
      case AttributeType.MaxHp:
        float attrValue1 = unit.GetAttrValue(attr, AttributeStateType.Final, false);
        msg.Attrs.Add((int) attr);
        msg.Attrs.Add((int) attrValue1);
        IBeUnitAttr attr1 = unit.Attr;
        msg.Attrs.Add(-(int) attr);
        msg.Attrs.Add((int) attr1.CalValue((int) attr, AttributeStateType.Base));
        RoomManagerDemo.SendMultiplayerWaitingMsg<C_ReportAttr>(msg);
        break;
      case AttributeType.CurEnergy:
        float attrValue2 = unit.GetAttrValue(attr, AttributeStateType.Final, false);
        msg.Attrs.Add((int) attr);
        msg.Attrs.Add(attrValue2.ToPrecision(precisionLevel));
        RoomManagerDemo.SendMultiplayerWaitingMsg<C_ReportAttr>(msg);
        break;
      case AttributeType.ExpRate:
        float attrValue3 = unit.GetAttrValue(attr, AttributeStateType.Final, false);
        msg.Attrs.Add((int) attr);
        msg.Attrs.Add((int) ((double) attrValue3 * 100.0));
        RoomManagerDemo.SendMultiplayerWaitingMsg<C_ReportAttr>(msg);
        break;
    }
    return false;
  }

  public List<int> GetAlertLevelBuffMods() => this.alertLevelBuffMods;

  private void OnExpRateNotify(S_ExpRateNotify msg)
  {
    GlobalEvent.DispatchEvent("MultiplayerExpRateChange", (object) msg.Rate);
  }

  private void OnGameStart(S_GameStart msg) => Opsive.Shared.Events.EventHandler.ExecuteEvent("GameStart");

  private void OnEnemyGroupThreatBoxInit(S_EnemyGroupThreatBox msg)
  {
    this.multiplayerEnemyThreatBoxes = new List<RORMultiplayerEnemyGroupSpawner>();
    for (int index = 0; index < msg.Boxes.Count; index += 3)
    {
      MultiplayerEnemyThreatBox boxConf = new MultiplayerEnemyThreatBox()
      {
        Center = new Vector3(msg.Boxes[index].X, msg.Boxes[index].Y, msg.Boxes[index].Z),
        Size = new Vector3(msg.Boxes[index + 1].X, msg.Boxes[index + 1].Y, msg.Boxes[index + 1].Z),
        Rot = new Vector3(msg.Boxes[index + 2].X, msg.Boxes[index + 2].Y, msg.Boxes[index + 2].Z)
      };
      RORMultiplayerEnemyGroupSpawner enemyGroupSpawner = new RORMultiplayerEnemyGroupSpawner();
      enemyGroupSpawner.SetThreatInfo(boxConf);
      this.multiplayerEnemyThreatBoxes.Add(enemyGroupSpawner);
    }
  }

  private void OnPickupDrop(S_PickUpDrop msg)
  {
    if (!this.IsNetIdMine(msg.NetId))
      return;
    RoomManagerDemo.SendActionSubMsg<S_PickUpDrop>(msg);
    GameEntry.Lua.ShowAwardItemTips(msg.ItemId, msg.ItemNum);
    FightDataManager.AddDropAwardItems(msg.ItemId, msg.ItemNum);
    QuestEvent.OnPickupDrop(msg.ItemId);
  }

  private void OnUnitDead(S_UnitDead msg) => this.LastAttackerRecord[msg.NetId] = msg.Killer;

  public bool TryGetLastAttacker(BeUnit deadUnit, out BeUnit attacker)
  {
    attacker = (BeUnit) null;
    int id;
    if (!this.isInMultiplayerBattle || !this.LastAttackerRecord.TryGetValue(this.GetNetworkedId(deadUnit), out id))
      return false;
    BeUnit unit = this.GetUnit(id);
    if (unit == null)
      return false;
    attacker = unit;
    return true;
  }

  private enum SyncMode
  {
    Battle,
    Town,
  }

  public enum NetworkedIdSuffix
  {
    PrimaryCharacter = 1,
    SecondaryCharacter = 2,
    MechaCharacter = 3,
    Pet = 5,
    Temp = 9,
  }

  private enum PlayerActionMsgId : byte
  {
    None,
    SubPlayerActionFuck,
    CS_InputData,
    S_EntityCreate,
    S_EntityStatus,
    CS_RandomSkill,
    CS_BtActionChange,
    CS_MonsterMove,
    CS_QuestMonitorEvent,
    S_InteractiveUnitBind,
    S_CreateDrop,
    S_GameStateChange,
    S_EntityDestroy,
    S_AddOrRemoveBuff,
    S_SettleStatus,
    CS_BtSharedVar,
    S_AiHostChange,
    S_EndlessNextQuest,
    S_InteractionTaskStayTimeEvent,
    C_CreateWoodenMonster,
    CS_Damage,
    C_GM,
    C_PickDrop,
    C_PlayerCommand,
    C_ReportAttr,
    C_Interact,
    CS_EndlessChoose,
    S_CharCamp,
    S_PlayerLeave,
    S_EndlessWillLeave,
    CS_ReportModBuffAndSkillLv,
    CS_BeAttachPointDamage,
    CS_Resurrection,
    S_PlayerDead,
    CS_FalterEvent,
    CS_CreateAlliedEntity,
    S_OpenQuest,
    S_TagThresholdEvent,
    CS_CreateTower,
    S_InteractionTaskDiggingEvent,
    S_CharEnterNotify,
    S_DropShow,
    CS_HitFlyNotify,
    CS_ShieldDataSync,
    CS_CreateEnemyByEnemy,
    CS_DamageBatch,
    S_EnemyRemove,
    S_QuestTagSync,
    S_NotifyEntityEvent,
    C_WheelCreateInteractive,
    CS_Settle,
    C_AddOrRemoveBuff,
    S_AsyncSettleNotify,
    CS_SwitchChara,
    S_CharaDead,
    CS_HitFlyAdsorbedNotify,
    S_ExpRateNotify,
    S_PickUpDrop,
    S_EnemyGroupThreatBox,
    S_GameStart,
    C_LoadingProgress,
    C_SettleDataReq,
    S_UnitDead,
  }

  private enum SharedVarType : byte
  {
    None,
    BeUnit,
    Transform,
    GameObject,
    Vector3,
    String,
    Int,
    SharedBeUnit,
    Boolean,
    Float,
  }
}
