// Package providers aggregates every provider adapter and autodiscovery.
//
// Subpackages:
//   - imap:      IMAP + SMTP (any server; Gmail via app password)
//   - gmail:     Gmail REST API (OAuth; exports Scopes)
//   - microsoft: Microsoft Graph (OAuth device flow; exports Scopes)
//   - jmap:      JMAP (Fastmail; API token)
//   - discover:  autodiscovery (built-in table, MX, ISPDB, autoconfig, SRV)
//   - devmail:   local in-memory IMAP/SMTP test server (cmd/devmail)
package providers

import (
	"context"
	"errors"

	"postern/hub/internal/provider"
	"postern/hub/internal/providers/discover"
	"postern/hub/internal/providers/gmail"
	"postern/hub/internal/providers/imap"
	"postern/hub/internal/providers/jmap"
	"postern/hub/internal/providers/microsoft"
)

// Registry returns factories for every supported provider kind.
func Registry() provider.Registry {
	return provider.Registry{
		provider.KindIMAP:      imap.New,
		provider.KindGmail:     gmail.New,
		provider.KindMicrosoft: microsoft.New,
		provider.KindJMAP:      jmap.New,
	}
}

// Discover inspects an email address and recommends how to connect it.
// Lookups have short timeouts, are cached and refuse private addresses
// unless POSTERN_DEV is set (then *.test maps to the local devmail server).
func Discover(ctx context.Context, email string) (provider.DiscoverResult, error) {
	return discover.Discover(ctx, email)
}

// UnsupportedMessage is what to tell someone whose provider lets no other mail
// app in ("" when err is something else).
func UnsupportedMessage(err error) string {
	var u *discover.UnsupportedError
	if !errors.As(err, &u) {
		return ""
	}
	return u.Label + " doesn't let other mail apps in, so this mailbox can't be added. You could forward its mail to a mailbox that you have in Postern."
}

// HostLabel names the provider that runs an IMAP server ("" = not known).
func HostLabel(imapHost string) string { return discover.HostLabel(imapHost) }

// SignInHelp says what to check when the provider that runs an IMAP server
// rejected the sign-in ("" = nothing special).
func SignInHelp(imapHost string) string { return discover.SignInHelp(imapHost) }

// GmailScopes are the OAuth scopes the Gmail adapter needs.
var GmailScopes = gmail.Scopes

// MicrosoftScopes are the OAuth scopes the Graph adapter needs.
var MicrosoftScopes = microsoft.Scopes
