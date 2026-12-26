package discover

import (
	"strings"

	"postern/hub/internal/provider"
)

// UnsupportedError reports a provider that lets no other mail app in: no
// IMAP, no JMAP, no bridge. Asking for a password would only waste time.
type UnsupportedError struct{ Label string }

func (e *UnsupportedError) Error() string { return e.Label + " can't be used with other mail apps" }

// known is what Postern knows about a provider: its name, what has to be done
// there before it lets another app in, and the provider's own guide for that.
// It applies wherever the provider is recognized: by address, by the domain's
// MX host or by the IMAP server that a settings database named.
type known struct {
	Label string
	// Help tells what the provider needs. "" = the plain password works.
	Help string
	// SignIn says what to check when the provider rejected the sign-in.
	SignIn         string
	GuideURL       string
	AppPasswordURL string
}

const (
	guideWebDE  = "https://hilfe.web.de/pop-imap/einschalten.html"
	guideGMX    = "https://hilfe.gmx.net/pop-imap/einschalten.html"
	guideGMXInt = "https://support.gmx.com/pop-imap/toggle.html"
	guideICloud = "https://docs.posternmail.app/providers/icloud/"
)

var (
	knownWebDE = known{Label: "WEB.DE", GuideURL: guideWebDE,
		Help: "WEB.DE only lets other mail apps in once you allow it: sign in at web.de, open E-Mail-Einstellungen → POP3/IMAP and switch on " +
			"“POP3- und IMAP-Zugriff erlauben”; it only counts once you have solved the security question there. With two-factor authentication, also create an app password (Account verwalten → Login & Sicherheit → App-Passwörter) and use it here.",
		SignIn: "WEB.DE rejected the sign-in. Check that POP3/IMAP access is switched on at web.de (E-Mail-Einstellungen → POP3/IMAP) and that you solved the security question there: without it, a correct app password is rejected too. WEB.DE switches it off again when it isn't used for a while. " +
			"With two-factor authentication you need an app password.",
	}
	knownGMX = known{Label: "GMX", GuideURL: guideGMX,
		Help: "GMX only lets other mail apps in once you allow it: sign in at gmx.net, open E-Mail-Einstellungen → POP3/IMAP and switch on " +
			"“POP3- und IMAP-Zugriff erlauben”; it only counts once you have solved the security question there. With two-factor authentication, also create an app password (Account verwalten → Login & Sicherheit → App-Passwörter) and use it here.",
		SignIn: "GMX rejected the sign-in. Check that POP3/IMAP access is switched on at GMX (E-mail settings → POP3/IMAP) and that you solved the security question there: without it, a correct app password is rejected too. GMX switches it off again when it isn't used for a while. " +
			"With two-factor authentication you need an app password.",
	}
	knownGMXIntl = known{Label: "GMX", GuideURL: guideGMXInt,
		Help: "GMX only lets other mail apps in once you allow it: sign in at gmx.com, open Settings → POP3 & IMAP and tick " +
			"“Enable access to this account via POP3 and IMAP”. With two-factor authentication, also create an application-specific password and use it here.",
		SignIn: knownGMX.SignIn,
	}
	knownMailCom = known{Label: "mail.com", GuideURL: "https://support.mail.com/pop-imap/setting-up-pop-imap.html",
		Help: "mail.com only lets other mail apps in with a Premium account: sign in at mail.com, open Settings → POP3 & IMAP and switch on access. " +
			"With two-factor authentication, also create an application-specific password and use it here.",
		SignIn: "mail.com rejected the sign-in. It needs a Premium account with POP3 & IMAP access switched on, and an application-specific password if you use two-factor authentication.",
	}
	knownTOnline = known{Label: "T-Online", GuideURL: "https://www.telekom.de/hilfe/apps-dienste/e-mail/programme/einrichten",
		Help: "Telekom has a separate password for mail apps, not the one of your Telekom login. Set it in the Kundencenter under " +
			"Profil verwalten → Login-Daten → Weitere Passwörter (“Passwort für E-Mail-Programme”) and use it here.",
		SignIn: "Telekom rejected the sign-in. Use the separate “Passwort für E-Mail-Programme”, not the password of your Telekom login. You set it in the Kundencenter under Login-Daten → Weitere Passwörter.",
	}
	knownFreenet = known{Label: "freenet",
		Help:   "freenet only lets other mail apps in once you allow it: sign in at freenet.de, open the mail settings → POP3/IMAP and switch on access for POP3, IMAP and SMTP.",
		SignIn: "freenet rejected the sign-in. Check that access for POP3, IMAP and SMTP is switched on in your freenet mail settings.",
	}
	knownIONOS = known{Label: "IONOS", GuideURL: "https://www.ionos.de/hilfe/e-mail/",
		Help:   "Use the password of this mailbox, not the one of your IONOS customer account.",
		SignIn: "IONOS rejected the sign-in. Use the password of this mailbox, not the one of your IONOS customer account.",
	}
	knownStrato = known{Label: "STRATO",
		Help:   "Use the password of this mailbox, not the one of your STRATO customer login.",
		SignIn: "STRATO rejected the sign-in. Use the password of this mailbox, not the one of your STRATO customer login.",
	}
	knownYahoo = known{Label: "Yahoo Mail", Help: resultYahoo.Help, AppPasswordURL: resultYahoo.AppPasswordURL,
		GuideURL: "https://help.yahoo.com/kb/SLN15241.html"}
	knownAOL    = known{Label: "AOL Mail", Help: resultAOL.Help, AppPasswordURL: resultAOL.AppPasswordURL}
	knownYandex = known{Label: "Yandex", GuideURL: "https://yandex.com/support/mail/mail-clients/others.html",
		Help: "Yandex needs an app password: allow IMAP in the mail settings (Email clients), then create an app password for Mail in your Yandex ID and use it here.",
	}
	knownMailRu = known{Label: "Mail.ru", GuideURL: "https://help.mail.ru/mail/security/protection/external/",
		Help: "Mail.ru needs a password for external apps: create one in your account's security settings and use it here.",
	}
	knownNaver = known{Label: "Naver",
		Help: "Naver only lets other mail apps in once you allow IMAP in the mail settings. You also need two-step verification and an application password, which you use here.",
	}
	knownQQ = known{Label: "QQ Mail",
		Help: "This provider needs an authorization code instead of your password: switch on IMAP/SMTP in the settings of its web mail, create the code there and use it here.",
	}
	knownSeznam = known{Label: "Seznam", GuideURL: "https://o-seznam.cz/napoveda/ucet/en/dvoufazove-overeni/postovni-programy/",
		Help: "Your Seznam password works here. With two-factor authentication, create a separate password for mail apps in your Seznam account and use that one.",
	}
	knownWP = known{Label: "WP Poczta",
		Help: "Your WP password works here. With two-step verification, create an app password in your WP account and use that one.",
	}
	knownOrange = known{Label: "Orange",
		Help: "Orange needs a separate password for mail apps: allow POP/IMAP access in the settings of your Orange mail, create the app password there and use it here.",
	}
	knownMailfence = known{Label: "Mailfence",
		Help: "Mailfence only lets other mail apps in with a paid plan.",
	}
	knownYahooJP = known{Label: "Yahoo! JAPAN",
		Help: "Allow IMAP access for other mail apps in the settings of Yahoo! JAPAN Mail first. The username is your Yahoo! JAPAN ID.",
	}
	knownATT = known{Label: "AT&T",
		Help: "AT&T needs a secure mail key instead of your password: create one in your AT&T profile under Sign-in info and use it here.",
	}
)

