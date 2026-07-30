// Decompiled with JetBrains decompiler
// Type: Protos.SubPlayerAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SubPlayerAction : 
  IMessage<SubPlayerAction>,
  IMessage,
  IEquatable<SubPlayerAction>,
  IDeepCloneable<SubPlayerAction>
{
  private static readonly MessageParser<SubPlayerAction> _parser = new MessageParser<SubPlayerAction>((Func<SubPlayerAction>) (() => new SubPlayerAction()));
  private UnknownFieldSet _unknownFields;
  public const int MsgHeadFieldNumber = 1;
  private ByteString msgHead_ = ByteString.Empty;
  public const int MsgBodyFieldNumber = 2;
  private ByteString msgBody_ = ByteString.Empty;

  [DebuggerNonUserCode]
  public static MessageParser<SubPlayerAction> Parser => SubPlayerAction._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[6];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SubPlayerAction.Descriptor;
  }

  [DebuggerNonUserCode]
  public SubPlayerAction()
  {
  }

  [DebuggerNonUserCode]
  public SubPlayerAction(SubPlayerAction other)
    : this()
  {
    this.msgHead_ = other.msgHead_;
    this.msgBody_ = other.msgBody_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SubPlayerAction Clone() => new SubPlayerAction(this);

  [DebuggerNonUserCode]
  public ByteString MsgHead
  {
    get => this.msgHead_;
    set => this.msgHead_ = ProtoPreconditions.CheckNotNull<ByteString>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public ByteString MsgBody
  {
    get => this.msgBody_;
    set => this.msgBody_ = ProtoPreconditions.CheckNotNull<ByteString>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SubPlayerAction);

  [DebuggerNonUserCode]
  public bool Equals(SubPlayerAction other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.MsgHead != other.MsgHead) && !(this.MsgBody != other.MsgBody) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.MsgHead.Length != 0)
      hashCode ^= this.MsgHead.GetHashCode();
    if (this.MsgBody.Length != 0)
      hashCode ^= this.MsgBody.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MsgHead.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteBytes(this.MsgHead);
    }
    if (this.MsgBody.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteBytes(this.MsgBody);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MsgHead.Length != 0)
      size += 1 + CodedOutputStream.ComputeBytesSize(this.MsgHead);
    if (this.MsgBody.Length != 0)
      size += 1 + CodedOutputStream.ComputeBytesSize(this.MsgBody);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SubPlayerAction other)
  {
    if (other == null)
      return;
    if (other.MsgHead.Length != 0)
      this.MsgHead = other.MsgHead;
    if (other.MsgBody.Length != 0)
      this.MsgBody = other.MsgBody;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.MsgHead = input.ReadBytes();
          continue;
        case 18:
          this.MsgBody = input.ReadBytes();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
