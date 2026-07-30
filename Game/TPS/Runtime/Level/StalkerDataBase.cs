// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.StalkerDataBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.RunTime.Level;

public abstract class StalkerDataBase : IStalkerData, IDisposable
{
  protected readonly object lockObject = new object();
  protected float currentStalkerWeight;
  protected bool isReadyToSpawnStalkerEnemy;
  protected bool isDisposed;
  protected ILevelStalkData levelStalkerData;

  public bool IsReadyToSpawnStalkerEnemy
  {
    get
    {
      lock (this.lockObject)
        return this.isReadyToSpawnStalkerEnemy;
    }
  }

  public float CurrentStalkerWeight
  {
    get
    {
      lock (this.lockObject)
        return this.currentStalkerWeight;
    }
  }

  public StalkerDataBase(ILevelStalkData stalkData) => this.levelStalkerData = stalkData;

  public virtual void Initialize()
  {
    string errorMessage;
    if (!StalkerConfigValidator.ValidateConfig(out errorMessage))
    {
      LogManager.LogError(errorMessage);
    }
    else
    {
      lock (this.lockObject)
      {
        this.isDisposed = false;
        this.isReadyToSpawnStalkerEnemy = false;
        this.currentStalkerWeight = Singleton<LevelManager>.instance.levelBeginRes.StalkerWeight;
      }
      this.InitializeSpecificAsync();
    }
  }

  protected abstract void InitializeSpecificAsync();

  public virtual void ReceiveStalkerDropResponse(StalkerDropResponse response)
  {
    lock (this.lockObject)
    {
      this.isReadyToSpawnStalkerEnemy = false;
      if (response == null || response.EnemyID <= 0)
        return;
      this.currentStalkerWeight = 0.0f;
    }
  }

  public void SetStalkerWeight(float weight)
  {
    lock (this.lockObject)
      this.currentStalkerWeight = weight;
  }

  protected void SetReadyToSpawn(bool ready)
  {
    lock (this.lockObject)
      this.isReadyToSpawnStalkerEnemy = ready;
  }

  protected void IncrementWeight(float increment)
  {
    lock (this.lockObject)
      this.currentStalkerWeight += increment;
  }

  public virtual void Dispose()
  {
    lock (this.lockObject)
    {
      if (this.isDisposed)
        return;
      this.isDisposed = true;
    }
    this.DisposeSpecific();
    this.levelStalkerData = (ILevelStalkData) null;
    this.isReadyToSpawnStalkerEnemy = false;
  }

  protected abstract void DisposeSpecific();
}
