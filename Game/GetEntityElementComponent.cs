// Decompiled with JetBrains decompiler
// Type: GetEntityElementComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetEntityElementComponent : EntityComponentBase
{
  public SharedPElementFlagArray R_WeaponElementFlag;

  public override void EditorInit() => this.R_WeaponElementFlag = SharedPElementFlagArray.Acquire();

  public override void OnAwake(int uid) => this.R_WeaponElementFlag?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetEntityElementComponent elementComponent = ReferencePool.Acquire<GetEntityElementComponent>();
    elementComponent.R_WeaponElementFlag = this.R_WeaponElementFlag?.Copy();
    return (IComponent) elementComponent;
  }

  public override void Clear()
  {
    SharedPElementFlagArray weaponElementFlag = this.R_WeaponElementFlag;
    if (weaponElementFlag == null)
      return;
    ((IReference) weaponElementFlag).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity.EntitySht != null)
      this.R_WeaponElementFlag?.SetValue(this.m_Entity.EntitySht.ElementFlag);
    return true;
  }

  public override bool OnExit() => true;
}
