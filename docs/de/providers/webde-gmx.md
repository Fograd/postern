---
description: Postfächer von WEB.DE und GMX verbinden, zuerst den POP3/IMAP-Zugriff einschalten, bei Zwei-Faktor-Authentifizierung ein App-Passwort erstellen und eine abgelehnte Anmeldung beheben.
sidebar: WEB.DE und GMX
---

# WEB.DE und GMX verbinden

WEB.DE und GMX verbinden sich über IMAP und SMTP. Beide lassen andere Mail-Apps erst zu, wenn du es erlaubst. Deshalb gibt es vorher einen Schritt auf ihrer Website.

## 1. POP3/IMAP-Zugriff einschalten

1. Melde dich am Computer im Browser bei <https://web.de> oder <https://www.gmx.net> an.
2. Klicke oben auf das Symbol mit deinen Initialen und dann auf **E-Mail-Einstellungen**.
3. Öffne unter **E-Mail empfangen** den Punkt **POP3/IMAP**.
4. Schalte **POP3- und IMAP-Zugriff erlauben** ein.
5. Löse die Sicherheitsfrage, die dann erscheint (die zwei Symbole übereinanderschieben). Vorher bleibt der Zugriff aus.

Die Anleitungen der Anbieter: [WEB.DE](https://hilfe.web.de/pop-imap/einschalten.html), [GMX](https://hilfe.gmx.net/pop-imap/einschalten.html), [GMX international](https://support.gmx.com/pop-imap/toggle.html).

## 2. Mit Zwei-Faktor-Authentifizierung: App-Passwort erstellen

Ohne Zwei-Faktor-Authentifizierung funktioniert dein normales Passwort. Mit ihr brauchst du ein App-Passwort:

1. Klicke auf das Symbol mit deinen Initialen und dann auf **Account verwalten**.
2. Öffne **Login & Sicherheit → App-Passwörter (für externe Apps)**.
3. Klicke auf **Neues App-Passwort erstellen**, nenne es `Postern` und klicke auf **Weiter**.
4. Kopiere das Passwort. Es wird nur einmal angezeigt.

Das App-Passwort ersetzt Schritt 1 nicht, du brauchst beides.

## 3. Postfach hinzufügen

**Einstellungen → Postfächer → Postfach hinzufügen**, wähle **WEB.DE** oder **GMX**, gib deine Adresse ein, klicke auf **Weiter**, gib das Passwort von oben ein und klicke auf **Verbinden**. Die Server trägt der Hub ein.

## Fehlerbehebung

| Symptom | Lösung |
|---|---|
| **Die Anmeldung wurde abgelehnt**, obwohl das Passwort stimmt | Der POP3/IMAP-Zugriff ist aus. Wiederhole Schritt 1 samt Sicherheitsfrage. WEB.DE und GMX melden ein falsches Passwort und einen ausgeschalteten Zugriff gleich. |
| Weiterhin abgelehnt | Melde dich einmal auf der Website an und bestätige dort eventuelle Sicherheitshinweise. Erstelle dann ein neues App-Passwort und füge es ein. Prüfe die Adresse auf Tippfehler. |
| Das Postfach lief und zeigt jetzt, dass die Anmeldung abgelehnt wurde | WEB.DE und GMX schalten den Zugriff von selbst aus, wenn er längere Zeit nicht genutzt wird. Wiederhole Schritt 1 und wähle dann **Erneut verbinden**. |
