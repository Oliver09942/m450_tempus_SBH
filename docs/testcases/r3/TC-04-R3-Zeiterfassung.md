# TC-04 – R3: Kern-Zeiterfassung, Stempeluhr und Mobilität

## 1. Testinformationen

| Angabe | Wert |
|---|---|
| Test-ID | TC-04 |
| Testbereich | R3 – Kern-Zeiterfassung, Stempeluhr und Mobilität |
| Testmethode | Manueller funktionaler End-to-End-Test |
| Testumgebung | Webanwendung über HTTPS; Desktop und mobile Ansicht bzw. mobiles Gerät |
| Testdurchführung | Oliver Hagenbrock |
| Testdatum | 13.12.2026 |
| Verwendetes Testkonto | Luca Meier (Rolle: Mitarbeit) |

## 2. Testziel

Geprüft wird, ob Mitarbeitende Arbeitszeiten zuverlässig manuell erfassen und bearbeiten sowie die Stempeluhr verwenden können. Dazu gehören auch Arbeitszeiten, die über Mitternacht hinausgehen, und die Eingabe von `24:00` als Tagesende. Zusätzlich wird die Nutzung am Desktop und auf mobilen Geräten über HTTPS geprüft. Abschliessend wird kontrolliert, ob gespeicherte Buchungen nach dem Neuladen und erneuten Anmelden erhalten bleiben und mit der Monatsauswertung sowie dem CSV-Export übereinstimmen.

## 3. Allgemeine Voraussetzungen

- Die Testanwendung ist über die vorgesehene HTTPS-Adresse erreichbar.
- Ein gültiges Testkonto mit der Rolle «Mitarbeit» ist vorhanden.
- Für die Tests wird ein geeigneter Testmonat bzw. Testzeitraum verwendet.
- Es werden möglichst freie Testtage verwendet, damit bestehende Buchungen nicht unbeabsichtigt verändert werden.
- Die Testfälle werden anhand der unten aufgeführten Schritte durchgeführt. Abweichungen vom erwarteten Ergebnis werden im jeweiligen Testfall festgehalten.
- Zugangsdaten und Passwörter werden weder in dieser Dokumentation noch in Screenshots veröffentlicht.

## 4. Übersicht der Testergebnisse

| Testfall | Beschreibung | Status |
|---|---|---|
| TC-04.1 | Arbeitszeit manuell erfassen (Desktop / Büro) | Bestanden |
| TC-04.2 | Bestehende Arbeitszeit bearbeiten | Bestanden |
| TC-04.3 | Arbeitszeit über Mitternacht erfassen | Fehlgeschlagen |
| TC-04.4 | `24:00` als Tagesende verwenden | Bestanden |
| TC-04.5 | Arbeitszeit mit der Stempeluhr erfassen | Bestanden |
| TC-04.6 | Zeiterfassung mobil und über HTTPS verwenden | Bestanden |
| TC-04.7 | Persistenz nach Neuladen und erneuter Anmeldung prüfen | Bestanden |
| TC-04.8 | Monatsauswertung mit CSV-Export vergleichen | Bestanden |

**Verwendete Statuswerte:** `Offen`, `Bestanden`, `Fehlgeschlagen`, `Blockiert`.

---

## 5. Detaillierte Testfälle

### TC-04.1 – Arbeitszeit manuell erfassen (Desktop / Büro)

**Zweck:** Prüfen, ob eine Arbeitszeit am Desktop manuell erfasst und gespeichert werden kann.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Ein geeigneter, möglichst noch nicht bebuchter Arbeitstag ist ausgewählt.

**Testdaten:**

| Eingabe | Wert |
|---|---|
| Datum | 11.12.2026 |
| Startzeit | `08:00` |
| Endzeit | `12:00` |
| Erwartete Dauer | `4:00` Stunden (sofern keine Pause abgezogen wird) |

**Testschritte:**
1. Die Zeiterfassung in der Webanwendung öffnen.
2. Den vorgesehenen Testtag auswählen.
3. Eine Arbeitszeit von `08:00` bis `12:00` erfassen.
4. Die Buchung speichern.
5. Kontrollieren, ob die Buchung in der Übersicht mit dem richtigen Datum und den richtigen Zeiten erscheint.

**Erwartetes Ergebnis:**
- Die Buchung lässt sich ohne Fehlermeldung speichern.
- Datum, Startzeit und Endzeit werden korrekt angezeigt.
- Die angezeigte Dauer beträgt vier Stunden, sofern keine Pause berücksichtigt wird.

**Tatsächliches Ergebnis:** Die Arbeitszeit von vier Stunden wurde erfolgreich erfasst.

