// Decompiled with JetBrains decompiler
// Type: Protos.BackRechargeChangePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BackRechargeChangePush : 
  IMessage<BackRechargeChangePush>,
  IMessage,
  IEquatable<BackRechargeChangePush>,
  IDeepCloneable<BackRechargeChangePush>
{
  private static readonly MessageParser<BackRechargeChangePush> _parser = new MessageParser<BackRechargeChangePush>((Func<BackRechargeChangePush>) (() => new BackRechargeChangePush()));
  private UnknownFieldSet _unknownFields;
  public const int RechargeInfoFieldNumber = 1;
  private BackRechargeInfo rechargeInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<BackRechargeChangePush> Parser => BackRechargeChangePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackRechargeChangePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackRechargeChangePush()
  {
  }

  [DebuggerNonUserCode]
  public BackRechargeChangePush(BackRechargeChangePush other)
    : this()
  {
    this.rechargeInfo_ = other.rechargeInfo_ != null ? other.rechargeInfo_.Clone() : (BackRechargeInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackRechargeChangePush Clone() => new BackRechargeChangePush(this);

  [DebuggerNonUserCode]
  public BackRechargeInfo RechargeInfo
  {
    get => this.rechargeInfo_;
    set => this.rechargeInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackRechargeChangePush);

  [DebuggerNonUserCode]
  public bool Equals(BackRechargeChangePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.RechargeInfo, (object) other.RechargeInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.rechargeInfo_ != null)
      hashCode ^= this.RechargeInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.rechargeInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.RechargeInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.rechargeInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RechargeInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackRechargeChangePush other)
  {
    if (other == null)
      return;
    if (other.rechargeInfo_ != null)
    {
      if (this.rechargeInfo_ == null)
        this.RechargeInfo = new BackRechargeInfo();
      this.RechargeInfo.MergeFrom(other.RechargeInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.rechargeInfo_ == null)
          this.RechargeInfo = new BackRechargeInfo();
        input.ReadMessage((IMessage) this.RechargeInfo);
      }
    }
  }
}
