// Decompiled with JetBrains decompiler
// Type: CommonGetOrinCrossHairRangeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetOrinCrossHairRangeComponent : CommonComponentBase
{
  public SharedPFloat R_Radius;

  public override void EditorInit() => this.R_Radius = SharedPFloat.Acquire();

  public override void OnAwake(int uid) => this.R_Radius?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGetOrinCrossHairRangeComponent hairRangeComponent = ReferencePool.Acquire<CommonGetOrinCrossHairRangeComponent>();
    hairRangeComponent.R_Radius = this.R_Radius?.Copy();
    return (IComponent) hairRangeComponent;
  }

  public override void Clear()
  {
    SharedPFloat rRadius = this.R_Radius;
    if (rRadius == null)
      return;
    ((IReference) rRadius).Release();
  }

  public override bool OnEnter()
  {
    this.R_Radius?.SetValue(0.0f);
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null)
    {
      LogManager.LogError("获取当前角色瞄准初始半径组件：找不到当前场上角色");
      return false;
    }
    if ((Object) character.beObject == (Object) null)
    {
      LogManager.LogError("获取当前角色瞄准初始半径组件：当前场上角色beObject为空");
      return false;
    }
    if ((Object) character.beObject.weaponObjectAsset == (Object) null)
    {
      LogManager.LogError("获取当前角色瞄准初始半径组件：当前场上角色weaponObjectAsset为空");
      return false;
    }
    this.R_Radius?.SetValue(((WeaponAsset) character.beObject.weaponObjectAsset).aimOrinRadius);
    return true;
  }

  public override bool OnExit() => true;
}