**Status:** Bestanden

**Nachweise:**

![Erfassungsformular für TC-04.1](pictures/tc-04.1/Zeitbuchung-Formular.png)

![Gespeicherte Arbeitszeit für TC-04.1](pictures/tc-04.1/Zeitbuchung-gespeichert.png)

**Bemerkungen:** Die Erfassung hat problemlos funktioniert.

---

### TC-04.2 – Bestehende Arbeitszeit bearbeiten

**Zweck:** Prüfen, ob eine bereits gespeicherte Arbeitszeit korrekt geändert wird.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Eine zuvor erfasste oder vorbereitete Testbuchung ist vorhanden.

**Testdaten:**

| Eingabe | Wert |
|---|---|
| Bestehende Zeit | `08:00–12:00` |
| Neue Endzeit | `12:30` |
| Erwartete Dauer | `4:30` Stunden (sofern keine Pause abgezogen wird) |

**Testschritte:**
1. Die vorhandene Testbuchung öffnen.
2. Die Endzeit von `12:00` auf `12:30` ändern.
3. Die Änderung speichern.
4. Kontrollieren, ob die Buchung mit der neuen Endzeit angezeigt wird.
5. Prüfen, ob keine zusätzliche oder doppelte Buchung entstanden ist.

**Erwartetes Ergebnis:**
- Die Änderung wird gespeichert.
- Die bestehende Buchung enthält neu die Endzeit `12:30`.
- Die Buchung wird nicht unbeabsichtigt dupliziert.

**Tatsächliches Ergebnis:** Die Buchung wurde von vier Stunden auf vier Stunden und dreissig Minuten angepasst.

**Status:** Bestanden

**Nachweise:**

![Buchung vor der Änderung für TC-04.2](pictures/tc-04.2/Buchung-aendern.png)

![Buchung nach der Änderung für TC-04.2](pictures/tc-04.2/Buchung-nachher.png)

**Bemerkungen:** Die Änderung hat problemlos funktioniert.

---

### TC-04.3 – Arbeitszeit über Mitternacht erfassen

**Zweck:** Prüfen, ob eine Arbeitszeit, die über Mitternacht hinausgeht, korrekt auf zwei Kalendertage aufgeteilt wird.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Für beide betroffenen Tage steht ein geeigneter Testzeitraum zur Verfügung.

**Testdaten:**

| Eingabe | Wert |
|---|---|
| Start | Erster Tag, `22:00` |
| Ende | Folgetag, `02:00` |
| Erwartete Gesamtdauer | `4:00` Stunden |

**Testschritte:**
1. Eine Arbeitszeit mit Start am ersten Tag um `22:00` und Ende am Folgetag um `02:00` erfassen.
2. Die Buchung speichern.
3. Die Einträge für beide Kalendertage kontrollieren.
4. Prüfen, ob die Teilzeiten zusammen der gesamten Arbeitszeit entsprechen.

**Erwartetes Ergebnis:**
- Die Arbeitszeit wird korrekt über Mitternacht verarbeitet.
- Der erste Tag umfasst `22:00–24:00` (zwei Stunden).
- Der Folgetag umfasst `00:00–02:00` (zwei Stunden).
- Die Gesamtzeit beträgt vier Stunden. Es geht keine Zeit verloren und es wird keine Zeit doppelt gezählt.

**Tatsächliches Ergebnis:** Es wurde keine Buchung gespeichert. Die Anwendung zeigte folgende Fehlermeldung an: «Das Ende muss am selben Tag nach dem Beginn liegen.»

**Status:** Fehlgeschlagen

**Nachweise:**

![Eingabe der Arbeitszeit über Mitternacht für TC-04.3](pictures/tc-04.3/Mitternachtssplit-Eingabe.png)

![Fehlermeldung beim Mitternachtssplit für TC-04.3](pictures/tc-04.3/Fehlermeldung-Mitternachtssplit.png)

**Bemerkungen:** Die Anwendung lässt derzeit keine Buchung zu, deren Endzeit am Folgetag liegt. Das erwartete Aufteilen der Arbeitszeit über Mitternacht funktioniert daher nicht.

---

### TC-04.4 – `24:00` als Tagesende verwenden

**Zweck:** Prüfen, ob `24:00` als Ende eines Kalendertages akzeptiert und korrekt verarbeitet wird.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Ein geeigneter Testtag ist ausgewählt.

**Testdaten:**

| Eingabe | Wert |
|---|---|
| Startzeit | `22:00` |
| Endzeit | `24:00` |
| Erwartete Dauer | `2:00` Stunden |

