// Decompiled with JetBrains decompiler
// Type: TPSData.LevelSht
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class LevelSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _VersionControl;
  [SerializeField]
  private NodeType _NodeType;
  [SerializeField]
  private LevelContinue _WinContinue;
  [SerializeField]
  private LevelContinue _LoseContinue;
  [SerializeField]
  private bool _NeedBackPosition;
  [SerializeField]
  private int _LoadingType;
  [SerializeField]
  private int _StalkerFlag;
  [SerializeField]
  private int _ActivityEnemyFlag;
  [SerializeField]
  private int _Chestling;
  [SerializeField]
  private int _ChestlingSpawnPool;
  [SerializeField]
  private int _ChestlingSpawner;
  [SerializeField]
  private LevelType _LevelType;
  [SerializeField]
  private int _LinkNode;
  [SerializeField]
  private int _CameraMove;
  [SerializeField]
  private int[] _LinkTimeline;
  [SerializeField]
  private int[] _EnemyAppearTimeline;
  [SerializeField]
  private int _EndCameraMove;
  [SerializeField]
  private int[] _InitialCutscene;
  [SerializeField]
  private int[] _StartCutscene;
  [SerializeField]
  private int[] _BattleCutscenes;
  [SerializeField]
  private int[] _EndCutscene;
  [SerializeField]
  private int[] _IsBattleCutsceneContinueBGM;
  [SerializeField]
  private int[] _IsEndCutsceneContinueBGM;
  [SerializeField]
  private int[] _ExtraCHRAnimation;
  [SerializeField]
  private int[] _StartFunGus;
  [SerializeField]
  private int[] _BattleFunGus;
  [SerializeField]
  private int[] _EndFunGus;
  [SerializeField]
  private int _Timer;
  [SerializeField]
  private int _BattlePoint;
  [SerializeField]
  private int _PeacePoint;
  [SerializeField]
  private int _RoomPoint;
  [SerializeField]
  private int _BattleEventPoint;
  [SerializeField]
  private int _TrapPoint;
  [SerializeField]
  private int _TrashPoint;
  [SerializeField]
  private int _EventPoint;
  [SerializeField]
  private float _LevelBaseCredit;
  [SerializeField]
  private int[] _DialogueBubblePool;
  [SerializeField]
  private int _SpecialLevelBuff;
  [SerializeField]
  private int[] _RelicPool;
  [SerializeField]
  private int _OuterQuestPool;
  [SerializeField]
  private int _OuterQuest;
  [SerializeField]
  private int _JunctionQuest;
  [SerializeField]
  private int _Task;
  [SerializeField]
  private int[] _ExtraTask;
  [SerializeField]
  private int[] _AchieveTask;
  [SerializeField]
  private int[] _BattleEventPool;
  [SerializeField]
  private int[] _PeaceEventPool;
  [SerializeField]
  private int[] _PuzzleLevel;
  [SerializeField]
  private int _UseServerRoomRes;
  [SerializeField]
  private int[] _FixedRoom;
  [SerializeField]
  private int[] _StartRoom;
  [SerializeField]
  private int[] _BattleRoomPool;
  [SerializeField]
  private int[] _PeaceRoomPool;
  [SerializeField]
  private float _LevelEnmRelicRate;
  [SerializeField]
  private float _LevelBossRelicRate;
  [SerializeField]
  private int _EnmRelicMax;
  [SerializeField]
  private int _BossRelicMax;
  [SerializeField]
  private float _EnmConsumablesRate;
  [SerializeField]
  private float _HitOffset;
  [SerializeField]
  private float _EnergyFix;
  [SerializeField]
  private float[] _MutationRate;
  [SerializeField]
  private int _MutationTimesMax;
  [SerializeField]
  private int[] _MutationPool;
  [SerializeField]
  private int _ExtraReward;
  [SerializeField]
  private int _EnemyDrop;
  [SerializeField]
  private int[] _EnemyLoot;
  [SerializeField]
  private int[] _InteractionLoot;
  [SerializeField]
  private int[] _InteractionLootNumber;
  [SerializeField]
  private int[] _LevelDrop;
  [SerializeField]
  private float _ExpRate;
  [SerializeField]
  private float[] _TokenNumber;
  [SerializeField]
  private float[] _TokenCD;
  [SerializeField]
  private int _WeakToken;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _DetailIcon;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _ShowSubName;
  [SerializeField]
  private float _InteractionHealthFix;
  [SerializeField]
  private float _InteractionAttackFix;
  [SerializeField]
  private int[] _StoryNumber;
  [SerializeField]
  private float _InteractionShieldFix;
  [SerializeField]
  private int _LinkChapter;
  [SerializeField]
  private int[] _AlliedPreload;
  [SerializeField]
  private int[] _TemporaryCharacter;
  [SerializeField]
  private int _SpecialCharacter;
  [SerializeField]
  private int[] _TemporaryMecha;
  [SerializeField]
  private int[] _TemporaryServant;
  [SerializeField]
  private int[] _TemporaryTower;
  [SerializeField]
  private int[] _TemporaryTransformation;
  [SerializeField]
  private int _RequireMecha;
  [SerializeField]
  private int _RequireTower;
  [SerializeField]
  private float[] _StartTimeLevelFix;
  [SerializeField]
  private int _LinkExplorationTask;
  [SerializeField]
  private int _LinkResourceSht;
  [SerializeField]
  private int _LevelArchiveIcon;
  [SerializeField]
  private int _InitialGold;
  [SerializeField]
  private int _LevelTip_Node;
  [SerializeField]
  private int _LevelTip_Icon;
  [SerializeField]
  private int _LevelTip_Text;
  [SerializeField]
  private int _StartLevelRes;
  [SerializeField]
  private int _UILevelMode;
  [SerializeField]
  private TPSData.UILevelMode _UILevelMode2;
  [SerializeField]
  private int[] _ActivityScoreRequired;
  [SerializeField]
  private int[] _ActivityRewards;
  [SerializeField]
  private int[] _PushpinList;
  [SerializeField]
  private int _TowerNumber;
  [SerializeField]
  private RoundType _RoundType;
  [SerializeField]
  private int[] _RoundRewardShow;
  [SerializeField]
  private int _IsAsynchronousEvacuation;
  [SerializeField]
  private int _IsAFK;
  [SerializeField]
  private int _MapAsset;
  [SerializeField]
  private int _RogueMap;
  [SerializeField]
  private int _TownInteractionData;

  public int ID => this._ID;

  public string Name => this._Name;

  public int VersionControl => this._VersionControl;

  public NodeType NodeType => this._NodeType;

  public LevelContinue WinContinue => this._WinContinue;

  public LevelContinue LoseContinue => this._LoseContinue;

  public bool NeedBackPosition => this._NeedBackPosition;

  public int LoadingType => this._LoadingType;

  public int StalkerFlag => this._StalkerFlag;

  public int ActivityEnemyFlag => this._ActivityEnemyFlag;

  public int Chestling => this._Chestling;

  public int ChestlingSpawnPool => this._ChestlingSpawnPool;

  public int ChestlingSpawner => this._ChestlingSpawner;

  public LevelType LevelType => this._LevelType;

  public int LinkNode => this._LinkNode;

  public int CameraMove => this._CameraMove;

  public int[] LinkTimeline => this._LinkTimeline;

  public int[] EnemyAppearTimeline => this._EnemyAppearTimeline;

  public int EndCameraMove => this._EndCameraMove;

  public int[] InitialCutscene => this._InitialCutscene;

  public int[] StartCutscene => this._StartCutscene;

  public int[] BattleCutscenes => this._BattleCutscenes;

  public int[] EndCutscene => this._EndCutscene;

  public int[] IsBattleCutsceneContinueBGM => this._IsBattleCutsceneContinueBGM;

  public int[] IsEndCutsceneContinueBGM => this._IsEndCutsceneContinueBGM;

  public int[] ExtraCHRAnimation => this._ExtraCHRAnimation;

  public int[] StartFunGus => this._StartFunGus;

  public int[] BattleFunGus => this._BattleFunGus;

  public int[] EndFunGus => this._EndFunGus;

  public int Timer => this._Timer;

  public int BattlePoint => this._BattlePoint;

  public int PeacePoint => this._PeacePoint;

  public int RoomPoint => this._RoomPoint;

  public int BattleEventPoint => this._BattleEventPoint;

  public int TrapPoint => this._TrapPoint;

  public int TrashPoint => this._TrashPoint;

  public int EventPoint => this._EventPoint;

  public float LevelBaseCredit => this._LevelBaseCredit;

  public int[] DialogueBubblePool => this._DialogueBubblePool;

  public int SpecialLevelBuff => this._SpecialLevelBuff;

  public int[] RelicPool => this._RelicPool;

  public int OuterQuestPool => this._OuterQuestPool;

  public int OuterQuest => this._OuterQuest;

  public int JunctionQuest => this._JunctionQuest;

  public int Task => this._Task;

  public int[] ExtraTask => this._ExtraTask;

  public int[] AchieveTask => this._AchieveTask;

  public int[] BattleEventPool => this._BattleEventPool;

  public int[] PeaceEventPool => this._PeaceEventPool;

  public int[] PuzzleLevel => this._PuzzleLevel;

  public int UseServerRoomRes => this._UseServerRoomRes;

  public int[] FixedRoom => this._FixedRoom;

  public int[] StartRoom => this._StartRoom;

  public int[] BattleRoomPool => this._BattleRoomPool;

  public int[] PeaceRoomPool => this._PeaceRoomPool;

  public float LevelEnmRelicRate => this._LevelEnmRelicRate;

  public float LevelBossRelicRate => this._LevelBossRelicRate;

  public int EnmRelicMax => this._EnmRelicMax;

  public int BossRelicMax => this._BossRelicMax;

  public float EnmConsumablesRate => this._EnmConsumablesRate;

  public float HitOffset => this._HitOffset;

  public float EnergyFix => this._EnergyFix;

  public float[] MutationRate => this._MutationRate;

  public int MutationTimesMax => this._MutationTimesMax;

  public int[] MutationPool => this._MutationPool;

  public int ExtraReward => this._ExtraReward;

  public int EnemyDrop => this._EnemyDrop;

  public int[] EnemyLoot => this._EnemyLoot;

  public int[] InteractionLoot => this._InteractionLoot;

  public int[] InteractionLootNumber => this._InteractionLootNumber;

  public int[] LevelDrop => this._LevelDrop;

  public float ExpRate => this._ExpRate;

  public float[] TokenNumber => this._TokenNumber;

  public float[] TokenCD => this._TokenCD;

  public int WeakToken => this._WeakToken;

  public int Icon => this._Icon;

  public int DetailIcon => this._DetailIcon;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public string ShowSubName => LanguageManager.GetSubName(this._ShowSubName);

  public float InteractionHealthFix => this._InteractionHealthFix;

  public float InteractionAttackFix => this._InteractionAttackFix;

  public int[] StoryNumber => this._StoryNumber;

  public float InteractionShieldFix => this._InteractionShieldFix;

  public int LinkChapter => this._LinkChapter;

  public int[] AlliedPreload => this._AlliedPreload;

  public int[] TemporaryCharacter => this._TemporaryCharacter;

  public int SpecialCharacter => this._SpecialCharacter;

  public int[] TemporaryMecha => this._TemporaryMecha;

  public int[] TemporaryServant => this._TemporaryServant;

  public int[] TemporaryTower => this._TemporaryTower;

  public int[] TemporaryTransformation => this._TemporaryTransformation;

  public int RequireMecha => this._RequireMecha;

  public int RequireTower => this._RequireTower;

  public float[] StartTimeLevelFix => this._StartTimeLevelFix;

  public int LinkExplorationTask => this._LinkExplorationTask;

  public int LinkResourceSht => this._LinkResourceSht;

  public int LevelArchiveIcon => this._LevelArchiveIcon;

  public int InitialGold => this._InitialGold;

  public int LevelTip_Node => this._LevelTip_Node;

  public int LevelTip_Icon => this._LevelTip_Icon;

  public string LevelTip_Text => LanguageManager.GetText(this._LevelTip_Text);

  public int StartLevelRes => this._StartLevelRes;

  public string UILevelMode => LanguageManager.GetName(this._UILevelMode);

  public TPSData.UILevelMode UILevelMode2 => this._UILevelMode2;

  public int[] ActivityScoreRequired => this._ActivityScoreRequired;

  public int[] ActivityRewards => this._ActivityRewards;

  public int[] PushpinList => this._PushpinList;

  public int TowerNumber => this._TowerNumber;

  public RoundType RoundType => this._RoundType;

  public int[] RoundRewardShow => this._RoundRewardShow;

  public int IsAsynchronousEvacuation => this._IsAsynchronousEvacuation;

  public int IsAFK => this._IsAFK;

  public int MapAsset => this._MapAsset;

  public int RogueMap => this._RogueMap;

  public int TownInteractionData => this._TownInteractionData;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public string GetShowSubNameLg(params string[] strs)
  {
    return LanguageManager.GetSubName(this._ShowSubName, strs);
  }

  public string GetLevelTip_TextLg(params string[] strs)
  {
    return LanguageManager.GetText(this._LevelTip_Text, strs);
  }

  public string GetUILevelModeLg(params string[] strs)
  {
    return LanguageManager.GetName(this._UILevelMode, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
