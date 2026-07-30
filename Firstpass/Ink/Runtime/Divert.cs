// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Divert
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Text;

#nullable disable
namespace Ink.Runtime;

public class Divert : Object
{
  private Path _targetPath;
  private Pointer _targetPointer;
  public PushPopType stackPushType;

  public Path targetPath
  {
    get
    {
      if (this._targetPath != null && this._targetPath.isRelative)
      {
        Object @object = this.targetPointer.Resolve();
        if ((bool) @object)
          this._targetPath = @object.path;
      }
      return this._targetPath;
    }
    set
    {
      this._targetPath = value;
      this._targetPointer = Pointer.Null;
    }
  }

  public Pointer targetPointer
  {
    get
    {
      if (this._targetPointer.isNull)
      {
        Object @object = this.ResolvePath(this._targetPath).obj;
        if (this._targetPath.lastComponent.isIndex)
        {
          this._targetPointer.container = @object.parent as Container;
          this._targetPointer.index = this._targetPath.lastComponent.index;
        }
        else
          this._targetPointer = Pointer.StartOf(@object as Container);
      }
      return this._targetPointer;
    }
  }

  public string targetPathString
  {
    get => this.targetPath == null ? (string) null : this.CompactPathString(this.targetPath);
    set
    {
      if (value == null)
        this.targetPath = (Path) null;
      else
        this.targetPath = new Path(value);
    }
  }

  public string variableDivertName { get; set; }

  public bool hasVariableTarget => this.variableDivertName != null;

  public bool pushesToStack { get; set; }

  public bool isExternal { get; set; }

  public int externalArgs { get; set; }

  public bool isConditional { get; set; }

  public Divert() => this.pushesToStack = false;

  public Divert(PushPopType stackPushType)
  {
    this.pushesToStack = true;
    this.stackPushType = stackPushType;
  }

  public override bool Equals(object obj)
  {
    Divert divert = obj as Divert;
    if (!(bool) (Object) divert || this.hasVariableTarget != divert.hasVariableTarget)
      return false;
    return this.hasVariableTarget ? this.variableDivertName == divert.variableDivertName : this.targetPath.Equals(divert.targetPath);
  }

  public override int GetHashCode()
  {
    return this.hasVariableTarget ? this.variableDivertName.GetHashCode() + 12345 : this.targetPath.GetHashCode() + 54321;
  }

  public override string ToString()
  {
    if (this.hasVariableTarget)
      return $"Divert(variable: {this.variableDivertName})";
    if (this.targetPath == null)
      return "Divert(null)";
    StringBuilder stringBuilder = new StringBuilder();
    string str = this.targetPath.ToString();
    int? nullable = this.DebugLineNumberOfPath(this.targetPath);
    if (nullable.HasValue)
      str = "line " + nullable.ToString();
    stringBuilder.Append(nameof (Divert));
    if (this.isConditional)
      stringBuilder.Append("?");
    if (this.pushesToStack)
    {
      if (this.stackPushType == PushPopType.Function)
        stringBuilder.Append(" function");
      else
        stringBuilder.Append(" tunnel");
    }
    stringBuilder.Append(" -> ");
    stringBuilder.Append(this.targetPathString);
    stringBuilder.Append(" (");
    stringBuilder.Append(str);
    stringBuilder.Append(")");
    return stringBuilder.ToString();
  }
}