**Testschritte:**
1. Eine neue Arbeitszeitbuchung für den ausgewählten Tag öffnen.
2. Als Startzeit `22:00` eingeben.
3. Als Endzeit `24:00` eingeben.
4. Die Buchung speichern.
5. Kontrollieren, wie die Buchung in der Anwendung dargestellt wird und welchem Tag sie zugeordnet ist.

**Erwartetes Ergebnis:**
- Die Anwendung akzeptiert `24:00` als Tagesende.
- Die Buchung umfasst zwei Stunden.
- `24:00` wird als Ende des ausgewählten Tages behandelt und nicht fälschlicherweise als Tagesbeginn interpretiert.

**Tatsächliches Ergebnis:** Die Buchung wurde mit einer Arbeitszeit von zwei Stunden erfasst.

**Status:** Bestanden

**Nachweise:**

![Eingabe mit Tagesende 24:00 für TC-04.4](pictures/tc-04.4/Tagesende-Eingabe.png)

![Gespeicherte Buchung mit Tagesende 24:00 für TC-04.4](pictures/tc-04.4/Buchung-Tagesende-gespeichert.png)

**Bemerkungen:** Die Erfassung hat problemlos funktioniert.

---

### TC-04.5 – Arbeitszeit mit der Stempeluhr erfassen

**Zweck:** Prüfen, ob die Stempeluhr eine laufende Arbeitszeiterfassung korrekt startet, während der tatsächlichen Arbeitszeit aktiv bleibt und beim Ausstempeln eine vollständige Arbeitszeitbuchung erstellt.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Die Stempeluhr ist in der Anwendung verfügbar.
- Für dieses Konto läuft noch keine andere offene Stempelung.

**Testdaten:**
- Datum der Arbeitsphase: 15.12.2026
- Einstempelzeit: 19:48
- Ausstempelzeit: 19:52
- Erfasste Dauer: 0:04

**Testschritte:**
1. Die Stempeluhr öffnen.
2. Zu Beginn der tatsächlichen Arbeitsphase über die vorgesehene Funktion einstempeln.
3. Kontrollieren, ob die Stempeluhr den laufenden Status bzw. die bereits verstrichene Zeit anzeigt.
4. Die Stempeluhr während der normalen Arbeit aktiv weiterlaufen lassen. Den laufenden Zustand während dieser Arbeitsphase dokumentieren.
5. Nach Abschluss der Arbeitsphase über die vorgesehene Funktion ausstempeln.
6. Die erzeugte Arbeitszeitbuchung in der Zeiterfassung öffnen und Startzeit, Endzeit sowie Dauer kontrollieren.

**Erwartetes Ergebnis:**
- Das Einstempeln startet die Arbeitszeiterfassung.
- Während der tatsächlichen Arbeitsphase wird der aktive Stempelstatus korrekt angezeigt und die Zeit läuft weiter.
- Das Ausstempeln beendet die laufende Erfassung.
- Eine Buchung mit passender Start- und Endzeit sowie plausibler Dauer wird erstellt.
- Die Buchung bleibt anschliessend in der Zeiterfassung sichtbar.

**Tatsächliches Ergebnis:** Das Einstempeln wurde registriert. Während der tatsächlichen Arbeitsphase blieb die Stempeluhr aktiv und zeigte die laufende Arbeitszeiterfassung an. Nach dem Ausstempeln wurde die Erfassung beendet und die daraus entstandene Arbeitszeitbuchung konnte in der Zeiterfassung kontrolliert werden.

**Status:** Bestanden

**Nachweise:**

![Stempeluhr beim Starten der Arbeitszeiterfassung](pictures/tc-04.5/Stempeluhr-einstempeln.png)

![Stempeluhr während der laufenden tatsächlichen Arbeitszeit](pictures/tc-04.5/Stempeluhr-waehrend-laufender-Arbeitszeit.png)

![Stempeluhr beim Beenden der Arbeitszeiterfassung](pictures/tc-04.5/Stempeluhr-ausstempeln.png)

![Erfasste Arbeitszeitbuchung nach dem Ausstempeln](pictures/tc-04.5/Arbeitszeitbuchung-nach-ausstempeln.png)

**Bemerkungen:** Die Stempeluhr konnte während einer tatsächlichen Arbeitsphase verwendet werden. Der laufende Zustand war während der Arbeit sichtbar. Nach dem Ausstempeln war die erfasste Arbeitszeit in der Zeiterfassung vorhanden.

---

### TC-04.6 – Zeiterfassung mobil und über HTTPS verwenden

