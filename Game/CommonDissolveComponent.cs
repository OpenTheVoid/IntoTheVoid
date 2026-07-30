// Decompiled with JetBrains decompiler
// Type: CommonDissolveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonDissolveComponent : CommonComponentBase
{
  public SharedPBool m_IsReverse;
  public SharedPBool DissolveInv;
  public SharedPBeUnit m_TargetUnit;
  public SharedPInt[] m_IndexArray;

  public override void EditorInit() => this.m_IsReverse = SharedPBool.Acquire();

  public override void OnAwake(int uid)
  {
    this.m_IsReverse?.SafeSetReferenceID(uid);
    this.DissolveInv?.SafeSetReferenceID(uid);
    this.m_TargetUnit?.SafeSetReferenceID(uid);
    SharedPInt[] indexArray = this.m_IndexArray;
    if (indexArray == null)
      return;
    indexArray.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDissolveComponent dissolveComponent = ReferencePool.Acquire<CommonDissolveComponent>();
    dissolveComponent.m_IsReverse = this.m_IsReverse?.Copy();
    dissolveComponent.DissolveInv = this.DissolveInv?.Copy();
    SharedPInt[] indexArray = this.m_IndexArray;
    dissolveComponent.m_IndexArray = indexArray != null ? indexArray.Copy() : (SharedPInt[]) null;
    dissolveComponent.m_TargetUnit = this.m_TargetUnit?.Copy();
    return (IComponent) dissolveComponent;
  }

  public override void Clear()
  {
    SharedPBool isReverse = this.m_IsReverse;
    if (isReverse != null)
      ((IReference) isReverse).Release();
    SharedPBool dissolveInv = this.DissolveInv;
    if (dissolveInv != null)
      ((IReference) dissolveInv).Release();
    SharedPBeUnit targetUnit = this.m_TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPInt[] indexArray = this.m_IndexArray;
    if (indexArray == null)
      return;
    indexArray.Release();
  }

  public override bool OnEnter()
  {
    BeObject beObject = this.m_TargetUnit?.Value?.beObject;
    if ((Object) beObject == (Object) null)
    {
      LogManager.LogError("@策划 溶解组件 目标为null");
      return false;
    }
    DissolveScript dissolveScript = beObject.dissolveScript;
    if (!(bool) (Object) dissolveScript)
    {
      LogManager.LogError($"@策划 对象={beObject.name} 没有溶解组件");
      return false;
    }
    SharedPInt[] indexArray = this.m_IndexArray;
    if ((indexArray != null ? (indexArray.Length != 0 ? 1 : 0) : 0) != 0)
    {
      SharedPBool isReverse = this.m_IsReverse;
      DissolveInteractionType disType = (isReverse != null ? (isReverse.Value ? 1 : 0) : 0) == 0 ? DissolveInteractionType.Normal : DissolveInteractionType.Inverse;
      SharedPBool dissolveInv = this.DissolveInv;
      bool flag = dissolveInv != null && dissolveInv.Value;
      BeUnit owner = this.Owner;
      float timeScale = owner != null ? owner.TimeScale : 1f;
      foreach (SharedPInt index in this.m_IndexArray)
      {
        if (index != null && index.Value >= 0)
          dissolveScript.StartDissolve(disType, flag ? 1 : 0, index.Value, timeScale: timeScale);
      }
      return true;
    }
    LogManager.LogError("@策划 溶解组件 m_IndexArray 配置为空");
    return false;
  }

  public override bool OnExit() => true;
}
