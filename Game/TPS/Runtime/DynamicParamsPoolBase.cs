// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicParamsPoolBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Editor;

#nullable disable
namespace TPS.RunTime;

public abstract class DynamicParamsPoolBase
{
  public abstract void Clear();

  public abstract string GetDynParamsName(int id);

  public abstract void LoadDynVars(VariableData varData);

  public abstract void SetParams<T>(int excelID, int hashKey, int uid, T @params);

  public abstract T GetParams<T>(int excelID, int hashKey, int uid);

  public abstract string LogParams(int excelID, int uid);
}