**Zweck:** Prüfen, ob die Zeiterfassung auch auf einem mobilen Gerät bzw. in einer mobilen Bildschirmansicht bedienbar ist und über die bereitgestellte HTTPS-Adresse aufgerufen werden kann.

**Vorbedingungen:**
- Die Anwendung ist über ihre vorgesehene HTTPS-Adresse erreichbar.
- Ein gültiges Testkonto ist vorhanden.
- Ein Smartphone oder alternativ die mobile Bildschirmansicht der Browser-Entwicklerwerkzeuge steht zur Verfügung.

**Testschritte:**
1. Die Anwendung über die HTTPS-Adresse auf dem mobilen Gerät bzw. in der mobilen Browseransicht öffnen.
2. Prüfen, ob die Seite ohne Zertifikatswarnung geladen wird.
3. Mit dem Testkonto anmelden.
4. Die Zeiterfassung öffnen und prüfen, ob die relevanten Bedienelemente auf dem mobilen Bildschirm sichtbar und bedienbar sind.
5. Eine Testbuchung erfassen oder eine bereits vorhandene Testbuchung öffnen.
6. Prüfen, ob die Buchung auf dem mobilen Gerät gespeichert und angezeigt wird.
7. Die Buchung auf einem weiteren Client kontrollieren.

**Erwartetes Ergebnis:**
- Die Anwendung ist über HTTPS erreichbar.
- Es erscheint keine Zertifikatswarnung.
- Die Seite und die relevanten Funktionen sind auf dem mobilen Bildschirm bedienbar.
- Die Testbuchung kann wie vorgesehen erfasst bzw. angezeigt werden und ist auch auf anderen Clients sichtbar.

**Tatsächliches Ergebnis:** Die Anwendung war erreichbar. Die Testbuchung konnte erfasst werden und war anschliessend auch auf den anderen Clients sichtbar.

**Status:** Bestanden

**Nachweise:**

![Erreichbarkeit der Anwendung auf dem mobilen Gerät für TC-04.6](pictures/tc-04.6/Https-Erreichbarkeit-Mobil.jpg)

![Formular zur mobilen Zeiterfassung für TC-04.6](pictures/tc-04.6/Mobile-Zeitbuchung-Formular.jpg)

![Erfolgreich gespeicherte mobile Buchung für TC-04.6](pictures/tc-04.6/Mobile-Zeitbuchung-gespeichert.jpg)

![Gespeicherte Buchung auf dem Desktop für TC-04.6](pictures/tc-04.6/Desktop-Zeitbuchung-gespeichert.png)

**Testgerät / Browser:** iPhone 13 Pro (Google Chrome) und Desktop-PC (Google Chrome).

**Bemerkungen:** Die Erfassung hat funktioniert. Die mobile Ansicht war jedoch weniger übersichtlich als die Desktop-Ansicht.

---

### TC-04.7 – Persistenz nach Neuladen und erneuter Anmeldung prüfen

**Zweck:** Prüfen, ob gespeicherte Arbeitszeitbuchungen nach dem Neuladen der Seite und nach einer erneuten Anmeldung weiterhin vorhanden sind.

**Vorbedingungen:**
- Mindestens eine Buchung aus einem vorherigen Testfall wurde erfolgreich gespeichert.
- Der Benutzer ist angemeldet.

**Testschritte:**
1. Eine zuvor gespeicherte Testbuchung in der Übersicht kontrollieren.
2. Die Browserseite neu laden.
3. Prüfen, ob die Buchung weiterhin vorhanden ist und dieselben Werte enthält.
4. Von der Anwendung abmelden.
5. Die Anwendung erneut öffnen und mit dem Testkonto anmelden.
6. Dieselbe Buchung erneut kontrollieren.

**Erwartetes Ergebnis:**
- Die Buchung bleibt nach dem Neuladen erhalten.
- Die Buchung bleibt auch nach dem Abmelden und erneuten Anmelden vorhanden.
- Datum, Startzeit, Endzeit und Dauer sind unverändert und korrekt.

**Tatsächliches Ergebnis:** Alle zuvor erfassten Daten waren nach dem Neuladen und der erneuten Anmeldung weiterhin vorhanden.

**Status:** Bestanden

**Nachweise:**

![Buchung vor dem Neuladen für TC-04.7](pictures/tc-04.7/Buchung-vor-Neuladen.png)

![Buchung nach dem Neuladen für TC-04.7](pictures/tc-04.7/Buchung-nach-Neuladen.png)

![Buchung nach der erneuten Anmeldung für TC-04.7](pictures/tc-04.7/Buchung-nach-Neuanmeldung.png)