// knownHosts maps IMAP servers to their provider.
var knownHosts = map[string]known{
	"imap.web.de":            knownWebDE,
	"imap.gmx.net":           knownGMX,
	"imap.gmx.com":           knownGMXIntl,
	"imap.mail.com":          knownMailCom,
	"secureimap.t-online.de": knownTOnline,
	"mx.freenet.de":          knownFreenet,
	"imap.ionos.de":          knownIONOS,
	"imap.ionos.com":         knownIONOS,
	"imap.1und1.de":          knownIONOS,
	"imap.1and1.com":         knownIONOS,
	"imap.strato.de":         knownStrato,
	"imap.mail.me.com":       {Label: "iCloud", Help: resultICloudCustom.Help, AppPasswordURL: resultICloud.AppPasswordURL, GuideURL: guideICloud},
	"imap.mail.yahoo.com":    knownYahoo,
	"imap.aol.com":           knownAOL,
	"imap.mail.att.net":      knownATT,
	"imap.yandex.com":        knownYandex,
	"imap.yandex.ru":         knownYandex,
	"imap.mail.ru":           knownMailRu,
	"imap.naver.com":         knownNaver,
	"imap.qq.com":            knownQQ,
	"imap.163.com":           withLabel(knownQQ, "NetEase 163"),
	"imap.126.com":           withLabel(knownQQ, "NetEase 126"),
	"imap.seznam.cz":         knownSeznam,
	"imap.wp.pl":             knownWP,
	"imap.orange.fr":         knownOrange,
	"imap.mailfence.com":     knownMailfence,
	"imap.mail.yahoo.co.jp":  knownYahooJP,
	"imap.vodafonemail.de":   {Label: "Vodafone"},
	"posteo.de":              {Label: "Posteo"},
	"imap.mailbox.org":       {Label: "mailbox.org"},
	"imap.mail.de":           {Label: "mail.de"},
	"mail.mymagenta.at":      {Label: "Magenta"},
	"securemail.a1.net":      {Label: "A1"},
	"imaps.bluewin.ch":       {Label: "Bluewin"},
	"mail.infomaniak.com":    {Label: "Infomaniak"},
	"imap.migadu.com":        {Label: "Migadu"},
	"imaps.aruba.it":         {Label: "Aruba"},
	"mail.your-server.de":    {Label: "Hetzner"},
	"ssl0.ovh.net":           {Label: "OVHcloud"},
	"imap.hostinger.com":     {Label: "Hostinger"},
	"imap.titan.email":       {Label: "Titan"},
	"mail.privateemail.com":  {Label: "Namecheap"},
	"imap.secureserver.net":  {Label: "GoDaddy"},
	"imap.bbox.fr":           {Label: "Bbox"},
	"imap.fastmail.com":      {Label: "Fastmail"},
	"imap.centrum.cz":        {Label: "Centrum"},
	"imap.ukr.net":           {Label: "UKR.NET"},
	"imap.libero.it":         {Label: "Libero"},
	"imapmail.libero.it":     {Label: "Libero"},
	"imap.zoho.com":          {Label: "Zoho Mail"},
	"imap.zoho.eu":           {Label: "Zoho Mail"},
	"imappro.zoho.com":       {Label: "Zoho Mail"},
	"imappro.zoho.eu":        {Label: "Zoho Mail"},
}

