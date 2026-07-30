// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadUndo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadUndo
{
  public static void LegacyRegisterSceneUndo(string name)
  {
  }

  public static void LegacyRegisterUndo(Object obj, string name)
  {
  }

  public static void DestroyObjectImmediate(GameObject gameObject)
  {
  }

  public static void RecordObject(Object obj, string name)
  {
  }

  public static void RecordObject2(Object obj, string name)
  {
    MadUndo.RecordObject(obj, name);
    MadUndo.LegacyRegisterUndo(obj, name);
  }

  public static void RegisterCreatedObjectUndo(Object obj, string name)
  {
  }
}
