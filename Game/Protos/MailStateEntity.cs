// Decompiled with JetBrains decompiler
// Type: Protos.MailStateEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MailStateEntity : 
  IMessage<MailStateEntity>,
  IMessage,
  IEquatable<MailStateEntity>,
  IDeepCloneable<MailStateEntity>
{
  private static readonly MessageParser<MailStateEntity> _parser = new MessageParser<MailStateEntity>((Func<MailStateEntity>) (() => new MailStateEntity()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int MailStateTypeFieldNumber = 2;
  private MailStateType mailStateType_;

  [DebuggerNonUserCode]
  public static MessageParser<MailStateEntity> Parser => MailStateEntity._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailStateEntity.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailStateEntity()
  {
  }

  [DebuggerNonUserCode]
  public MailStateEntity(MailStateEntity other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.mailStateType_ = other.mailStateType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailStateEntity Clone() => new MailStateEntity(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public MailStateType MailStateType
  {
    get => this.mailStateType_;
    set => this.mailStateType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailStateEntity);

  [DebuggerNonUserCode]
  public bool Equals(MailStateEntity other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.MailStateType == other.MailStateType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SeqID != 0)
      hashCode ^= this.SeqID.GetHashCode();
    if (this.MailStateType != MailStateType.UnOpen)
      hashCode ^= this.MailStateType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.MailStateType != MailStateType.UnOpen)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.MailStateType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.MailStateType != MailStateType.UnOpen)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.MailStateType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailStateEntity other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.MailStateType != MailStateType.UnOpen)
      this.MailStateType = other.MailStateType;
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
        case 8:
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.MailStateType = (MailStateType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