**Bemerkungen:** Die gespeicherten Daten waren nach beiden Prüfschritten weiterhin vorhanden.

---

### TC-04.8 – Monatsauswertung mit CSV-Export vergleichen

**Zweck:** Prüfen, ob die gespeicherten Arbeitszeiten in der Monatsauswertung und im CSV-Export korrekt und übereinstimmend dargestellt werden.

**Vorbedingungen:**
- Für den ausgewählten Testmonat existieren gespeicherte Testbuchungen.
- Die zu prüfenden Buchungen sind in der Anwendung vorhanden.

**Testschritte:**
1. Die Monatsauswertung für den verwendeten Testmonat öffnen.
2. Die Testbuchungen und die angezeigten Zeitwerte kontrollieren.
3. Den CSV-Export für denselben Zeitraum ausführen.
4. Die exportierte CSV-Datei öffnen.
5. Datum, Start- und Endzeiten sowie die vorhandenen Summen mit der Anwendung vergleichen.
6. Besonders die Buchung über Mitternacht und die Buchung mit `24:00` kontrollieren, sofern sie im Export enthalten sind.

**Erwartetes Ergebnis:**
- Der CSV-Export wird erfolgreich erstellt und kann geöffnet werden.
- Die exportierten Buchungen stimmen mit den gespeicherten Buchungen und der Monatsauswertung überein.
- Arbeitszeiten werden weder ausgelassen noch doppelt gezählt.
- Datums- und Zeitangaben werden korrekt dargestellt.

**Tatsächliches Ergebnis:** Die Monatsauswertung und der CSV-Export entsprachen dem erwarteten Ergebnis. Es wurden keine Abweichungen festgehalten.

**Status:** Bestanden

**Nachweise:**

![Monatsauswertung für TC-04.8](pictures/tc-04.8/Monatsauswertung.png)

![CSV-Export für TC-04.8](pictures/tc-04.8/CSV-Export-Vorschau.png)

**Exportierte Datei:** [zeitexport-2026-12.csv](pictures/tc-04.8/Tempus-luca.meier-2026-12.csv)

**Bemerkungen:** Der Export hat erwartungsgemäss funktioniert.

---

## 6. Gesamtauswertung

| Kennzahl | Ergebnis |
|---|---:|
| Anzahl Testfälle | 8 |
| Bestanden | 7 |
| Fehlgeschlagen | 1 |
| Blockiert | 0 |
| Offen | 0 |

### Festgestellte Abweichungen

| Testfall | Beobachtetes Verhalten | Erwartetes Verhalten | Status |
|---|---|---|---|
| TC-04.3 | Die Anwendung lehnt eine Buchung ab, deren Endzeit am Folgetag liegt. Meldung: «Das Ende muss am selben Tag nach dem Beginn liegen.» | Die Arbeitszeit wird über Mitternacht hinweg korrekt auf beide Kalendertage aufgeteilt. | Fehlgeschlagen |

### Fazit

Von acht Testfällen wurden sieben bestanden. Der Test zur Erfassung einer Arbeitszeit über Mitternacht (TC-04.3) ist fehlgeschlagen, da die Anwendung nur Endzeiten am selben Tag akzeptiert. Die übrigen geprüften Funktionen haben wie erwartet funktioniert.

---

## 7. Ablage und Benennung der Nachweise

Die Screenshots und die exportierte CSV-Datei werden relativ zu dieser Markdown-Datei im Ordner `pictures/` abgelegt. Für jeden Testfall gibt es einen eigenen Unterordner.

```text
docs/
└── testcases/
    └── r3/
        ├── tc-04-r3-zeiterfassung.md
        └── pictures/
            ├── tc-04.1/
            ├── tc-04.2/
            ├── tc-04.3/
            ├── tc-04.4/
            ├── tc-04.5/
            ├── tc-04.6/
            ├── tc-04.7/
            └── tc-04.8/
```

**Hinweise zu den Nachweisen:**
- Pro Testfall sollen aussagekräftige Screenshots den ausgeführten Test und das Ergebnis belegen.
- Bei Tests mit einer Veränderung oder einem Zustandswechsel (z. B. Bearbeiten oder Neuladen) sind Vorher- und Nachher-Zustand sinnvoll.
- Fehlgeschlagene Tests sollen nach Möglichkeit mit einem Screenshot der Fehlermeldung dokumentiert werden.
- Screenshots dürfen keine Passwörter, Zugangsdaten oder unnötigen personenbezogenen Daten enthalten.
- Der Name des Testgeräts und des Browsers wird bei TC-04.6 ergänzt, damit die Testumgebung nachvollziehbar bleibt.
