// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PlayerUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using CODEROR.Scripts.Battle.Multiplayer.Input;
using Google.Protobuf.Collections;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Integrations.ControlFreak;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Skill;
using TPSData;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace TPS.RunTime;

public class PlayerUnit : CharacterUnit
{
  public Vector3 ToPos;
  public static Vector3 FakePos = VirtualInputManager.FirstPos;
  public bool hasInitBornPos;
  public int NetworkedId;
  private UltimateCharacterLocomotionHandler m_characterLocomotionHandler;
  public CODEROR.Scripts.Battle.Multiplayer.VirtualInput input;
  public PlayerStatus playerStatus;
  public Vector3 LastFramePos = Vector3.zero;
  public Vector3 LastFrameRot = Vector3.zero;
  public TownPathMoveScheduler townPathMoveScheduler;
  public PlayerUnitPosFixer playerUnitPosFixer;
  public Dictionary<int, int> modLvDic = new Dictionary<int, int>();
  public Dictionary<int, int> buff2ModDic = new Dictionary<int, int>();
  public ItemData itemData;
  private Dictionary<int, (int, int)> _treeSkillMap = new Dictionary<int, (int, int)>();
  private float accX;
  private float accZ;
  private float threshold = 5f;
  private bool isTestRunning;
  public bool breakrun = true;

  public PlayerObject beObject
  {
    get => (PlayerObject) base.beObject;
    set => base.beObject = (CharacterObject) value;
  }

  public override void Update(float timer)
  {
    base.Update(timer);
    if (this.input.GetAutoFireState())
    {
      this.TryStartSkillAbility(SkillIndex.Skill_N);
      this.AddState(StateFlag.AutoFire);
    }
    else
      this.RemoveState(StateFlag.AutoFire);
  }