func withLabel(k known, label string) known {
	k.Label = label
	return k
}

func knownHost(host string) (known, bool) {
	host = strings.ToLower(strings.TrimSuffix(host, "."))
	if k, ok := knownHosts[host]; ok {
		return k, true
	}
	if strings.HasSuffix(host, ".kasserver.com") {
		return known{Label: "ALL-INKL"}, true
	}
	return known{}, false
}

// HostLabel names the provider that runs an IMAP server ("" = not known).
func HostLabel(imapHost string) string {
	k, _ := knownHost(imapHost)
	return k.Label
}

// SignInHelp says what to check when the provider that runs an IMAP server
// rejected the sign-in ("" = nothing special).
func SignInHelp(imapHost string) string {
	k, _ := knownHost(imapHost)
	return k.SignIn
}

// applyKnown adds what Postern knows about the provider that runs the found
// IMAP server: the settings databases have the servers, but not that access
// has to be switched on first.
func applyKnown(r provider.DiscoverResult) provider.DiscoverResult {
	if r.IMAP == nil || r.Kind != provider.KindIMAP {
		return r
	}
	k, ok := knownHost(r.IMAP.Host)
	if !ok {
		return r
	}
	if r.Source != "builtin" || r.Label == "" {
		r.Label = k.Label
	}
	if k.Help != "" && r.Help == "" || r.Source != "builtin" {
		// The server is a known one, so "check these settings" is no help.
		r.Help = k.Help
	}
	if r.GuideURL == "" {
		r.GuideURL = k.GuideURL
	}
	if r.AppPasswordURL == "" {
		r.AppPasswordURL = k.AppPasswordURL
	}
	return r
}

// imapAt is a password provider with implicit TLS on both servers.
func imapAt(imapHost, smtpHost string) provider.DiscoverResult {
	return provider.DiscoverResult{
		Kind:         provider.KindIMAP,
		AuthMethods:  authPassword,
		IMAP:         sc(imapHost, 993, provider.SecurityTLS),
		SMTP:         sc(smtpHost, 465, provider.SecurityTLS),
		UsernameHint: phEmail,
		Source:       "builtin",
	}
}

