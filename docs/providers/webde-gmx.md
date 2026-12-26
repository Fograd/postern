---
description: Connect WEB.DE and GMX mailboxes, switch on POP3/IMAP access first, create an app password with two-factor authentication, and fix a rejected sign-in.
sidebar: WEB.DE and GMX
---

# Connect WEB.DE and GMX

WEB.DE and GMX connect over IMAP and SMTP. Both keep other mail apps out until you allow them,
so there is one step to do on their website first.

## 1. Switch on POP3/IMAP access

1. Sign in at <https://web.de> or <https://www.gmx.net> in a browser on a computer.
2. Click the symbol with your initials at the top, then **E-Mail-Einstellungen**.
3. Under **E-Mail empfangen**, open **POP3/IMAP**.
4. Switch on **POP3- und IMAP-Zugriff erlauben**.
5. Solve the security question that appears (slide the two symbols over each other). Access is
   off until you have done this.

The providers' own guides: [WEB.DE](https://hilfe.web.de/pop-imap/einschalten.html),
[GMX](https://hilfe.gmx.net/pop-imap/einschalten.html),
[GMX international](https://support.gmx.com/pop-imap/toggle.html).

## 2. With two-factor authentication: create an app password

Without two-factor authentication, your normal password works. With it, you need an app password:

1. Click the symbol with your initials, then **Account verwalten**.
2. Open **Login & Sicherheit → App-Passwörter (für externe Apps)**.
3. Click **Neues App-Passwort erstellen**, name it `Postern` and click **Weiter**.
4. Copy the password. It is shown only once.

An app password does not replace step 1: both are needed.

## 3. Add the mailbox

**Settings → Mailboxes → Add mailbox**, pick **WEB.DE** or **GMX**, type your address, click
**Continue**, enter the password from above and click **Connect**. The Hub fills in the servers.

## Troubleshooting

| Symptom | Fix |
|---|---|
| **The sign-in was rejected**, although the password is right | POP3/IMAP access is off. Do step 1 again, including the security question. WEB.DE and GMX answer a wrong password and switched-off access with the same message. |
| Still rejected | Sign in on the website once and confirm any security notice there. Then create a new app password and paste it. Check the address for typing mistakes. |
| The mailbox worked and now shows that the sign-in was rejected | WEB.DE and GMX switch access off by themselves when it isn't used for a longer time. Do step 1 again, then **Reconnect**. |
