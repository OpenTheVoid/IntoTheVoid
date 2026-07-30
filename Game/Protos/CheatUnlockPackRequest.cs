// Decompiled with JetBrains decompiler
// Type: Protos.CheatUnlockPackRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatUnlockPackRequest : 
  IMessage<CheatUnlockPackRequest>,
  IMessage,
  IEquatable<CheatUnlockPackRequest>,
  IDeepCloneable<CheatUnlockPackRequest>
{
  private static readonly MessageParser<CheatUnlockPackRequest> _parser = new MessageParser<CheatUnlockPackRequest>((Func<CheatUnlockPackRequest>) (() => new CheatUnlockPackRequest()));
  private UnknownFieldSet _unknownFields;

  [DebuggerNonUserCode]
  public static MessageParser<CheatUnlockPackRequest> Parser => CheatUnlockPackRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatUnlockPackRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatUnlockPackRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatUnlockPackRequest(CheatUnlockPackRequest other)
    : this()
  {
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatUnlockPackRequest Clone() => new CheatUnlockPackRequest(this);

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatUnlockPackRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatUnlockPackRequest other)
  {
    if (other == null)
      return false;
    return other == this || object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatUnlockPackRequest other)
  {
    if (other == null)
      return;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    while (input.ReadTag() != 0U)
      this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
  }
}
