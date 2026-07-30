// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Crypto.Tls.NewSessionTicket
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;

#nullable disable
namespace Org.BouncyCastle.Crypto.Tls;

public class NewSessionTicket
{
  protected readonly long mTicketLifetimeHint;
  protected readonly byte[] mTicket;

  public NewSessionTicket(long ticketLifetimeHint, byte[] ticket)
  {
    this.mTicketLifetimeHint = ticketLifetimeHint;
    this.mTicket = ticket;
  }

  public virtual long TicketLifetimeHint => this.mTicketLifetimeHint;

  public virtual byte[] Ticket => this.mTicket;

  public virtual void Encode(Stream output)
  {
    TlsUtilities.WriteUint32(this.mTicketLifetimeHint, output);
    TlsUtilities.WriteOpaque16(this.mTicket, output);
  }

  public static NewSessionTicket Parse(Stream input)
  {
    return new NewSessionTicket(TlsUtilities.ReadUint32(input), TlsUtilities.ReadOpaque16(input));
  }
}
