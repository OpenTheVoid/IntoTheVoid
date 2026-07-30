// Decompiled with JetBrains decompiler
// Type: SuperScrollView.StaggeredGridViewInitParam
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace SuperScrollView;

public class StaggeredGridViewInitParam
{
  public float mDistanceForRecycle0 = 300f;
  public float mDistanceForNew0 = 200f;
  public float mDistanceForRecycle1 = 300f;
  public float mDistanceForNew1 = 200f;
  public float mItemDefaultWithPaddingSize = 20f;

  public static StaggeredGridViewInitParam CopyDefaultInitParam()
  {
    return new StaggeredGridViewInitParam();
  }
}
