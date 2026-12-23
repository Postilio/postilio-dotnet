# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the project uses
[semantic versioning](https://semver.org/).

## [Unreleased]

## [0.5.0-alpha.1] - 2026-12-23

### Fixed

- The README's install command asks for a pre-release; without `--prerelease` NuGet finds no version to add.
- `WebhookEvent.Parse` threw a `JsonException` (`Path: $.data.to`) on an `inbound.received.v1` event, whose `to` is a
  list of addresses. That event is now read into `WebhookEvent.Inbound` (`InboundReceivedData`: envelope, addresses,
  headers, text and html, attachment metadata, `Auth` with SPF/DKIM/DMARC/ARC, `Spam`); `Data` is empty for it.

### Added

- The inbound API (`/v1/inbound`, an invite-only preview; scopes `inbound:read` and `inbound:manage`):
  - receiving domains: `ListReceivingDomainsAsync`, `AddReceivingDomainAsync`, `GetReceivingDomainAsync`,
    `RemoveReceivingDomainAsync`, `CheckReceivingDomainAsync`;
  - routes: `ListInboundRoutesAsync`, `CreateInboundRouteAsync`, `GetInboundRouteAsync`, `UpdateInboundRouteAsync`,
    `DeleteInboundRouteAsync`;
  - received messages: `ListInboundMessagesAsync`, `GetInboundMessageAsync` (its `Content` is the event's
    `InboundReceivedData`), `GetInboundAttachmentAsync`, `GetInboundRawAsync`, `RedeliverInboundMessageAsync`,
    `DeleteInboundContentAsync`.
- Constants for its values: `InboundDomainStatuses`, `InboundRouteMatches`, `InboundRouteActions`, `InboundSpamActions`,
  `InboundMessageStatuses`.
- `PostilioErrorCodes` for its 14 error codes: `InboundNotInPlan` (403), `InboundContentDeleted` (410), the `Inbound…`
  codes of a 409 or 422, `WebhookEndpointNotFound` and `WebhookEndpointModeMismatch` (422).
- `GetEmailProblemsAsync`: the deferred, bounced, complained and expired messages of the last 24 hours or 7 days, per
  status and reason (`EmailProblems`, `EmailProblemGroup`, `DomainCount`).
- `ListSuppressionsAsync(address: …)`: look up one whole address.
- `DomainStatuses.PartiallyVerified`: the domain sends as verified while the DKIM record of its second selector is not
  found yet. Code that tests for `Verified` alone sees such a domain as not verified.
- `DomainResponse.CheckFailedAt` and, for the move to Postilio's new record names, `DomainResponse.NewRecords` and
  `DnsRecord.NewName`/`NewValue`.
- `DmarcCheck.Policy` and `DmarcCheck.Testing`; `ApiProjectUsage.Received` (inbound mail in the month).
- `WebhookEventTypes.Inbound`.
- Doc comments name the read scopes `suppressions:read` and `webhooks:read`, and `content_expired` as a delivery error.

### Changed

- **Breaking:** the packages target .NET 10 only; .NET 8 went out of support on 10 November 2026.
  `Microsoft.Extensions.Http` is now 10.0.15.
- **Breaking:** `ListSuppressionsAsync` takes `address` before the `CancellationToken`; recompile against this version.
- The copy of the `/v1` document follows fingerprint
  `04b0ad201985ddb90bfc723ef3c58ca9c6c30d48518668fbd4d3defc0f0532b0`; every operation in it has a method.

## [0.4.0-alpha.1] - 2026-10-15

### Added

- `PostilioErrorCodes.AttachmentTypeNotAllowed` (422, an executable attachment),
  `PostilioErrorCodes.ProbationDailyLimitReached` and `PostilioErrorCodes.ProbationRateLimitReached` (429, the caps in
  the first weeks after the sandbox).
- `DomainResponse.PlatformKey` (`PlatformKeyRecord`, null when there is none) and `PlatformKeyStatuses`: the DKIM key
  record Postilio publishes itself, which the domain's DKIM CNAME points to, with its status (`published`,
  `publishing`, `failed`, `manual`). A pending domain whose own records are found waits for this one.

### Changed

- The copy of the `/v1` document follows fingerprint
  `b0793fcb17cf6bead36c6e703c4d3da3a3171ba5e4076495a55c62cc950ee881`. `sendAt` of a send request is now a
  `date-time` there, as `SendEmailRequest.SendAt` already was, so the spec tests check it like every other timestamp
  instead of through an exception. Its description adds that a time without an offset is refused with a 400. The
  client sends what it sent before. Then fingerprint
  `cdec48841de28808b550091e583aa44c61f8e4334d72bd2066f919a87c5cf1fa`, which adds `platformKey` to domains.

