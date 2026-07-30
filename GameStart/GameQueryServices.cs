// Decompiled with JetBrains decompiler
// Type: GameQueryServices
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using YooAsset;

#nullable disable
public class GameQueryServices : IBuildinQueryServices
{
  public static bool CompareFileCRC;

  public bool Query(string packageName, string fileName, string fileCRC)
  {
    return StreamingAssetsHelper.FileExists(packageName, fileName, fileCRC);
  }
}
