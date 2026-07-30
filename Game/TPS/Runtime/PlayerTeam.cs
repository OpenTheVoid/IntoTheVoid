// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PlayerTeam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class PlayerTeam
{
  public int uid;
  private List<PlayerUnit> charas;
  public static Dictionary<int, PlayerTeam> test1 = new Dictionary<int, PlayerTeam>();
  public Action OnAllLoadDone;
  public int tempCharaIndex = -1;
  public int charaIdBeforeTemp = -1;
  public int MechaSkillID;
  private int LoadDoneCnt;
  public PlayerUnit CurPlayer;

  private bool AllLoadDone() => this.LoadDoneCnt >= this.charas.Count;

  public void SetChara(List<PlayerUnit> ps)
  {
    this.charas = ps;
    if (ps.Count == 0)
      return;
    foreach (PlayerUnit chara in this.charas)
    {
      if (chara.IsNetworkedMecha())
      {
        CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(chara.ExcelID);
        if (characterSht != null)
          this.MechaSkillID = characterSht.Skill_Replace;
      }
      PlayerUnit playerUnit = chara;
      playerUnit.SuccessLoadObjectCallBack = playerUnit.SuccessLoadObjectCallBack + (CreateBeObjectSuccessCallback) (beObject =>
      {
        ++this.LoadDoneCnt;
        this.TryInitSwitchChara();
      });
    }
  }

  public void AddTempChara(PlayerUnit p)
  {
    this.charas.Add(p);
    this.tempCharaIndex = this.charas.Count - 1;
  }

  public void SwitchToTempChara()
  {
    if (this.tempCharaIndex < 0 || this.tempCharaIndex >= this.charas.Count)
      return;
    this.charaIdBeforeTemp = this.CurPlayer.ExcelID;
    this.SwitchCharaByIdx(this.tempCharaIndex);
  }

  public void SwitchFromTempChara() => this.SwitchChara(this.charaIdBeforeTemp);

  private void TryInitSwitchChara()
  {
    if (!this.AllLoadDone())
      return;
    this.SwitchCharaByIdx(0);
    Action onAllLoadDone = this.OnAllLoadDone;
    if (onAllLoadDone != null)
      onAllLoadDone();
    this.OnAllLoadDone = (Action) null;
  }

  public void SwitchCharaByIdx(int idx)
  {
    if (this.CurPlayer != null)
    {
      Vector3 position = this.CurPlayer.beObject.transform.position;
      Quaternion rotation = this.CurPlayer.beObject.transform.rotation;
      PlayerUnit chara = this.charas[idx];
      PlayerObject beObject = chara.beObject;
      if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
        beObject.CharacterLocomotion.SetPositionAndRotation(position, rotation, false, false);
      this.CurPlayer.InternalSetVisible(false);
      chara.InternalSetVisible(true);
      this.CurPlayer = chara;
      this.UpdateBenchLocomotionState();
      if (!chara.IsNetworkedMecha())
        return;
      chara.PlayerChangeCharacterSkill(SkillIndex.Skill_Replace, true);
    }
    else
    {
      this.CurPlayer = this.charas[0];
      for (int index = 1; index < this.charas.Count; ++index)
        this.charas[index].InternalSetVisible(false);
      this.UpdateBenchLocomotionState();
    }
  }

  public void SwitchChara(int charId)
  {
    int idx = -1;
    for (int index = 0; index < this.charas.Count; ++index)
    {
      if (this.charas[index].characterSht.ID == charId)
        idx = index;
    }
    if (idx < 0)
      return;
    this.SwitchCharaByIdx(idx);
  }

  public PlayerTeam(int uid)
  {
    this.uid = uid;
    PlayerTeam.test1[uid] = this;
  }

  public bool IsDead()
  {
    if (this.charas.Count == 0)
      return true;
    bool flag = true;
    foreach (BeUnit chara in this.charas)
    {
      if (!chara.IsDead)
      {
        flag = false;
        break;
      }
    }
    return flag;
  }

  public void SetLastFramePos(Vector3 p, Vector3 r)
  {
    foreach (PlayerUnit chara in this.charas)
    {
      chara.LastFramePos = p;
      chara.LastFrameRot = r;
    }
  }

  public void FixedUpdate() => this.SyncBenchTransformsToFront();

  private void SyncBenchTransformsToFront()
  {
    if (this.CurPlayer == null || this.charas == null || this.charas.Count == 0)
      return;
    PlayerObject beObject1 = this.CurPlayer.beObject;
    if ((UnityEngine.Object) beObject1 == (UnityEngine.Object) null)
      return;
    Vector3 position = beObject1.transform.position;
    Quaternion rotation = beObject1.transform.rotation;
    foreach (PlayerUnit chara in this.charas)
    {
      if (chara != this.CurPlayer)
      {
        PlayerObject beObject2 = chara.beObject;
        if (!((UnityEngine.Object) beObject2 == (UnityEngine.Object) null))
          beObject2.transform.SetPositionAndRotation(position, rotation);
      }
    }
  }

  private void UpdateBenchLocomotionState()
  {
    if (this.charas == null)
      return;
    foreach (PlayerUnit chara in this.charas)
    {
      UltimateCharacterLocomotion loco = chara.beObject?.CharacterLocomotion;
      if (!((UnityEngine.Object) loco == (UnityEngine.Object) null))
      {
        loco.enabled = chara == this.CurPlayer;
        if (chara == this.CurPlayer)
          Timing.CallDelayed(0.1f, (Action) (() => PlayerUnitPosFixer.DontUsePosFix.Remove((CharacterLocomotion) loco)));
        else
          PlayerUnitPosFixer.DontUsePosFix.Add((CharacterLocomotion) loco);
      }
    }
  }

  public VirtualInput GetInput() => this.CurPlayer?.input;

  public void TryInitBornPos()
  {
    foreach (PlayerUnit chara in this.charas)
      chara.TryInitBornPos();
  }
}