func init() {
	add := func(r provider.DiscoverResult, domains ...string) {
		for _, d := range domains {
			builtinExact[d] = r
		}
	}
	add(resultWebDE, "email.de")
	add(imapAt("imap.mail.com", "smtp.mail.com"), "mail.com", "email.com")
	add(imapAt("secureimap.t-online.de", "securesmtp.t-online.de"), "t-online.de", "magenta.de")
	add(imapAt("mx.freenet.de", "mx.freenet.de"), "freenet.de")
	add(imapAt("imap.vodafonemail.de", "smtp.vodafonemail.de"), "vodafone.de", "vodafonemail.de", "arcor.de", "kabelmail.de")
	add(imapAt("imap.mail.de", "smtp.mail.de"), "mail.de")
	add(imapAt("imap.ionos.de", "smtp.ionos.de"), "online.de", "onlinehome.de")
	add(imapAt("mail.mymagenta.at", "mail.mymagenta.at"), "chello.at", "upcmail.at")
	add(imapAt("imap.yandex.com", "smtp.yandex.com"), "yandex.com", "yandex.ru", "ya.ru")
	add(imapAt("imap.mailfence.com", "smtp.mailfence.com"), "mailfence.com")
	add(imapAt("imaps.aruba.it", "smtps.aruba.it"), "aruba.it")
	add(imapAt("imap.bbox.fr", "smtp.bbox.fr"), "bbox.fr")
	add(imapAt("imap.centrum.cz", "smtp.centrum.cz"), "centrum.cz")
	add(imapAt("mail.infomaniak.com", "mail.infomaniak.com"), "ik.me", "ikmail.com", "etik.com")
	jp := imapAt("imap.mail.yahoo.co.jp", "smtp.mail.yahoo.co.jp")
	jp.UsernameHint = phLocal
	add(jp, "yahoo.co.jp")

	for d, r := range builtinExact {
		builtinExact[d] = applyKnown(r)
	}
	resultGMX = applyKnown(resultGMX)
}

// noAccess lists providers that offer other mail apps no way in.
var noAccess = map[string]string{
	"tuta.com": "Tuta", "tuta.io": "Tuta", "tutanota.com": "Tuta", "tutanota.de": "Tuta", "tutamail.com": "Tuta", "keemail.me": "Tuta",
	"hey.com": "HEY",
}

// hosterMX recognizes custom domains at common hosting companies by their MX
// host (suffix) and names the hoster's servers.
var hosterMX = []struct{ suffix, imap, smtp string }{
	{".kundenserver.de", "imap.ionos.de", "smtp.ionos.de"},
	{".ionos.de", "imap.ionos.de", "smtp.ionos.de"},
	{".1and1.com", "imap.ionos.com", "smtp.ionos.com"},
	{".ionos.com", "imap.ionos.com", "smtp.ionos.com"},
	{".perfora.net", "imap.ionos.com", "smtp.ionos.com"},
	{".rzone.de", "imap.strato.de", "smtp.strato.de"},
	{".mymagenta.at", "mail.mymagenta.at", "mail.mymagenta.at"},
	{".infomaniak.ch", "mail.infomaniak.com", "mail.infomaniak.com"},
	{".migadu.com", "imap.migadu.com", "smtp.migadu.com"},
	{".hostinger.com", "imap.hostinger.com", "smtp.hostinger.com"},
	{".titan.email", "imap.titan.email", "smtp.titan.email"},
	{".privateemail.com", "mail.privateemail.com", "mail.privateemail.com"},
	{".aruba.it", "imaps.aruba.it", "smtps.aruba.it"},
	{".yandex.net", "imap.yandex.com", "smtp.yandex.com"},
	{".yandex.ru", "imap.yandex.com", "smtp.yandex.com"},
}

func hosterByMX(h string) (provider.DiscoverResult, bool) {
	if strings.HasSuffix(h, ".kasserver.com") { // ALL-INKL: the MX host is the customer's own mail server
		r := imapAt(h, h)
		r.Source = "mx"
		return applyKnown(r), true
	}
	for _, m := range hosterMX {
		if strings.HasSuffix(h, m.suffix) {
			r := imapAt(m.imap, m.smtp)
			r.Source = "mx"
			return applyKnown(r), true
		}
	}
	return provider.DiscoverResult{}, false
}

// unsupportedMX recognizes custom domains at providers without access.
func unsupportedMX(hosts []string) string {
	for _, h := range hosts {
		switch {
		case strings.HasSuffix(h, ".tutanota.de"):
			return "Tuta"
		case strings.HasSuffix(h, ".app.hey.com"):
			return "HEY"
		}
	}
	return ""
}
