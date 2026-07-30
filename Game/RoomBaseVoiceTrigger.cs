// Decompiled with JetBrains decompiler
// Type: RoomBaseVoiceTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class RoomBaseVoiceTrigger : MonoSingleton<RoomBaseVoiceTrigger>
{
  public List<RoomBaseVoiceSound> EnplayobjList;
  public List<RoomBaseVoiceSound> ExplayobjList;
  [NonSerialized]
  public List<RoomBaseVoiceSound> AllVoiceList = new List<RoomBaseVoiceSound>();
  private int _characterLayerMask;

  private void Start()
  {
  }

  private void Awake() => this._characterLayerMask = 1 << LayerManager.Character;

  private void OnTriggerEnter(Collider other)
  {
    if (this.EnplayobjList == null || this.EnplayobjList.Count == 0 || (UnityEngine.Object) other == (UnityEngine.Object) null || (UnityEngine.Object) other.gameObject == (UnityEngine.Object) null || !MathUtility.InLayerMask(other.gameObject.layer, this._characterLayerMask) || !(other.TryGetBeUnitByCollider() is CharacterUnit) || (FightDataManager.HappenedState & GameState.CutPlay) == GameState.Null)
      return;
    foreach (RoomBaseVoiceSound roomBaseVoiceSound in this.EnplayobjList.Where<RoomBaseVoiceSound>((Func<RoomBaseVoiceSound, bool>) (x => (UnityEngine.Object) x != (UnityEngine.Object) null)))
      roomBaseVoiceSound.EnPlaySound();
  }

  private void OnTriggerExit(Collider other)
  {
    if (this.ExplayobjList == null || this.ExplayobjList.Count == 0 || (UnityEngine.Object) other == (UnityEngine.Object) null || (UnityEngine.Object) other.gameObject == (UnityEngine.Object) null || !MathUtility.InLayerMask(other.gameObject.layer, this._characterLayerMask) || !((UnityEngine.Object) other.gameObject.GetComponentInParent<CharacterObject>() != (UnityEngine.Object) null))
      return;
    foreach (RoomBaseVoiceSound explayobj in this.ExplayobjList)
    {
      if ((UnityEngine.Object) explayobj != (UnityEngine.Object) null)
        explayobj.ExPlaySound();
    }
  }

  protected override void Update()
  {
    foreach (RoomBaseVoiceSound allVoice in this.AllVoiceList)
    {
      if ((bool) (UnityEngine.Object) allVoice && allVoice.InteractiveOBJ.beUnit.Invalid() && !allVoice.GetDade())
      {
        allVoice.StopVoice();
        allVoice.SetDade(true);
      }
    }
  }

  public void PauseVoiceVoice()
  {
    for (int index = 0; index < this.AllVoiceList.Count; ++index)
    {
      if ((bool) (UnityEngine.Object) this.AllVoiceList[index])
        this.AllVoiceList[index].PauseVoice();
    }
  }

  public void ResumeVoiceVoice()
  {
    for (int index = 0; index < this.AllVoiceList.Count; ++index)
    {
      if ((bool) (UnityEngine.Object) this.AllVoiceList[index])
        this.AllVoiceList[index].ResumeVoice();
    }
  }

  public void StopVoiceVoice()
  {
    for (int index = 0; index < this.AllVoiceList.Count; ++index)
    {
      if ((bool) (UnityEngine.Object) this.AllVoiceList[index])
        this.AllVoiceList[index].StopVoice();
    }
  }
}
