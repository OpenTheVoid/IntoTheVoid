// Decompiled with JetBrains decompiler
// Type: CommonGetGameconfigSheetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetGameconfigSheetData : CommonComponentBase
{
  public SharedPInt R_CardChestPrice;
  public SharedPInt R_CardUpgradePrice;
  public CommonGetGameconfigSheetData.IGetValueFromArray AltarPrice;
  public CommonGetGameconfigSheetData.IGetValueFromArray AltarCardPrice;

  public override void OnAwake(int uid)
  {
    this.R_CardChestPrice?.SafeSetReferenceID(uid);
    this.R_CardUpgradePrice?.SafeSetReferenceID(uid);
    this.AltarPrice?.SafeSetReferenceID(uid);
    this.AltarCardPrice?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetGameconfigSheetData gameconfigSheetData = ReferencePool.Acquire<CommonGetGameconfigSheetData>();
    gameconfigSheetData.R_CardChestPrice = this.R_CardChestPrice?.Copy();
    gameconfigSheetData.R_CardUpgradePrice = this.R_CardUpgradePrice?.Copy();
    gameconfigSheetData.AltarPrice = this.AltarPrice?.Copy();
    gameconfigSheetData.AltarCardPrice = this.AltarCardPrice?.Copy();
    return (IComponent) gameconfigSheetData;
  }

  public override void Clear()
  {
    SharedPInt rCardChestPrice = this.R_CardChestPrice;
    if (rCardChestPrice != null)
      ((IReference) rCardChestPrice).Release();
    SharedPInt cardUpgradePrice = this.R_CardUpgradePrice;
    if (cardUpgradePrice != null)
      ((IReference) cardUpgradePrice).Release();
    CommonGetGameconfigSheetData.IGetValueFromArray altarPrice = this.AltarPrice;
    if (altarPrice != null)
      ((IReference) altarPrice).Release();
    CommonGetGameconfigSheetData.IGetValueFromArray altarCardPrice = this.AltarCardPrice;
    if (altarCardPrice == null)
      return;
    ((IReference) altarCardPrice).Release();
  }

  public override bool OnEnter()
  {
    this.R_CardChestPrice?.SetValue(300);
    this.R_CardUpgradePrice?.SetValue(300);
    this.AltarPrice?.SetIntValue(GameConfigUtilities.AltarPrice);
    this.AltarCardPrice?.SetIntValue(GameConfigUtilities.AltarCardPrice);
    return true;
  }

  public override bool OnExit() => true;

  public interface IGetValueFromArray : 
    IDynamicReference,
    IDynamicCopy<CommonGetGameconfigSheetData.IGetValueFromArray>,
    IReference
  {
    void SetIntValue(int[] intArray);
  }

  public class IntValue : 
    CommonGetGameconfigSheetData.IGetValueFromArray,
    IDynamicReference,
    IDynamicCopy<CommonGetGameconfigSheetData.IGetValueFromArray>,
    IReference
  {
    public SharedPInt R_Value;
    public SharedPInt Index;

    public void SafeSetReferenceID(int id)
    {
      this.R_Value?.SafeSetReferenceID(id);
      this.Index?.SafeSetReferenceID(id);
    }

    public CommonGetGameconfigSheetData.IGetValueFromArray Copy()
    {
      return (CommonGetGameconfigSheetData.IGetValueFromArray) new CommonGetGameconfigSheetData.IntValue()
      {
        R_Value = this.R_Value?.Copy(),
        Index = this.Index?.Copy()
      };
    }

    public void SetIntValue(int[] intArray)
    {
      if (intArray == null)
        LogManager.LogError("@策划 [获取GameConfig数据] 组件 intArray == null");
      else if (this.R_Value == null)
      {
        LogManager.LogError("@策划 [获取GameConfig数据] 组件 R_Value 未初始化");
      }
      else
      {
        int index = 0;
        if (this.Index == null)
          LogManager.LogError("@策划 [获取GameConfig数据] 组件 Index == null");
        else
          index = this.Index.Value;
        int num;
        if (index > intArray.Length)
        {
          LogManager.LogError("@策划 [获取GameConfig数据] index >   intArray.Length");
          num = 0;
        }
        else
          num = intArray[index];
        this.R_Value?.SetValue(num);
      }
    }

    public void Clear()
    {
      SharedPInt rValue = this.R_Value;
      if (rValue != null)
        ((IReference) rValue).Release();
      SharedPInt index = this.Index;
      if (index == null)
        return;
      ((IReference) index).Release();
    }
  }
}
