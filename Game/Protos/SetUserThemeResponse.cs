// Decompiled with JetBrains decompiler
// Type: Protos.SetUserThemeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetUserThemeResponse : 
  IMessage<SetUserThemeResponse>,
  IMessage,
  IEquatable<SetUserThemeResponse>,
  IDeepCloneable<SetUserThemeResponse>
{
  private static readonly MessageParser<SetUserThemeResponse> _parser = new MessageParser<SetUserThemeResponse>((Func<SetUserThemeResponse>) (() => new SetUserThemeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ThemeFieldNumber = 1;
  private string theme_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SetUserThemeResponse> Parser => SetUserThemeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[14];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetUserThemeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetUserThemeResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetUserThemeResponse(SetUserThemeResponse other)
    : this()
  {
    this.theme_ = other.theme_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetUserThemeResponse Clone() => new SetUserThemeResponse(this);

  [DebuggerNonUserCode]
  public string Theme
  {
    get => this.theme_;
    set => this.theme_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetUserThemeResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetUserThemeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Theme != other.Theme) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Theme.Length != 0)
      hashCode ^= this.Theme.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Theme.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Theme);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Theme.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Theme);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetUserThemeResponse other)
  {
    if (other == null)
      return;
    if (other.Theme.Length != 0)
      this.Theme = other.Theme;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Theme = input.ReadString();
    }
  }
}
