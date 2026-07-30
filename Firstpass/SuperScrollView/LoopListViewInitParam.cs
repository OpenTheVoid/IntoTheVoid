// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopListViewInitParam
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace SuperScrollView;

public class LoopListViewInitParam
{
  public float mDistanceForRecycle0 = 300f;
  public float mDistanceForNew0 = 200f;
  public float mDistanceForRecycle1 = 300f;
  public float mDistanceForNew1 = 200f;
  public float mSmoothDumpRate = 0.3f;
  public float mSnapFinishThreshold = 0.01f;
  public float mSnapVecThreshold = 145f;
  public float mItemDefaultWithPaddingSize = 20f;

  public static LoopListViewInitParam CopyDefaultInitParam() => new LoopListViewInitParam();
}
