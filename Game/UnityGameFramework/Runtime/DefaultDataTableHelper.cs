// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultDataTableHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.DataTable;
using System;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultDataTableHelper : DataTableHelperBase
{
  private static readonly string BytesAssetExtension = ".bytes";
  private ResourceComponent m_ResourceComponent;

  public override bool ReadData(
    DataTableBase dataTable,
    string dataTableAssetName,
    object dataTableAsset,
    object userData)
  {
    TextAsset textAsset = dataTableAsset as TextAsset;
    if (!((UnityEngine.Object) textAsset != (UnityEngine.Object) null))
      return false;
    return dataTableAssetName.EndsWith(DefaultDataTableHelper.BytesAssetExtension, StringComparison.Ordinal) ? dataTable.ParseData(textAsset.bytes, userData) : dataTable.ParseData(textAsset.text, userData);
  }

  public override bool ReadData(
    DataTableBase dataTable,
    string dataTableAssetName,
    byte[] dataTableBytes,
    int startIndex,
    int length,
    object userData)
  {
    return dataTableAssetName.EndsWith(DefaultDataTableHelper.BytesAssetExtension, StringComparison.Ordinal) ? dataTable.ParseData(dataTableBytes, startIndex, length, userData) : dataTable.ParseData(Utility.Converter.GetString(dataTableBytes, startIndex, length), userData);
  }

  public override bool ParseData(DataTableBase dataTable, string dataTableString, object userData)
  {
    try
    {
      int position = 0;
      string str;
      while ((str = dataTableString.ReadLine(ref position)) != null)
      {
        if (str[0] != '#' && !dataTable.AddDataRow(str, userData))
          return false;
      }
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public override bool ParseData(
    DataTableBase dataTable,
    byte[] dataTableBytes,
    int startIndex,
    int length,
    object userData)
  {
    try
    {
      int num;
      using (MemoryStream input = new MemoryStream(dataTableBytes, startIndex, length, false))
      {
        using (BinaryReader binaryReader = new BinaryReader((Stream) input, Encoding.UTF8))
        {
          for (; binaryReader.BaseStream.Position < binaryReader.BaseStream.Length; binaryReader.BaseStream.Position += (long) num)
          {
            num = binaryReader.Read7BitEncodedInt32();
            if (!dataTable.AddDataRow(dataTableBytes, (int) binaryReader.BaseStream.Position, num, userData))
              return false;
          }
        }
      }
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public override void ReleaseDataAsset(DataTableBase dataTable, object dataTableAsset)
  {
    this.m_ResourceComponent.UnloadAsset(dataTableAsset);
  }

  private void Start()
  {
    this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
    if (!((UnityEngine.Object) this.m_ResourceComponent == (UnityEngine.Object) null))
      return;
    Log.Fatal("Resource component is invalid.");
  }
}
