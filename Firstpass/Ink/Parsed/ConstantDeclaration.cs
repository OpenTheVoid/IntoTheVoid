// Decompiled with JetBrains decompiler
// Type: Ink.Parsed.ConstantDeclaration
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Parsed;

public class ConstantDeclaration : Object
{
  public string constantName => this.constantIdentifier?.name;

  public Identifier constantIdentifier { get; protected set; }

  public Expression expression { get; protected set; }

  public ConstantDeclaration(Identifier name, Expression assignedExpression)
  {
    this.constantIdentifier = name;
    if (!(bool) (Object) assignedExpression)
      return;
    this.expression = this.AddContent<Expression>(assignedExpression);
  }

  public override Ink.Runtime.Object GenerateRuntimeObject() => (Ink.Runtime.Object) null;

  public override void ResolveReferences(Story context)
  {
    base.ResolveReferences(context);
    context.CheckForNamingCollisions((Object) this, this.constantIdentifier, Story.SymbolType.Var);
  }

  public override string typeName => "Constant";
}
