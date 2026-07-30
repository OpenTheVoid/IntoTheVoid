// Decompiled with JetBrains decompiler
// Type: Protos.BoostSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BoostSystem : 
  IMessage<BoostSystem>,
  IMessage,
  IEquatable<BoostSystem>,
  IDeepCloneable<BoostSystem>
{
  private static readonly MessageParser<BoostSystem> _parser = new MessageParser<BoostSystem>((Func<BoostSystem>) (() => new BoostSystem()));
  private UnknownFieldSet _unknownFields;
  public const int SystemFieldNumber = 1;
  private int system_;
  public const int ExpireTimestampFieldNumber = 2;
  private long expireTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<BoostSystem> Parser => BoostSystem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BoostSystem.Descriptor;
  }

  [DebuggerNonUserCode]
  public BoostSystem()
  {
  }

  [DebuggerNonUserCode]
  public BoostSystem(BoostSystem other)
    : this()
  {
    this.system_ = other.system_;
    this.expireTimestamp_ = other.expireTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BoostSystem Clone() => new BoostSystem(this);

  [DebuggerNonUserCode]
  public int System
  {
    get => this.system_;
    set => this.system_ = value;
  }

  [DebuggerNonUserCode]
  public long ExpireTimestamp
  {
    get => this.expireTimestamp_;
    set => this.expireTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BoostSystem);

  [DebuggerNonUserCode]
  public bool Equals(BoostSystem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.System == other.System && this.ExpireTimestamp == other.ExpireTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.System != 0)
      hashCode ^= this.System.GetHashCode();
    if (this.ExpireTimestamp != 0L)
      hashCode ^= this.ExpireTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.System != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.System);
    }
    if (this.ExpireTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.ExpireTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.System != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.System);
    if (this.ExpireTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ExpireTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BoostSystem other)
  {
    if (other == null)
      return;
    if (other.System != 0)
      this.System = other.System;
    if (other.ExpireTimestamp != 0L)
      this.ExpireTimestamp = other.ExpireTimestamp;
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
          this.System = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ExpireTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
