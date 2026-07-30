// Decompiled with JetBrains decompiler
// Type: CommonSelectEntityUnitToDestroy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSelectEntityUnitToDestroy : CommonComponentBase
{
  public SharedPBeUnit m_Entity;

  public override void EditorInit() => this.m_Entity = SharedPBeUnit.Acquire();

  public override void OnAwake(int uid) => this.m_Entity?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSelectEntityUnitToDestroy entityUnitToDestroy = ReferencePool.Acquire<CommonSelectEntityUnitToDestroy>();
    entityUnitToDestroy.m_Entity = this.m_Entity?.Copy();
    return (IComponent) entityUnitToDestroy;
  }

  public override void Clear()
  {
    SharedPBeUnit entity = this.m_Entity;
    if (entity == null)
      return;
    ((IReference) entity).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.m_Entity?.Value;
    if (beUnit == null)
    {
      LogManager.LogError($"@策划 [选择指定实体单位删除] 组件 实体单位 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    if (beUnit is EntityUnit entityUnit)
      entityUnit.SetDestroyed();
    return true;
  }
}
