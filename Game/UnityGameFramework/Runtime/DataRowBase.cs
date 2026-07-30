// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DataRowBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.DataTable;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class DataRowBase : IDataRow
{
  public abstract int Id { get; }

  public virtual bool ParseDataRow(string dataRowString, object userData) => false;

  public virtual bool ParseDataRow(
    byte[] dataRowBytes,
    int startIndex,
    int length,
    object userData)
  {
    return false;
  }
}
