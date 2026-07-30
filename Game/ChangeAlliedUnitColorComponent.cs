// Decompiled with JetBrains decompiler
// Type: ChangeAlliedUnitColorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ChangeAlliedUnitColorComponent : BuffComponentBase
{
  public SharedPBeUnit m_TargetUnit;

  public override void OnAwake(int uid) => this.m_TargetUnit?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    ChangeAlliedUnitColorComponent unitColorComponent = ReferencePool.Acquire<ChangeAlliedUnitColorComponent>();
    unitColorComponent.m_TargetUnit = this.m_TargetUnit?.Copy();
    return (IComponent) unitColorComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.m_TargetUnit;
    if (targetUnit == null)
      return;
    ((IReference) targetUnit).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_BuffTarget == null || this.m_BuffTarget.Invalid())
      return false;
    BeUnit beUnit = this.m_TargetUnit?.Value ?? this.m_BuffTarget.OriginalCreator;
    if (beUnit == null || beUnit.Invalid())
      return false;
    Dictionary<string, Color> renderGroupAreaColor = Singleton<CharacterFrameColorMgr>.instance.GetSkinRenderGroupAreaColor(beUnit.beObject.skinRenderGroup);
    if (renderGroupAreaColor != null && renderGroupAreaColor.Count > 0)
    {
      foreach (KeyValuePair<string, Color> keyValuePair in renderGroupAreaColor)
        this.m_BuffTarget.beObject.skinRenderGroup.ChangeMatProperty(keyValuePair.Key, keyValuePair.Value);
    }
    Singleton<CharacterFrameColorMgr>.instance.CopyAdvColor(this.m_BuffTarget.beObject.skinRenderGroup, beUnit.beObject.skinRenderGroup);
    return true;
  }

  public override bool OnExit() => true;
}
