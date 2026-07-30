// Decompiled with JetBrains decompiler
// Type: GetSkillCreaterAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetSkillCreaterAttrComponent : SkillComponentBase
{
  public SharedPVector3 m_VectorValue;
  public GetSkillCreaterAttrComponent.EntityMonoType m_Type;

  public override void EditorInit() => this.m_VectorValue = SharedPVector3.Acquire();

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_SkillUnit);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    BeObject beObject = SkillComponentBase.GetCasterFromContext(context).beObject;
    if (!(bool) (Object) beObject)
      return;
    if (this.m_Type == GetSkillCreaterAttrComponent.EntityMonoType.Scale)
    {
      this.m_VectorValue?.SetValue(uid, beObject.transform.localScale);
    }
    else
    {
      if (this.m_Type != GetSkillCreaterAttrComponent.EntityMonoType.Euler)
        return;
      this.m_VectorValue?.SetValue(uid, beObject.transform.localEulerAngles);
    }
  }

  public override bool OnExit() => true;

  public enum EntityMonoType : byte
  {
    Scale,
    Euler,
  }
}
