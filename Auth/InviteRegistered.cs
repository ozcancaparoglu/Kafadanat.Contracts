namespace Kafadanat.Contracts;

/// <summary>
/// Published by Auth when someone finishes registering with another user's invite code and Auth considers the invite
/// genuine: the code belongs to an open account, the two accounts do not share a device, and the new account is not
/// a returning one (a person who deleted an account and registered again). Wallet keeps it as a pending referral
/// and pays both sides, once, when the invitee's first analysis completes. An invite Auth rejects is never published,
/// so Wallet doesn't have to know why.
/// </summary>
/// <param name="InviterId">The Keycloak user id of the person whose code was used.</param>
/// <param name="InviteeId">The Keycloak user id of the new account.</param>
/// <param name="RegisteredAt">When the invitee finished registering.</param>
public sealed record InviteRegistered(
    Guid InviterId,
    Guid InviteeId,
    DateTimeOffset RegisteredAt);
