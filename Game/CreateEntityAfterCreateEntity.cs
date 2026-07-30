// Decompiled with JetBrains decompiler
// Type: CreateEntityAfterCreateEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class CreateEntityAfterCreateEntity : BuffComponentBase
{
  public SharedPFloat m_WaveCount;
  public CreateEntityAfterCreateEntity.CreateWave[] m_CreateWaves;

  public override void OnAwake(int uid)
  {
    this.m_WaveCount?.SafeSetReferenceID(uid);
    CreateEntityAfterCreateEntity.CreateWave[] createWaves = this.m_CreateWaves;
    if (createWaves == null)
      return;
    createWaves.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CreateEntityAfterCreateEntity afterCreateEntity = ReferencePool.Acquire<CreateEntityAfterCreateEntity>();
    afterCreateEntity.m_WaveCount = this.m_WaveCount?.Copy();
    CreateEntityAfterCreateEntity.CreateWave[] createWaves = this.m_CreateWaves;
    afterCreateEntity.m_CreateWaves = createWaves != null ? createWaves.Copy() : (CreateEntityAfterCreateEntity.CreateWave[]) null;
    return (IComponent) afterCreateEntity;
  }

  public override void Clear()
  {
    SharedPFloat waveCount = this.m_WaveCount;
    if (waveCount != null)
      ((IReference) waveCount).Release();
    CreateEntityAfterCreateEntity.CreateWave[] createWaves = this.m_CreateWaves;
    if (createWaves == null)
      return;
    createWaves.Release();
  }

  public override bool OnEnter()
  {
    if (this.m_CreateWaves == null)
      return true;
    EventParams.OnBeforeCreateEntities beforeCreateEntities;
    if (!this.m_Buff.TryGetEventArg<EventParams.OnBeforeCreateEntities>(BuffTriggerEventType.OnBeforeCreateEntities, out beforeCreateEntities))
    {
      LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnBeforeCreateEntities}参数失败，请检查配置");
      return false;
    }
    EntityMetaInfo info = beforeCreateEntities.Info;
    EntityComposer composer = beforeCreateEntities.Composer;
    SharedPFloat waveCount = this.m_WaveCount;
    int num1 = waveCount != null ? (int) waveCount.Value : 0;
    for (int index = 0; index < num1; ++index)
    {
      if (index >= this.m_CreateWaves.Length)
      {
        LogManager.BCLogError((BuffComponentBase) this, $"创建实体后创建实体的数量配置不匹配: {num1}, {this.m_CreateWaves.Length}");
      }
      else
      {
        CreateEntityAfterCreateEntity.CreateWave createWave = this.m_CreateWaves[index];
        SharedPFloat delayTime = createWave.m_DelayTime;
        int num2 = delayTime != null ? (int) delayTime.Value : 0;
        if (num2 > 0)
          Timing.CallDelayed((float) num2 / 1000f, createWave.m_Segment, new Action(CreateEntities));
        else
          CreateEntities();
      }
    }
    return base.OnEnter();

    void CreateEntities()
    {
      Singleton<EntityManager>.instance.NewCreateEntitiesAsync(info, composer, ContextType.BUFF, false);
      composer?.UnUse();
    }
  }

  public class CreateWave
  {
    public SharedPFloat m_DelayTime;
    public MEC.Segment m_Segment;

    public void SafeSetReferenceID(int uid) => this.m_DelayTime?.SafeSetReferenceID(uid);

    public CreateEntityAfterCreateEntity.CreateWave Copy()
    {
      return new CreateEntityAfterCreateEntity.CreateWave()
      {
        m_DelayTime = this.m_DelayTime?.Copy(),
        m_Segment = this.m_Segment
      };
    }

    public void Release()
    {
      SharedPFloat delayTime = this.m_DelayTime;
      if (delayTime == null)
        return;
      ((IReference) delayTime).Release();
    }
  }
}