  public void SetBuff2ModDict(Dictionary<int, int> modDict)
  {
    if (modDict == null)
      return;
    if (this.buff2ModDic == null)
      this.buff2ModDic = new Dictionary<int, int>();
    foreach (KeyValuePair<int, int> keyValuePair in modDict)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(keyValuePair.Key);
      if (modSht != null && modSht.ModBuff > 0)
        this.buff2ModDic[modSht.ModBuff] = modSht.ID;
    }
  }

  public PlayerUnit() => this.BornPos = VirtualInputManager.FirstPos;

  protected override void InitMechaSkill()
  {
    int mechaSkill = 0;
    PlayerTeam team;
    if (Singleton<RoomManagerDemo>.instance.TryGetPlayerTeam((CharacterUnit) this, out team) && team.MechaSkillID != 0)
      mechaSkill = team.MechaSkillID;
    if (mechaSkill == 0)
      return;
    if (!this.IsNetworkedMecha())
      this.AddMechSkill(mechaSkill);
    else
      this.MechAddNormalSkill(mechaSkill);
  }

  public void TryInitBornPos()
  {
    if (this.hasInitBornPos || this.LastFramePos == new Vector3() || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    this.BornPos = this.LastFramePos;
    this.beObject.CharacterLocomotion.SetPosition(this.BornPos, false);
    this.hasInitBornPos = true;
  }

  public void TryFixRot()
  {
    if (this.LastFrameRot == new Vector3() || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || this.FloatToInt(Quaternion.Angle(Quaternion.Euler(this.LastFrameRot), this.beObject.transform.rotation)) <= 10000)
      return;
    this.beObject.CharacterLocomotion.SetRotation(Quaternion.Euler(this.LastFrameRot), false);
  }

  public async void Run(Vector3 toPos)
  {
    PlayerUnit playerUnit = this;
    // ISSUE: reference to a compiler-generated method
    await UniTask.WaitUntil(new Func<bool>(() =>
    {
      return ((UnityEngine.Object) playerUnit.beObject != (UnityEngine.Object) null);
    }));
    if (!playerUnit.hasInitBornPos)
    {
      playerUnit.BornPos = toPos;
      playerUnit.beObject.CharacterLocomotion.SetPosition(playerUnit.BornPos, false);
      playerUnit.hasInitBornPos = true;
    }
    else
    {
      if ((UnityEngine.Object) playerUnit.beObject == (UnityEngine.Object) null || (UnityEngine.Object) playerUnit.beObject.gameObject == (UnityEngine.Object) null || playerUnit.FloatToInt(Vector3.Distance(toPos, playerUnit.beObject.transform.position)) < 500)
        return;
      playerUnit.ToPos = toPos;
      if (playerUnit.FloatToInt(Vector3.Distance(playerUnit.beObject.transform.position, toPos)) <= 1500)
        return;
      playerUnit.beObject.CharacterLocomotion.SetPosition(toPos, false);
    }
  }

  public void TryRun()
  {
  }

  public async UniTask RandomRun()
  {
    PlayerUnit self = this;
    self.breakrun = false;
    while (true)
    {
      Vector3 dest = default;
      TownPathMoveScheduler pathMoveScheduler = null;
      do
      {
        await UniTask.Delay(100);
        if (!self.breakrun)
        {
          int num = UnityEngine.Random.Range(0, 100);
          if (self.isTestRunning)
          {
            if (num < 25)
            {
              self.isTestRunning = false;
              continue;
            }
            self.isTestRunning = true;
          }
          else if (num < 25)
          {
            self.isTestRunning = true;
          }
          else
          {
            self.isTestRunning = false;
            continue;
          }
          Vector3 vector3 = new Vector3(0.01f * (float) UnityEngine.Random.Range(-100, 100), 0.0f, 0.01f * (float) UnityEngine.Random.Range(-100, 100)).normalized * 3f;
          float x = vector3.x;
          float z = vector3.z;
          self.accX += x;
          self.accZ += z;
          if ((double) self.accX > (double) self.threshold)
          {
            self.accX = self.accX - x - x;
            x = -x;
          }
          if ((double) self.accZ > (double) self.threshold)
          {
            self.accZ = self.accZ - z - z;
            z = -z;
          }
          if ((double) self.accX < -(double) self.threshold)
          {
            self.accX = self.accX - x - x;
            x = -x;
          }
          if ((double) self.accZ < -(double) self.threshold)
          {
            self.accZ = self.accZ - z - z;
            z = -z;
          }
          dest = self.beObject.transform.position + new Vector3(x, 0.0f, z);
          self.RemoveState(StateFlag.BlockInputMove);
          pathMoveScheduler = self.townPathMoveScheduler;
        }
        else
          goto label_20;
      }
      while (pathMoveScheduler == null);
      pathMoveScheduler.SetDest(dest);
    }
label_20:;
  }

  public async void Foo()
  {
    PlayerUnit playerUnit = this;
    await UniTask.Delay(1000);
    if ((UnityEngine.Object) playerUnit.beObject == (UnityEngine.Object) null || (UnityEngine.Object) playerUnit.beObject.gameObject == (UnityEngine.Object) null)
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) playerUnit.beObject.gameObject.GetComponent<ControlFreakInput>());
    CharacterFootEffects component = playerUnit.beObject.gameObject.GetComponent<CharacterFootEffects>();
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) playerUnit.beObject.gameObject.GetComponent<CameraController>());
    if (playerUnit.BornPos == PlayerUnit.FakePos)
    {
      playerUnit.BornPos = new Vector3();
      playerUnit.hasInitBornPos = false;
    }
    else
      playerUnit.hasInitBornPos = true;
    component.enabled = false;
  }

  public override void OnCreate()
  {
    if (Singleton<RoomManagerDemo>.instance.IsInTown)
      this.townPathMoveScheduler = new TownPathMoveScheduler(this, this.beObject);
    this.input = this.beObject.gameObject.AddComponent<CODEROR.Scripts.Battle.Multiplayer.VirtualInput>();
    this.beObject.gameObject.GetComponent<UltimateCharacterLocomotionHandler>().PlayerInput = (PlayerInput) this.input;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ILookSource>((object) this.beObject.gameObject, "OnCharacterAttachLookSource", (ILookSource) new GameObject("LookSource").AddComponent<LocalLookSource>());
    this.beObject.CharacterLocomotion.SetPositionAndRotation(this.BornPos, this.BornQuaternion);
    base.OnCreate();
    this.Foo();
    Singleton<SkillManager>.instance.OnChangeCharacterSkill((CharacterUnit) this, SkillBindFlag.BindBtn);
    if (this.IsNetworkedMecha())
      Singleton<SkillManager>.GetInstance().ChangeMechSkillIfNeed((CharacterUnit) this, SkillBindFlag.None);
    this.TrySetTownMode();
    this.playerUnitPosFixer = new PlayerUnitPosFixer(this);
    if (!Singleton<RoomManagerDemo>.instance.IsInTown)
      Singleton<EnvironmentManager>.GetInstance().AddNetworkEntityBuff((BeUnit) this);
    Singleton<RoomManagerDemo>.instance.PreparationGame();
  }

  private void TrySetTownMode()
  {
    if (!Singleton<RoomManagerDemo>.instance.IsInTown)
      return;
    RoomManagerDemo.townMultiplayerLodManager.RegisterObj(this);
    foreach (SkinnedMeshRenderer componentsInChild in this.beObject.GetComponentsInChildren<SkinnedMeshRenderer>())
    {
      componentsInChild.updateWhenOffscreen = false;
      componentsInChild.shadowCastingMode = ShadowCastingMode.Off;
      componentsInChild.lightProbeUsage = LightProbeUsage.Off;
      componentsInChild.reflectionProbeUsage = ReflectionProbeUsage.Off;
      componentsInChild.quality = SkinQuality.Bone1;
    }
    foreach (Behaviour componentsInChild in this.beObject.GetComponentsInChildren<CapsuleColliderPositioner>())
      componentsInChild.enabled = false;
    this.DisableTownNonRelevantAbility();
  }

  private void DisableTownNonRelevantAbility()
  {
    this.beObject.CharacterLocomotion.GetAbility<Interact>();
    DialogState ability1 = this.beObject.CharacterLocomotion.GetAbility<DialogState>();
    BlockState ability2 = this.beObject.CharacterLocomotion.GetAbility<BlockState>();
    FocusState ability3 = this.beObject.CharacterLocomotion.GetAbility<FocusState>();
    DashEx ability4 = this.beObject.CharacterLocomotion.GetAbility<DashEx>();
    Slide ability5 = this.beObject.CharacterLocomotion.GetAbility<Slide>();
    DashRun ability6 = this.beObject.CharacterLocomotion.GetAbility<DashRun>();
    if (ability1 != null)
      ability1.Enabled = false;
    if (ability2 != null)
      ability2.Enabled = false;
    if (ability3 != null)
      ability3.Enabled = false;
    if (ability4 != null)
      ability4.Enabled = false;
    if (ability5 != null)
      ability5.Enabled = false;
    if (ability6 == null)
      return;
    ability6.Enabled = false;
  }

  public override void BeHit(DamageProcessInfo damageInfo)
  {
  }

  protected override void OnHpValueChange(float changedValue, float finalValue)
  {
    this.AddLuaDirty(LuaDirty.Hp);
  }

  private int FloatToInt(float value)
  {
    value *= 1000f;
    return (int) value;
  }

  public void SetTownFakeInput(float hor, float ver)
  {
    this.input.Take(new InputFrameData()
    {
      hors = hor,
      vers = ver
    });
  }

  protected override LuaBattleTargetEnum GetLuaEnumByType() => LuaBattleTargetEnum.Player;

  public void SetTreeSkill(MapField<int, int> skillMap)
  {
    foreach (KeyValuePair<int, int> skill in skillMap)
    {
      FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(skill.Key);
      if (frameSkillTreeSht != null)
        this._treeSkillMap.TryAdd((int) ExcelUtility.GetSkillIndexBySkillType(frameSkillTreeSht.SkillType), (frameSkillTreeSht.ID, skill.Value));
    }
  }

  public Dictionary<int, (int, int)> GetTreeSkill() => this._treeSkillMap;

  public override void AddLuaDirty(LuaDirty luaDirty)
  {
    if (luaDirty != LuaDirty.Hp && luaDirty != LuaDirty.Buff)
      return;
    this.m_LuaDirty |= luaDirty;
  }
}
