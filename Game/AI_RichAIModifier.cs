// Decompiled with JetBrains decompiler
// Type: AI_RichAIModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AI_RichAIModifier : 
  IUnitModifier,
  IDynamicReference,
  IDynamicCopy<IUnitModifier>,
  IReference
{
  public SharedPBool m_OpenRichAI;
  public SharedPFloat m_RichRadius;
  public SharedPFloat m_RichRHeight;

  public void SafeSetReferenceID(int uid)
  {
    this.m_OpenRichAI?.SafeSetReferenceID(uid);
    this.m_RichRadius?.SafeSetReferenceID(uid);
    this.m_RichRHeight?.SafeSetReferenceID(uid);
  }

  public IUnitModifier Copy()
  {
    AI_RichAIModifier aiRichAiModifier = ReferencePool.Acquire<AI_RichAIModifier>();
    aiRichAiModifier.m_OpenRichAI = this.m_OpenRichAI?.Copy();
    aiRichAiModifier.m_RichRadius = this.m_RichRadius?.Copy();
    aiRichAiModifier.m_RichRHeight = this.m_RichRHeight?.Copy();
    return (IUnitModifier) aiRichAiModifier;
  }

  public void Clear()
  {
    SharedPBool openRichAi = this.m_OpenRichAI;
    if (openRichAi != null)
      ((IReference) openRichAi).Release();
    SharedPFloat richRadius = this.m_RichRadius;
    if (richRadius != null)
      ((IReference) richRadius).Release();
    SharedPFloat richRheight = this.m_RichRHeight;
    if (richRheight == null)
      return;
    ((IReference) richRheight).Release();
  }

  public void Modifier(BeUnit beUnit)
  {
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
      return;
    if (beUnit.beObject is BeAIObject beObject)
    {
      if ((Object) beObject.AI == (Object) null)
      {
        LogManager.LogError($"@策划 obj={beObject} 没找到RichAI组件");
      }
      else
      {
        if (this.m_OpenRichAI != null)
          beObject.ChangeAStartState(this.m_OpenRichAI.Value);
        if (this.m_RichRadius != null)
          beObject.AI.radius = this.m_RichRadius.Value;
        if (this.m_RichRHeight == null)
          return;
        beObject.AI.height = this.m_RichRHeight.Value;
      }
    }
    else
      LogManager.LogError($"@策划 obj={beUnit.beObject} 不是AI对象");
  }
}
