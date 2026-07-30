// Decompiled with JetBrains decompiler
// Type: ResourceSheetMananger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class ResourceSheetMananger : Singleton<ResourceSheetMananger>
{
  public static string GetName(int resID)
  {
    return ((ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht)))?.Name;
  }

  public static bool GetPathWithException(int resID, ref string path)
  {
    path = string.Empty;
    ResourceSht resourceSht = (ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht));
    if (resourceSht == null)
      throw new GameFrameworkException (GameFramework.Utility.Text.Format<int>("[ResourceSht] GetPath with invalid id '{0}'.", resID));
    if (string.IsNullOrEmpty(resourceSht.Path))
      return false;
    path = resourceSht.Path;
    return true;
  }

  public static bool GetPath(int resID, ref string path)
  {
    path = string.Empty;
    ResourceSht resourceSht = (ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht));
    if (resourceSht == null || string.IsNullOrEmpty(resourceSht.Path))
      return false;
    path = resourceSht.Path;
    return true;
  }

  public static ResourceType GetResourceType(int resID)
  {
    ResourceSht resourceSht = (ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht));
    return resourceSht == null ? ResourceType.Null : resourceSht.ResourceType;
  }

  public static bool GetPath(int resID, ref string path, out ResourceType resType)
  {
    resType = ResourceType.Model;
    path = string.Empty;
    ResourceSht resourceSht = (ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht));
    if (resourceSht == null)
      return false;
    resType = resourceSht.ResourceType;
    if (string.IsNullOrEmpty(resourceSht.Path))
      return false;
    path = resourceSht.Path;
    return true;
  }

  public static bool GetDevPath(int resID, ref string path)
  {
    ResourceSht resourceSht = (ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht));
    if (resourceSht == null)
    {
      path = "";
      return false;
    }
    path = resourceSht.Path;
    return true;
  }

  public static bool GetReleasePath(int resID, ref string path)
  {
    ResourceSht resourceSht = (ResourceSht) Singleton<ExcelDataLoader>.GetInstance().Get(resID, typeof (ResourceSht));
    if (resourceSht == null)
    {
      path = "";
      return false;
    }
    path = resourceSht.Path;
    return true;
  }

  public static string GetType(string type)
  {
    switch (type)
    {
      case "Name":
      case "Path":
      case "_Par":
      case "FileName":
      case "BigPic":
      case "Icon":
        return "string";
      case "RecourceClass":
        return "RecourceClass";
      case "Order":
        return "int";
      default:
        return "";
    }
  }
}
