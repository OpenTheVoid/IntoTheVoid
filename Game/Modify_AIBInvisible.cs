// Decompiled with JetBrains decompiler
// Type: Modify_AIBInvisible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Modify_AIBInvisible : Modify_BInvisible
{
  private const string AimName = "AimBox";
  private const string Colliders = "Colliders";
  private Transform _aimBox;
  private Transform _colliders;
  private bool isEnemyCamp;

  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    this._colliders = beUnit.beObject.transform.Find("Colliders");
    this._aimBox = beUnit.beObject.transform.Find("AimBox");
    this.isEnemyCamp = beUnit.CheckCamp((BeUnit) Singleton<CharacterManager>.instance.Character, BeUnitCampRelation.Enemy);
  }

  public override void ModifyState()
  {
    base.ModifyState();
    bool curState = this.CurState;
    if ((bool) (Object) this._aimBox)
      this._aimBox.gameObject.CustomActive(this.isEnemyCamp & curState);
    if ((bool) (Object) this._colliders)
      this._colliders.gameObject.CustomActive(curState);
    this.beUnit.beObject.SetSkinInvisible(curState);
  }

  public override void Clear()
  {
    base.Clear();
    this._aimBox = (Transform) null;
    this._colliders = (Transform) null;
    this.isEnemyCamp = false;
  }
}
