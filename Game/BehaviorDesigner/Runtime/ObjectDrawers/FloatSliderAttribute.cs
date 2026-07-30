// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.ObjectDrawers.FloatSliderAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;

#nullable disable
namespace BehaviorDesigner.Runtime.ObjectDrawers;

public class FloatSliderAttribute : ObjectDrawerAttribute
{
  public float min;
  public float max;

  public FloatSliderAttribute(float min, float max)
  {
    this.min = min;
    this.max = max;
  }
}
