// Decompiled with JetBrains decompiler
// Type: Protos.SetUserTitleResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetUserTitleResponse : 
  IMessage<SetUserTitleResponse>,
  IMessage,
  IEquatable<SetUserTitleResponse>,
  IDeepCloneable<SetUserTitleResponse>
{
  private static readonly MessageParser<SetUserTitleResponse> _parser = new MessageParser<SetUserTitleResponse>((Func<SetUserTitleResponse>) (() => new SetUserTitleResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TitleFieldNumber = 1;
  private int title_;

  [DebuggerNonUserCode]
  public static MessageParser<SetUserTitleResponse> Parser => SetUserTitleResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetUserTitleResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetUserTitleResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetUserTitleResponse(SetUserTitleResponse other)
    : this()
  {
    this.title_ = other.title_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetUserTitleResponse Clone() => new SetUserTitleResponse(this);

  [DebuggerNonUserCode]
  public int Title
  {
    get => this.title_;
    set => this.title_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetUserTitleResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetUserTitleResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Title == other.Title && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Title != 0)
      hashCode ^= this.Title.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Title != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Title);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Title != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Title);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetUserTitleResponse other)
  {
    if (other == null)
      return;
    if (other.Title != 0)
      this.Title = other.Title;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Title = input.ReadInt32();
    }
  }
}
