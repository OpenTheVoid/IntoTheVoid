// Decompiled with JetBrains decompiler
// Type: Protos.MsgShowPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MsgShowPush : 
  IMessage<MsgShowPush>,
  IMessage,
  IEquatable<MsgShowPush>,
  IDeepCloneable<MsgShowPush>
{
  private static readonly MessageParser<MsgShowPush> _parser = new MessageParser<MsgShowPush>((Func<MsgShowPush>) (() => new MsgShowPush()));
  private UnknownFieldSet _unknownFields;
  public const int MsgFieldNumber = 1;
  private string msg_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<MsgShowPush> Parser => MsgShowPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[42];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MsgShowPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public MsgShowPush()
  {
  }

  [DebuggerNonUserCode]
  public MsgShowPush(MsgShowPush other)
    : this()
  {
    this.msg_ = other.msg_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MsgShowPush Clone() => new MsgShowPush(this);

  [DebuggerNonUserCode]
  public string Msg
  {
    get => this.msg_;
    set => this.msg_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MsgShowPush);

  [DebuggerNonUserCode]
  public bool Equals(MsgShowPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Msg != other.Msg) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Msg.Length != 0)
      hashCode ^= this.Msg.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Msg.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Msg);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Msg.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Msg);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MsgShowPush other)
  {
    if (other == null)
      return;
    if (other.Msg.Length != 0)
      this.Msg = other.Msg;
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
        this.Msg = input.ReadString();
    }
  }
}
