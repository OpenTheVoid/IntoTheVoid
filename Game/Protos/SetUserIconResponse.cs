// Decompiled with JetBrains decompiler
// Type: Protos.SetUserIconResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetUserIconResponse : 
  IMessage<SetUserIconResponse>,
  IMessage,
  IEquatable<SetUserIconResponse>,
  IDeepCloneable<SetUserIconResponse>
{
  private static readonly MessageParser<SetUserIconResponse> _parser = new MessageParser<SetUserIconResponse>((Func<SetUserIconResponse>) (() => new SetUserIconResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IconFieldNumber = 1;
  private string icon_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SetUserIconResponse> Parser => SetUserIconResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetUserIconResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetUserIconResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetUserIconResponse(SetUserIconResponse other)
    : this()
  {
    this.icon_ = other.icon_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetUserIconResponse Clone() => new SetUserIconResponse(this);

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetUserIconResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetUserIconResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Icon != other.Icon) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Icon);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetUserIconResponse other)
  {
    if (other == null)
      return;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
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
        this.Icon = input.ReadString();
    }
  }
}
