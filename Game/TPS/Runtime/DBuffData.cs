// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DBuffData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[CreateAssetMenu(fileName = "Buff", menuName = "HuanMu/RORRelics/CreatBuff")]
public class DBuffData : DDataBase
{
  public BuffEvent[] buffEventArray = new BuffEvent[0];

  public float Val1 => this._valueSht.Val_1;

  public float Val2 => this._valueSht.Val_2;

  public float Val3 => this._valueSht.Val_3;

  public float Val4 => this._valueSht.Val_4;

  public float Val5 => this._valueSht.Val_5;

  public float Val6 => this._valueSht.Val_6;

  public float Val7 => this._valueSht.Val_7;

  public float Val8 => this._valueSht.Val_8;

  public float Val9 => this._valueSht.Val_9;

  public float Val10 => this._valueSht.Val_10;

  public string BuffName => this._valueSht.Name;

  public string ZH_Name => this._buffSht?.ShowName ?? "";

  public string ZH_Text => this._buffSht?.Describe ?? "";

  public BuffType BuffType => this._buffSht.BuffType;

  public BuffFlag[] BuffImmuneFlags => this._buffSht.BuffImmuneFlag;

  public BuffFlag[] BuffFlags => this._buffSht.BuffFlag;

  public TPSData.AttributeType[] AttributeType => this._buffSht.AttributeType;

  public float[] ModifyAttributeValue => this._buffSht.ModifyAttributeAdd;

  public int MaxStack => this._buffSht.MaxStack;

  public int TagLevel => this._buffSht.TagLevel;

  public int Duration => this._buffSht.Duration;

  public int IntervalTime => this._buffSht.IntervalTime;

  public int Show => this._buffSht.Show;

  public int ValueID => this._valueSht.ID;

  public int BuffID => this._buffSht.ID;

  private AllValueSht _valueSht { get; set; }

  private BuffSht _buffSht { get; set; }

  public override void LoadSheet()
  {
    this._buffSht = Singleton<ExcelDataLoader>.GetInstance().Get<BuffSht>(this.id) ?? Singleton<ExcelDataLoader>.GetInstance().Get<BuffSht>(9999999);
    this._valueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(this.id) ?? Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(9999999);
  }

  public DBuffData Copy()
  {
    DBuffData dbuffData = ReferencePool.AcquireScriptableObject<DBuffData>();
    if (this.buffEventArray == null)
      LogManager.LogError($"{{@检查配置 BuffID:{this.id} buffEventArray == null}}");
    dbuffData.buffEventArray = GameFramework.Pool.ArrayPool<BuffEvent>.Shared.Rent(this.buffEventArray.Length);
    for (int index = 0; index < this.buffEventArray.Length; ++index)
      dbuffData.buffEventArray[index] = this.buffEventArray[index]?.Copy();
    return dbuffData;
  }

  public override void Clear()
  {
    if (this.buffEventArray != null)
    {
      for (int index = 0; index < this.buffEventArray.Length; ++index)
      {
        BuffEvent buffEvent = this.buffEventArray[index];
        if (buffEvent != null)
          ((IReference) buffEvent).Release();
      }
      GameFramework.Pool.ArrayPool<BuffEvent>.Shared.Return(this.buffEventArray, true);
    }
    base.Clear();
  }

  public void Dispose() => ReferencePool.Release((IReference) this);

  public void ResetReferenceID()
  {
    if (this.buffEventArray == null)
      return;
    for (int index = 0; index < this.buffEventArray.Length; ++index)
      this.buffEventArray[index]?.ResetReferenceID();
  }
}
