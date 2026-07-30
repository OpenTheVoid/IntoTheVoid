// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureCheckResources
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Fsm;
using GameFramework.Procedure;
using GameFramework.Resource;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class ProcedureCheckResources : ProcedureBase
{
  private bool m_CheckResourcesComplete;
  private bool m_NeedUpdateResources;
  private int m_UpdateResourceCount;
  private long m_UpdateResourceTotalCompressedLength;

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_CheckResourcesComplete = false;
    this.m_NeedUpdateResources = false;
    this.m_UpdateResourceCount = 0;
    this.m_UpdateResourceTotalCompressedLength = 0L;
    GameEntry.Resource.CheckResources(new CheckResourcesCompleteCallback(this.OnCheckResourcesComplete));
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_CheckResourcesComplete)
      return;
    if (this.m_NeedUpdateResources)
    {
      procedureOwner.SetData<VarInt32>("UpdateResourceCount", (VarInt32) this.m_UpdateResourceCount);
      procedureOwner.SetData<VarInt64>("UpdateResourceTotalCompressedLength", (VarInt64) this.m_UpdateResourceTotalCompressedLength);
      (this).ChangeState<ProcedureUpdateResources>(procedureOwner);
    }
    else
      (this).ChangeState<ProcedureLaunch>(procedureOwner);
  }

  private void OnCheckResourcesComplete(
    int movedCount,
    int removedCount,
    int updateCount,
    long updateTotalLength,
    long updateTotalCompressedLength)
  {
    this.m_CheckResourcesComplete = true;
    this.m_NeedUpdateResources = updateCount > 0;
    this.m_UpdateResourceCount = updateCount;
    this.m_UpdateResourceTotalCompressedLength = updateTotalCompressedLength;
  }
}
