// Decompiled with JetBrains decompiler
// Type: CommonInterface.CustomIntText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Component;
using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public class CustomIntText : StringTextBase
{
  public ControlFrom<int> From;
  public IFormat<int> Format;

  public override void SafeSetReferenceID(int uid) => this.From?.SafeSetReferenceID(uid);

  public override IStringText Copy()
  {
    CustomIntText customIntText = ReferencePool.Acquire<CustomIntText>();
    customIntText.From = this.From?.Copy();
    return (IStringText) customIntText;
  }

  public override void Clear()
  {
    ControlFrom<int> from = this.From;
    if (from == null)
      return;
    ((IReference) from).Release();
  }

  public override bool TryGet(out string text)
  {
    text = "";
    if (this.From == null)
      return false;
    this.From.Init();
    int input;
    if (!this.From.TryGetValue(out input))
      return false;
    text = input.ToString();
    if (this.Format == null)
      return true;
    text = this.Format.Output(input);
    return true;
  }
}
