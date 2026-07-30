// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.UseSkillBehaviorRef
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Modular")]
[TaskName("使用技能")]
public class UseSkillBehaviorRef : ExtendBehaviorReference
{
  private string TokenNumMap = nameof (TokenNum);
  private string SkillIndexMap = nameof (SkillIndex);
  private string TokenTypeMap = nameof (TokenType);
  public SharedInt TokenNum;
  public SharedInt SkillIndex;
  public SharedTokenType TokenType;

  protected override void RewriteVariables()
  {
    this.overrideValDict = new Dictionary<string, SharedVariable>()
    {
      {
        this.TokenNumMap,
        (SharedVariable) this.TokenNum
      },
      {
        this.SkillIndexMap,
        (SharedVariable) this.SkillIndex
      },
      {
        this.TokenTypeMap,
        (SharedVariable) this.TokenType
      }
    };
  }

  public override void OnReset() => base.OnReset();
}