## [0.3.0-alpha.1] - 2026-10-09

### Added

- `EmailEvent.Async`, `WebhookEventData.Async` and `EmailEventReasons.AsyncBounce`: a bounce the recipient's mail
  server sent after delivery shows as a second `bounced` event with reason `async_bounce` and `async` true.

### Changed

- The copy of the `/v1` document follows fingerprint
  `86f477f7f728d5f5416c43ad347d8912f029809998e2c79c229e26433185d0dd`. Besides `async` above, it adds the
  `domains:read` scope: `ListDomainsAsync` and `GetDomainAsync` accept it as well as `domains:manage`, also on a test
  key. The client sends what it sent before; only its documentation changes.
- The previous copy (fingerprint `6b72ff75628f6b8ee9b7cd3abc65cf5be7bec0037c5e94c7e7e8350684c73ed3`) named the
  `scheduled` and `canceled` webhook events and the `test_mail` value of `via` in its descriptions, which the client
  already had.

## [0.2.0-alpha.1] - 2026-10-08

Follows the current `/v1` API (OpenAPI fingerprint
`2fff7a4df4ee17bcd470dba8475333e32cb545fd3eb7874a7dc83bdc5ef53e53`). No breaking changes: every addition is a new
member or an optional property.

### Added

- `SendEmailRequest.Cc` and `Bcc` (only with exactly one `To`), and `Headers` for your own headers, such as
  `List-Unsubscribe` and `List-Unsubscribe-Post` for one-click unsubscribe.
- Scheduled sending: `SendEmailRequest.SendAt`, `EmailDetails.SendAt`, `CancelEmailAsync`, the statuses and webhook
  events `scheduled` and `canceled` (`EmailStatuses`, `WebhookEventTypes`), and `WebhookEventData.SendAt`.
- `SendTestEmailAsync` (`POST /v1/emails/test`) with `TestEmailRequest` and `TestEmailResponse`.
- `GetUsageAsync` (`GET /v1/usage`) with `ApiUsage`, `ApiUsageOrganization`, `ApiProjectUsage` and `ApiKeyMonthUsage`.
- `DomainResponse.Dmarc` (`DmarcCheck`): the domain's DMARC record at the last check.
- `EmailEvent.Reason` and `WebhookEventData.Reason`, with the codes in `EmailEventReasons` (`lost_in_restore` and
  `canceled_by_request` included).
- Error codes in `PostilioErrorCodes`: suspended organizations and projects, the plan, project and platform limits,
  message size (413), scheduled sending, cc/bcc, test emails and `service_degraded` (503).

### Changed

- An exception's `Message` ends with the API's explanation when the error answer has one (such as the size limit
  behind a 413), instead of a full stop.

## [0.1.0-alpha.1]

First version, against the alpha of the Postilio API (`/v1`, OpenAPI fingerprint
`7282530d721eef13bace935ab1a7fb445c3537cf3b0acdd81bb9266ed71bf6e8`).

### Added

- `PostilioClient` with a method per operation of `/v1`: send and get email, domains, suppressions, webhook
  endpoints and deliveries.
- An `Idempotency-Key` on every send, made per call unless you pass your own.
- A `User-Agent` of `postilio-dotnet/<version>` on every request; the API key goes on each request, so an
  `HttpClient` you pass in is left as it is.
- Retries: a 429 for every call within `MaxRetryDelay`, honouring `Retry-After`; a connection failure or a
  408/500/502/503/504 for GETs and sends only.
- An exception per status with the API's stable error code (`PostilioErrorCodes`), the validation problems per field,
  `RetryAfter` and the trace id of a server error.
- `services.AddPostilio(...)`: a typed client of `IHttpClientFactory`, options from code or configuration (reloads
  included), the settings validated on start, the API key never logged.
- `WebhookVerifier` (Standard Webhooks: constant-time comparison, timestamp tolerance, secret rotation) and
  `WebhookEvent.Parse`.
- `Postilio.Client.AspNetCore`: `IEmailSender<TUser>` and the Identity UI's `IEmailSender` for ASP.NET Core Identity.
- Targets .NET 8 and .NET 10; trimming- and native-AOT-compatible (System.Text.Json source generation).
- MIT license.
