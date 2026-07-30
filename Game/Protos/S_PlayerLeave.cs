// Decompiled with JetBrains decompiler
// Type: Protos.S_PlayerLeave
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_PlayerLeave : 
  IMessage<S_PlayerLeave>,
  IMessage,
  IEquatable<S_PlayerLeave>,
  IDeepCloneable<S_PlayerLeave>
{
  private static readonly MessageParser<S_PlayerLeave> _parser = new MessageParser<S_PlayerLeave>((Func<S_PlayerLeave>) (() => new S_PlayerLeave()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerIdFieldNumber = 1;
  private string playerId_ = "";
  public const int ReasonFieldNumber = 2;
  private int reason_;

  [DebuggerNonUserCode]
  public static MessageParser<S_PlayerLeave> Parser => S_PlayerLeave._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[36];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_PlayerLeave.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_PlayerLeave()
  {
  }

  [DebuggerNonUserCode]
  public S_PlayerLeave(S_PlayerLeave other)
    : this()
  {
    this.playerId_ = other.playerId_;
    this.reason_ = other.reason_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_PlayerLeave Clone() => new S_PlayerLeave(this);

  [DebuggerNonUserCode]
  public string PlayerId
  {
    get => this.playerId_;
    set => this.playerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Reason
  {
    get => this.reason_;
    set => this.reason_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_PlayerLeave);

  [DebuggerNonUserCode]
  public bool Equals(S_PlayerLeave other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PlayerId != other.PlayerId) && this.Reason == other.Reason && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PlayerId.Length != 0)
      hashCode ^= this.PlayerId.GetHashCode();
    if (this.Reason != 0)
      hashCode ^= this.Reason.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PlayerId.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.PlayerId);
    }
    if (this.Reason != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Reason);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PlayerId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PlayerId);
    if (this.Reason != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Reason);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_PlayerLeave other)
  {
    if (other == null)
      return;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
    if (other.Reason != 0)
      this.Reason = other.Reason;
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
          this.PlayerId = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.Reason = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
