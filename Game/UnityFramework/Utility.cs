// Decompiled with JetBrains decompiler
// Type: UnityFramework.Utility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityFramework;

public class Utility
{
  public static void Swap<QT>(ref QT t1, ref QT t2)
  {
    QT qt = t1;
    t1 = t2;
    t2 = qt;
  }
}
