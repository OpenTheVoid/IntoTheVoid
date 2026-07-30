// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class BuffModifier : IReference, IDynamicEditorInit
{
  public BuffModifier.AddOrRemove m_AddOrRemove;
  public SharedPInt m_BuffID;
  public SharedPFloat m_Layer;
  public SharedPFloat m_ChangeMaxLayer;
  public SharedParams[] sourceParamsList;
  public SharedPBool BlockAfterAddBuff;

  public void EditorInit()
  {
    this.m_BuffID = SharedPInt.Acquire();
    this.m_Layer = SharedPFloat.Acquire();
    this.m_ChangeMaxLayer = SharedPFloat.Acquire();
    this.sourceParamsList = new SharedParams[0];
  }

  public void OnAwake(int uid)
  {
    this.m_BuffID?.SafeSetReferenceID(uid);
    this.m_Layer?.SafeSetReferenceID(uid);
    this.m_ChangeMaxLayer?.SafeSetReferenceID(uid);
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.SafeSetReferenceID(uid);
    this.BlockAfterAddBuff?.SafeSetReferenceID(uid);
  }

  public BuffModifier Copy()
  {
    BuffModifier buffModifier = ReferencePool.Acquire<BuffModifier>();
    buffModifier.m_AddOrRemove = this.m_AddOrRemove;
    buffModifier.m_BuffID = this.m_BuffID?.Copy();
    buffModifier.m_Layer = this.m_Layer?.Copy();
    buffModifier.m_ChangeMaxLayer = this.m_ChangeMaxLayer?.Copy();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    buffModifier.sourceParamsList = sourceParamsList != null ? sourceParamsList.Copy() : (SharedParams[]) null;
    buffModifier.BlockAfterAddBuff = this.BlockAfterAddBuff?.Copy();
    return buffModifier;
  }

  public void Clear()
  {
    SharedPInt buffId = this.m_BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPFloat layer = this.m_Layer;
    if (layer != null)
      ((IReference) layer).Release();
    SharedPFloat changeMaxLayer = this.m_ChangeMaxLayer;
    if (changeMaxLayer != null)
      ((IReference) changeMaxLayer).Release();
    SharedParams[] sourceParamsList = this.sourceParamsList;
    if (sourceParamsList != null)
      sourceParamsList.Release();
    SharedPBool blockAfterAddBuff = this.BlockAfterAddBuff;
    if (blockAfterAddBuff == null)
      return;
    ((IReference) blockAfterAddBuff).Release();
  }

  public enum AddOrRemove : byte
  {
    添加,
    移除,
  }
}
