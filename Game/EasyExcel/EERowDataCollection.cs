// Decompiled with JetBrains decompiler
// Type: EasyExcel.EERowDataCollection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EasyExcel;

public abstract class EERowDataCollection : ScriptableObject
{
  public string ExcelFileName;
  public string ExcelSheetName;
  public string KeyFieldName;

  public abstract void AddData(EERowData data);

  public abstract int GetDataCount();

  public abstract EERowData GetData(int index);

  public abstract void OnAfterSerialized();
}
