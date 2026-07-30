// Decompiled with JetBrains decompiler
// Type: CommonGetPosByDirComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class CommonGetPosByDirComponent : CommonComponentBase
{
  public DirectionType m_DirectionType;
  public SharedPBool m_SetFallbackDir;
  public DirectionType m_FallbackDirType;
  public SharedPVector3 m_DirectionOffset;
  public SharedPFloat m_Distance;
  public SharedPVector3 R_Pos;

  public override void OnAwake(int uid)
  {
    this.m_SetFallbackDir?.SafeSetReferenceID(uid);
    this.m_DirectionOffset?.SafeSetReferenceID(uid);
    this.m_Distance?.SafeSetReferenceID(uid);
    this.R_Pos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetPosByDirComponent posByDirComponent = ReferencePool.Acquire<CommonGetPosByDirComponent>();
    posByDirComponent.m_DirectionType = this.m_DirectionType;
    posByDirComponent.m_SetFallbackDir = this.m_SetFallbackDir?.Copy();
    posByDirComponent.m_FallbackDirType = this.m_FallbackDirType;
    posByDirComponent.m_DirectionOffset = this.m_DirectionOffset?.Copy();
    posByDirComponent.m_Distance = this.m_Distance?.Copy();
    posByDirComponent.R_Pos = this.R_Pos?.Copy();
    return (IComponent) posByDirComponent;
  }

  public override void Clear()
  {
    SharedPBool setFallbackDir = this.m_SetFallbackDir;
    if (setFallbackDir != null)
      ((IReference) setFallbackDir).Release();
    SharedPVector3 directionOffset = this.m_DirectionOffset;
    if (directionOffset != null)
      ((IReference) directionOffset).Release();
    SharedPFloat distance = this.m_Distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPVector3 rPos = this.R_Pos;
    if (rPos == null)
      return;
    ((IReference) rPos).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.SKill:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.Buff:
        this.Invoke(this.Self.OriginalCreator, this.Self, ((BuffUnit) this.Self).Target?.GetBeUnit());
        break;
    }
    return base.OnEnter();
  }

  public bool Invoke(BeUnit caster, BaseUnit self, BeUnit target)
  {
    if (self == null)
      return true;
    SharedPBool setFallbackDir = this.m_SetFallbackDir;
    bool returnDefaultDir = setFallbackDir != null && !setFallbackDir.Value;
    Vector3 resultDir;
    if (!CommonDirectionChooseComponent.DirectionMapper(caster, self, this.m_DirectionType, returnDefaultDir, out resultDir, Vector3.zero))
      CommonDirectionChooseComponent.DirectionMapper(caster, self, this.m_FallbackDirType, true, out resultDir, Vector3.zero);
    Vector3 vector3 = resultDir.normalized + this.m_DirectionOffset.Value;
    this.R_Pos.Value = CommonComponentBase.GetOwner(caster, self, target).beObject.transform.position + vector3 * this.m_Distance.Value;
    return true;
  }
}
