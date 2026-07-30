// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromInputFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromInputFloat : EditorControlFrom<float>
{
  public float Value;

  public override void Init()
  {
  }

  public override bool TryGetValue(out float value)
  {
    value = this.Value;
    return true;
  }
}
