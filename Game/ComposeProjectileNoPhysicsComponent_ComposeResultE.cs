// Decompiled with JetBrains decompiler
// Type: ComposeProjectileNoPhysicsComponent_ComposeResultEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class ComposeProjectileNoPhysicsComponent_ComposeResultEx
{
  public static void SafeSetReferenceID(
    this ComposeProjectileNoPhysicsComponent.ComposeResult[] self,
    int uid)
  {
    if (self == null)
      return;
    foreach (ComposeProjectileNoPhysicsComponent.ComposeResult composeResult in self)
      composeResult?.SafeSetReferenceID(uid);
  }

  public static ComposeProjectileNoPhysicsComponent.ComposeResult[] Copy(
    this ComposeProjectileNoPhysicsComponent.ComposeResult[] self)
  {
    if (self == null)
      return (ComposeProjectileNoPhysicsComponent.ComposeResult[]) null;
    ComposeProjectileNoPhysicsComponent.ComposeResult[] composeResultArray = new ComposeProjectileNoPhysicsComponent.ComposeResult[self.Length];
    for (int index = 0; index < self.Length; ++index)
      composeResultArray[index] = self[index]?.Copy();
    return composeResultArray;
  }

  public static void Release(
    this ComposeProjectileNoPhysicsComponent.ComposeResult[] self)
  {
    if (self == null)
      return;
    foreach (ComposeProjectileNoPhysicsComponent.ComposeResult reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
