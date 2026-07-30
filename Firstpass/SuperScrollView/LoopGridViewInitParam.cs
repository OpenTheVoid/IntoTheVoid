// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopGridViewInitParam
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace SuperScrollView;

public class LoopGridViewInitParam
{
  public float mSmoothDumpRate = 0.3f;
  public float mSnapFinishThreshold = 0.01f;
  public float mSnapVecThreshold = 145f;

  public static LoopGridViewInitParam CopyDefaultInitParam() => new LoopGridViewInitParam();
}
