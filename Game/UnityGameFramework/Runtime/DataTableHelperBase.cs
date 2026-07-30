// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DataTableHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.DataTable;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class DataTableHelperBase : 
  MonoBehaviour,
  IDataProviderHelper<DataTableBase>,
  IDataTableHelper
{
  public abstract bool ReadData(
    DataTableBase dataTable,
    string dataTableAssetName,
    object dataTableAsset,
    object userData);

  public abstract bool ReadData(
    DataTableBase dataTable,
    string dataTableAssetName,
    byte[] dataTableBytes,
    int startIndex,
    int length,
    object userData);

  public abstract bool ParseData(DataTableBase dataTable, string dataTableString, object userData);

  public abstract bool ParseData(
    DataTableBase dataTable,
    byte[] dataTableBytes,
    int startIndex,
    int length,
    object userData);

  public abstract void ReleaseDataAsset(DataTableBase dataTable, object dataTableAsset);
}
