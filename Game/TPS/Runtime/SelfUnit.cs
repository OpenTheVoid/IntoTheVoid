// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SelfUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Protos;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Level;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SelfUnit : CharacterUnit
{
  public SelfObject beObject
  {
    get => (SelfObject) base.beObject;
    set => base.beObject = (CharacterObject) value;
  }

  protected override void InitMechaSkill()
  {
    int mechaSkillId = Singleton<TeamManager>.GetInstance().MechaSkillID;
    if (mechaSkillId == 0)
      return;
    if (this.excelID != Singleton<TeamManager>.GetInstance().MechaID)
      this.AddMechSkill(mechaSkillId);
    else
      this.MechAddNormalSkill(mechaSkillId);
  }

  public override void Update(float timer)
  {
    base.Update(timer);
    this.FollowCurCharacter();
  }

  private void FollowCurCharacter()
  {
    if (this.excelID == Singleton<CharacterManager>.GetInstance().characterID || (Object) this.beObject == (Object) null)
      return;
    SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
    if ((Object) characterObj == (Object) null)
      return;
    this.beObject.transform.SetPositionAndRotation(characterObj.transform.position, characterObj.transform.rotation);
  }

  protected override void StopAudio()
  {
    if (!((Object) this.beObject != (Object) null))
      return;
    GameObject pointGameObject = this.beObject.GetPointGameObject(TPSData.PointType.chest);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250455, this.excelID, this.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250235, this.excelID, this.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250455, this.excelID, pointGameObject);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250235, this.excelID, pointGameObject);
  }

  protected override bool AddGameEventIfNeed() => base.AddGameEventIfNeed();

  public override void SetDead(bool needDemiDead = true)
  {
    if (this.UnReady || this.IsDead)
      return;
    if (needDemiDead)
    {
      if ((double) Singleton<TeamManager>.instance.TeamUnit.GetAttrValue(AttributeType.ResurrectCount, AttributeStateType.Final, false) > 0.0)
        this.SetDemiDead();
      else
        this.IsDead = true;
    }
    else
      this.IsDead = true;
  }

  private static StateFlag BlockFlag
  {
    get
    {
      return StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.InMoving | StateFlag.BlockInputRotate | StateFlag.BlockShootSkill;
    }
  }

  public void BeginDialogue()
  {
    this.AddSystemState(SelfUnit.BlockFlag);
    if (!(bool) (Object) this.beObject)
      return;
    this.beObject.BeginDialogue();
  }

  public void StopDialogue()
  {
    if (GameGlobalManager.GetCharacterHasFlag())
      return;
    this.RemoveSystemState(SelfUnit.BlockFlag);
    if (!(bool) (Object) this.beObject)
      return;
    this.beObject.StopDialogue();
  }

  public void ForceStopDialogue()
  {
    this.RemoveSystemState(SelfUnit.BlockFlag);
    if (!(bool) (Object) this.beObject)
      return;
    this.beObject.StopDialogue();
  }

  public override void UISkillUpdateCoolDown(int skillID, int curCd, int maxCd)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, int>(nameof (UISkillUpdateCoolDown), (BeUnit) this, skillID, curCd, maxCd);
  }

  public override void BeHit(DamageProcessInfo damageProcessInfo)
  {
    base.BeHit(damageProcessInfo);
    this.DefaultCameraShake(damageProcessInfo.damage);
  }

  protected override bool CanTakeDamage(DamageProcessInfo damageProcessInfo)
  {
    return this == Singleton<CharacterManager>.instance.Character && base.CanTakeDamage(damageProcessInfo);
  }

  private void DefaultCameraShake(float damage)
  {
    if ((Object) this.beObject == (Object) null || (Object) this.beObject.objectAsset == (Object) null)
      return;
    CharacterAsset objectAsset = (CharacterAsset) this.beObject.objectAsset;
    int shakeID = (double) damage < 15.0 ? objectAsset.beHitCameraShakeID : objectAsset.beHitStrongCameraShakeID;
    if (shakeID == 0)
      return;
    CameraManager.CameraShake(shakeID);
  }

  public override void AddLuaDirty(LuaDirty luaDirty)
  {
    if (luaDirty <= LuaDirty.Mp)
    {
      if (luaDirty != LuaDirty.Hp && luaDirty != LuaDirty.Mp)
        return;
    }
    else if (luaDirty != LuaDirty.Shield && luaDirty != LuaDirty.Buff && luaDirty != LuaDirty.Ammo)
      return;
    this.m_LuaDirty |= luaDirty;
  }

  protected override void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    AttributeType attributeType = (AttributeType) attr;
    switch (attributeType)
    {
      case AttributeType.MaxHp:
        MultiplayerDamageReporter.OnAttrValueChange((CharacterUnit) this, AttributeType.MaxHp);
        break;
      case AttributeType.CurEnergy:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>((object) Singleton<TeamManager>.instance.TeamUnit, "EnergyChange_TeamQteSKill", this.GetSkillID(SkillIndex.Skill_killReplace), finalValue);
        MultiplayerDamageReporter.OnAttrValueChange((CharacterUnit) this, attributeType);
        break;
      case AttributeType.CurAmmo:
        float attrValue = this.GetAttrValue(AttributeType.MaxAmmo, AttributeStateType.Final, false);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this, "UIReloadMagazine", (int) finalValue, (int) attrValue);
        break;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, float, float>("UIOnAttrValueChange", (BeUnit) this, attr, finalValue, changedValue);
    base.OnAttrValueChange(attr, finalValue, changedValue);
  }

  public void TrySyncAttrsToSvr()
  {
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureBattle) || !RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    this.TryReportAllModAffectAttribute();
    Dictionary<int, int> dictionary;
    int num = Singleton<LevelManager>.instance.levelModData.modLvDic.TryGetValue(this.characterSht.ID, out dictionary) ? 1 : 0;
    CS_ReportModBuffAndSkillLv msg = new CS_ReportModBuffAndSkillLv();
    msg.NetworkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this);
    if (num != 0)
      msg.ModBuffs.Add((IDictionary<int, int>) dictionary);
    RoomManagerDemo.SendMultiplayerWaitingMsg<CS_ReportModBuffAndSkillLv>(msg);
  }

  private void TryReportAllModAffectAttribute()
  {
    LevelModData levelModData = Singleton<LevelManager>.instance.levelModData;
    if (levelModData == null)
      return;
    Dictionary<int, int> characterMods = levelModData.GetCharacterMods(this.characterSht.ID);
    if (characterMods == null)
      return;
    List<AttributeType> attributeTypeList = new List<AttributeType>();
    attributeTypeList.Add(AttributeType.MaxHp);
    attributeTypeList.Add(AttributeType.MaxEnergy);
    attributeTypeList.Add(AttributeType.CurEnergy);
    attributeTypeList.Add(AttributeType.MoveSpd);
    attributeTypeList.Add(AttributeType.HpRegPerSec);
    attributeTypeList.Add(AttributeType.SkillRCostA);
    attributeTypeList.Add(AttributeType.SkillRCostR);
    attributeTypeList.Add(AttributeType.DroppingAbsorb);
    attributeTypeList.Add(AttributeType.WPElement0Dmg);
    attributeTypeList.Add(AttributeType.WPElement1Dmg);
    attributeTypeList.Add(AttributeType.WPElement2Dmg);
    attributeTypeList.Add(AttributeType.WPElement3Dmg);
    attributeTypeList.Add(AttributeType.WPElement4Dmg);
    attributeTypeList.Add(AttributeType.WPElement5Dmg);
    attributeTypeList.Add(AttributeType.WPElement6Dmg);
    attributeTypeList.Add(AttributeType.WPElement7Dmg);
    attributeTypeList.Add(AttributeType.WPElement8Dmg);
    attributeTypeList.Add(AttributeType.WPElement9Dmg);
    attributeTypeList.Add(AttributeType.WPElement10Dmg);
    foreach (RivenModAttributeSht rivenModAttributeSht in Singleton<ExcelDataLoader>.GetInstance().GetList<RivenModAttributeSht>())
      attributeTypeList.Add(rivenModAttributeSht.AttributeName);
    foreach (FrameRivenModAttributeSht rivenModAttributeSht in Singleton<ExcelDataLoader>.GetInstance().GetList<FrameRivenModAttributeSht>())
      attributeTypeList.Add(rivenModAttributeSht.AttributeName);
    foreach (KeyValuePair<int, int> keyValuePair in characterMods)
    {
      int key;
      int index;
      keyValuePair.Deconstruct(out key, out index);
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(key);
      if (modSht != null)
      {
        AttributeType[] attributeType1 = modSht.AttributeType;
        for (index = 0; index < attributeType1.Length; ++index)
        {
          AttributeType attributeType2 = attributeType1[index];
          if (!attributeTypeList.Contains(attributeType2))
            attributeTypeList.Add(attributeType2);
        }
      }
    }
    C_ReportAttr msg = new C_ReportAttr();
    msg.NetworkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this);
    foreach (AttributeType attributeType in attributeTypeList)
    {
      float attrValue = this.GetAttrValue(attributeType, AttributeStateType.Final, false);
      msg.Attrs.Add((int) attributeType);
      int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType((int) attributeType));
      if (attributeType == AttributeType.MaxHp)
      {
        msg.Attrs.Add((int) attrValue);
        CharacterAttr attr = this.Attr as CharacterAttr;
        msg.Attrs.Add(-(int) attributeType);
        msg.Attrs.Add((int) attr.CalValue((int) attributeType, AttributeStateType.Base, false));
      }
      else if (AttributeType.AtkSpd == attributeType)
      {
        CharacterAttr attr = this.Attr as CharacterAttr;
        msg.Attrs.Add(attr.CalValue((int) attributeType, AttributeStateType.Base, false).ToPrecision(precisionLevel));
      }
      else
        msg.Attrs.Add(attrValue.ToPrecision(precisionLevel));
    }
    RoomManagerDemo.SendMultiplayerWaitingMsg<C_ReportAttr>(msg);
  }
}
