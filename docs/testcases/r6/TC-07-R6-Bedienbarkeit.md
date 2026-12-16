# TC-07 – R6: Bedienbarkeit (Usability) auf Desktop und Mobilgeräten

## 1. Testinformationen

| Angabe | Wert |
|---|---|
| Test-ID | TC-07 |
| Testbereich | R6 – Bedienbarkeit (Usability) |
| Testmethode | Strukturierter manueller Usability-Walkthrough |
| Testumgebung | Webanwendung über HTTPS; Desktop und mobile Geräte |
| Testdurchführung | Oliver Hagenbrock |
| Testdatum | 15.12.2026 |
| Verwendetes Testkonto | Luca Meier (Rolle: Mitarbeit) |
| Desktop-Gerät / Browser | HP Elite c360 830 13-inch G10 2-in-1 Notebook PC (Google Chrome) |
| Mobiles Gerät / Browser | iPhone 13 Pro (Google Chrome und Firefox) |

## 2. Testziel

Es wird beurteilt, ob Mitarbeitende die Bereiche Arbeitszeiterfassung, Stempeluhr, Abwesenheiten, Monatsauswertung und Projektstunden nachvollziehbar finden und bedienen können. Die zentralen Funktionen sollen ohne unnötige Suchwege auffindbar sein. Zusätzlich wird geprüft, ob die Darstellung auf kleineren Bildschirmen übersichtlich bleibt und ob alle wichtigen Bedienelemente mobil gut erreichbar sind.

Der Schwerpunkt liegt auf der Bedienführung und der Darstellung. Die fachliche Korrektheit und das Speichern von Arbeitszeiten werden – soweit relevant – durch die entsprechenden Funktionstests geprüft.

## 3. Allgemeine Voraussetzungen

- Die Testanwendung ist über die vorgesehene HTTPS-Adresse erreichbar.
- Ein gültiges Testkonto mit den für die Prüfung erforderlichen Berechtigungen ist vorhanden.
- Die Anwendung kann auf einem Desktop sowie auf einem mobilen Gerät geöffnet werden.
- Für Aktionen, bei denen Daten verändert werden, wird ein geeigneter Testzeitraum verwendet.
- Die Bereiche werden möglichst von der Startseite aus und ohne vorherige Hinweise oder direkte Menüangaben gesucht. So lässt sich beurteilen, ob die Navigation selbsterklärend ist.
- Es werden keine produktiven Daten absichtlich verändert oder gelöscht.
- Eine Test-Stempelung wird nach dem Test wieder beendet.
- Zugangsdaten und Passwörter werden weder in dieser Dokumentation noch in Screenshots festgehalten.

## 4. Bewertungskriterien

### 4.1 Bewertungsskala

Für die Auffindbarkeit, Navigation sowie Darstellung und Bedienbarkeit wird folgende Skala verwendet:

| Bewertung | Beschreibung |
|---|---|
| **1 – Sehr gut** | Die Funktion ist sofort auffindbar und intuitiv bedienbar. Die Darstellung ist klar und vollständig. |
| **2 – Gut** | Die Funktion ist gut auffindbar und bedienbar. Es gibt höchstens kleine Unklarheiten oder geringfügige Darstellungsprobleme. |
| **3 – Verbesserungswürdig** | Die Navigation oder Bedienung ist teilweise unklar. Es sind mehrere Versuche oder Umwege nötig oder die Darstellung erschwert die Nutzung. |
| **4 – Unzureichend** | Die Funktion wird kaum gefunden oder kann wegen erheblicher Bedienungs- bzw. Darstellungsprobleme nicht sinnvoll genutzt werden. |
| **Nicht bewertbar** | Die Funktion ist in der Testumgebung nicht vorhanden oder aufgrund fehlender Berechtigungen nicht zugänglich. |

Die Bewertung wird – soweit der jeweilige Testfall auf beiden Geräten durchgeführt werden kann – getrennt für Desktop und Mobilgerät eingetragen.

### 4.2 Prüfpunkte für Darstellung und Bedienbarkeit

Bei jedem Test wird zusätzlich geprüft:

- Sind wichtige Informationen und Bedienelemente sichtbar?
- Sind Beschriftungen, Symbole und Schaltflächen verständlich?
- Sind Schaltflächen und Eingabefelder gut erreichbar und bedienbar?
- Werden Inhalte abgeschnitten oder überlagern sich Elemente?
- Ist horizontales Scrollen nötig, obwohl die Ansicht ohne dieses Scrollen bedienbar sein sollte?
- Ist erkennbar, welche Aktion als Nächstes ausgeführt werden kann und ob eine Aktion erfolgreich war?

**Hinweis zur Statusvergabe:** Eine fehlende Funktion oder fehlende Berechtigung wird als "Blockiert" dokumentiert. Sie ist nicht automatisch ein Usability-Fehler. Unklare Beschriftungen, schwer auffindbare Navigation oder problematische Darstellungen werden als Usability-Beobachtungen festgehalten. Eine Bewertung von 3 oder 4 wird im Feld "Beobachtungen" begründet.

**Hinweis zur Interpretation:** Der Status "Bestanden" bedeutet, dass der jeweilige Test durchgeführt und die Kernfunktion genutzt werden konnte. Er bedeutet nicht, dass es keinerlei Verbesserungsmöglichkeiten gibt. Solche Punkte werden separat mit der Bewertungsskala und in den Beobachtungen festgehalten.

## 5. Übersicht der Testfälle

| Testfall | Beschreibung | Status |
|---|---|---|
| TC-07.1 | Arbeitszeiterfassung finden und bedienen | Bestanden |
| TC-07.2 | Stempeluhr finden und bedienen | Bestanden |
| TC-07.3 | Abwesenheiten finden und bedienen | Bestanden |
| TC-07.4 | Monatsauswertung finden und prüfen | Bestanden |
| TC-07.5 | Projektstunden finden und prüfen | Bestanden |

**Verwendete Statuswerte:** `Offen`, `Bestanden`, `Fehlgeschlagen`, `Blockiert`.

---

## 6. Detaillierte Testfälle

### TC-07.1 – Arbeitszeiterfassung finden und bedienen

**Zweck:** Prüfen, ob Mitarbeitende den Bereich für die Arbeitszeiterfassung auf Desktop und mobil leicht finden und die Erfassungsmaske ohne unnötige Hürden bedienen können.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Ein geeigneter Testtag ist vorhanden.

**Testschritte – Desktop:**
1. Von der Startseite der Anwendung aus den Bereich für die Arbeitszeiterfassung suchen.
2. Den Navigationsweg notieren (z. B. verwendeter Menüpunkt oder Navigationsschritt).
3. Die Erfassungsmaske öffnen.
4. Prüfen, ob die Felder und Aktionen verständlich beschriftet sind.
5. Eine vorgesehene Testbuchung erfassen oder eine vorhandene Testbuchung öffnen.
6. Prüfen, ob Speichern, Abbrechen und die Rückkehr zur Übersicht verständlich und leicht auffindbar sind.

**Testschritte – Mobil:**
1. Die Anwendung auf dem iPhone öffnen und die Prüfung in Google Chrome sowie Firefox durchführen.
2. Den Bereich für die Arbeitszeiterfassung von der Startseite aus suchen.
3. Die Erfassungsmaske öffnen und dieselben wesentlichen Bedienelemente prüfen.
4. Prüfen, ob sich Eingabefelder und Schaltflächen ohne Darstellungsprobleme bedienen lassen.

**Erwartetes Ergebnis:**
- Die Arbeitszeiterfassung ist auf Desktop und mobil nachvollziehbar auffindbar.
- Navigationsbezeichnungen und Eingabefelder sind verständlich.
- Wichtige Bedienelemente sind sichtbar und bedienbar.
- Die Erfassungsmaske kann ohne störende Darstellungs- oder Navigationsprobleme genutzt werden.

**Tatsächliches Ergebnis:** Die Arbeitszeiterfassung war auf Desktop und mobil direkt über die Startseite erreichbar. Die Erfassungsmaske konnte aufgerufen und verwendet werden. Bei der Bedienung des Endzeitfeldes und bei der mobilen Darstellung wurden jedoch kleinere bis deutliche Schwächen festgestellt.

**Navigationsweg:**
- Desktop: Hauptseite (Übersicht) → Zeit erfassen
- Mobil: Hauptseite (Übersicht) → Zeit erfassen

**Bewertung:**
- Navigation: Desktop 1 · Mobil 1
- Darstellung und Bedienbarkeit: Desktop 2 · Mobil 3

**Status:** Bestanden

**Screenshot / Nachweis:**

![TC-07.1 – Arbeitszeiterfassung auf dem Desktop](pictures/tc-07.1/Arbeitszeiterfassung-Desktop.png)
![TC-07.1 – Arbeitszeiterfassung mobil in Google Chrome](pictures/tc-07.1/Arbeitszeiterfassung-Mobil-Google.jpg)
![TC-07.1 – Arbeitszeiterfassung mobil in Firefox](pictures/tc-07.1/Arbeitszeiterfassung-Mobil-Firefox.jpg)

**Beobachtungen:** Die Navigation funktionierte problemlos. Der Bereich war sofort auffindbar und die Erfassungsmaske konnte ohne Umwege geöffnet werden. Auf dem Desktop ist das Feld "Ende (hh:mm)" allerdings nicht wie das Feld "Beginn" als Zeiteingabefeld umgesetzt. Die Zeit muss deshalb manuell eingegeben werden. Dabei sind zunächst auch andere Eingaben als Zahlen möglich, die erst durch die anschliessende Validierung zurückgewiesen werden. Beim Feld "Beginn" verhindert die Zeiteingabe solche ungültigen Eingaben bereits während der Eingabe.

Auf dem Mobilgerät tritt dasselbe Verhalten auf. Zusätzlich sind die Eingabefelder teilweise unterschiedlich gross und überlagern sich stellenweise. Dadurch wirkt die mobile Erfassungsmaske weniger übersichtlich und ist schwieriger zu bedienen.

---

### TC-07.2 – Stempeluhr finden und bedienen

**Zweck:** Prüfen, ob die Stempeluhr auffindbar ist und sich das Ein- und Ausstempeln auf Desktop und mobil verständlich bedienen lässt.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Die Stempeluhr ist für das Testkonto verfügbar.
- Für dieses Konto läuft noch keine andere offene Stempelung.

**Testschritte – Desktop:**
1. Von der Startseite aus nach der Stempeluhr suchen.
2. Den Navigationsweg und die verwendeten Bezeichnungen notieren.
3. Die Stempeluhr öffnen.
4. Prüfen, ob klar erkennbar ist, wie eine Stempelung gestartet und beendet wird.
5. Eine Test-Stempelung starten.
6. Prüfen, ob der laufende Stempelstatus verständlich angezeigt wird.
7. Die Test-Stempelung wieder beenden und prüfen, ob die Rückmeldung verständlich ist.

**Testschritte – Mobil:**
1. Die Anwendung auf dem iPhone öffnen und die Prüfung in Google Chrome sowie Firefox durchführen.
2. Von der Startseite aus nach der Stempeluhr suchen.
3. Die Stempeluhr öffnen.
4. Prüfen, ob Start- und Stopp-Funktionen sichtbar, verständlich bezeichnet und gut bedienbar sind.
5. Die Test-Stempelung anschliessend wieder beenden.

**Erwartetes Ergebnis:**
- Die Stempeluhr ist auffindbar.
- Start- und Stopp-Aktion sind verständlich bezeichnet.
- Der laufende Stempelstatus ist klar erkennbar.
- Die Bedienelemente sind auf Desktop und mobil vollständig sichtbar und bedienbar.
- Nach dem Starten und Beenden ist erkennbar, ob die jeweilige Aktion ausgeführt wurde.

**Tatsächliches Ergebnis:** Die Stempeluhr konnte auf Desktop und mobil gestartet und beendet werden. Der laufende Stempelstatus sowie die verfügbaren Aktionen waren verständlich dargestellt. Die Funktion war beim ersten Suchen allerdings nicht sofort als Stempeluhr erkennbar.

**Navigationsweg:**
- Desktop: Hauptseite (Übersicht) → Jetzt einstempeln. Während der laufenden Stempelung stehen die Aktionen "Zeit buchen" und "Verwerfen" zur Verfügung.
- Mobil: Hauptseite (Übersicht) → Jetzt einstempeln. Während der laufenden Stempelung stehen die Aktionen "Zeit buchen" und "Verwerfen" zur Verfügung.

**Bewertung:**
- Navigation: Desktop 2 · Mobil 2
- Darstellung und Bedienbarkeit: Desktop 1 · Mobil 1

**Status:** Bestanden

**Screenshot / Nachweis:**

![TC-07.2 – Stempeluhr auf dem Desktop](pictures/tc-07.2/Stempeluhr-einstempeln-Desktop.png)
![TC-07.2 – Stempeluhr nach dem Starten auf dem Desktop](pictures/tc-07.2/Stempeluhr-ausstempeln-Dekstop.png)
![TC-07.2 – Laufende und gebuchte Stempelung auf dem Desktop](pictures/tc-07.2/Stempeluhr-laufend-und-gebucht-Desktop.png)
![TC-07.2 – Aktion zum Verwerfen der Stempelung auf dem Desktop](pictures/tc-07.2/Stempeluhr-verwerfen-Desktop.png)
![TC-07.2 – Stempeluhr mobil in Google Chrome](pictures/tc-07.2/Stempeluhr-einstempeln-Mobil-Google.jpg)
![TC-07.2 – Stempeluhr nach dem Starten mobil in Google Chrome](pictures/tc-07.2/Stempeluhr-ausstempeln-Mobil-Google.jpg)
![TC-07.2 – Laufende Stempelung mobil in Google Chrome](pictures/tc-07.2/Stempeluhr-laufend-Mobil-Google.jpg)
![TC-07.2 – Stempeluhr mobil in Firefox](pictures/tc-07.2/Stempeluhr-einstempeln-Mobil-Firefox.jpg)
![TC-07.2 – Stempeluhr nach dem Starten mobil in Firefox](pictures/tc-07.2/Stempeluhr-ausstempeln-Mobil-Firefox.jpg)
![TC-07.2 – Laufende Stempelung mobil in Firefox](pictures/tc-07.2/Stempeluhr-laufend-Mobil-Firefox.jpg)

**Beobachtungen:** Beim ersten Versuch war die Stempeluhr nicht direkt auffindbar. Zunächst war deshalb nicht ersichtlich, dass die Funktion vorhanden ist. Nachdem der Navigationsweg bekannt war, liess sie sich sowohl auf dem Desktop als auch mobil schnell und mit wenigen Klicks erreichen. Deshalb wurde die Navigation auf beiden Geräten mit 2 bewertet. Die Darstellung und Bedienung waren hingegen übersichtlich und funktionierten problemlos.

---

### TC-07.3 – Abwesenheiten finden und bedienen

**Zweck:** Prüfen, ob der Bereich für Abwesenheiten leicht auffindbar ist und die vorhandenen Informationen und Aktionen verständlich dargestellt werden.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Das Testkonto besitzt die für die Ansicht erforderlichen Berechtigungen.

**Testschritte – Desktop:**
1. Von der Startseite aus den Bereich für Abwesenheiten suchen.
2. Den Navigationsweg und die verwendeten Bezeichnungen notieren.
3. Die Abwesenheitsübersicht bzw. die entsprechende Ansicht öffnen.
4. Prüfen, ob Abwesenheitsarten, Zeiträume und vorhandene Aktionen verständlich dargestellt werden.
5. Falls eine geeignete Testfunktion vorhanden ist, diese aufrufen. Keine produktiven Abwesenheiten verändern.

**Testschritte – Mobil:**
1. Die Anwendung auf dem iPhone öffnen und die Prüfung in Google Chrome sowie Firefox durchführen.
2. Den Bereich für Abwesenheiten suchen und öffnen.
3. Prüfen, ob Informationen und Bedienelemente vollständig sichtbar und bedienbar sind.

**Erwartetes Ergebnis:**
- Der Bereich für Abwesenheiten ist nachvollziehbar auffindbar.
- Informationen und Aktionen sind verständlich bezeichnet.
- Die Ansicht ist auf Desktop und mobil übersichtlich und ohne abgeschnittene Bedienelemente nutzbar.

**Tatsächliches Ergebnis:** Die Abwesenheiten waren auf Desktop und mobil direkt über die Startseite erreichbar. Die Übersicht und die Funktion zum Beantragen einer Abwesenheit waren verständlich angeordnet. Auf dem Mobilgerät waren die Felder allerdings nicht einheitlich gross.

**Navigationsweg:**
- Desktop: Hauptseite (Übersicht) → Abwesenheiten → Abwesenheit beantragen
- Mobil: Hauptseite (Übersicht) → Abwesenheiten → Abwesenheit beantragen

**Bewertung:**
- Navigation: Desktop 1 · Mobil 1
- Darstellung und Bedienbarkeit: Desktop 1 · Mobil 2

**Status:** Bestanden

**Screenshot / Nachweis:**

![TC-07.3 – Abwesenheiten auf dem Desktop](pictures/tc-07.3/Abwesenheiten-Desktop.png)
![TC-07.3 – Abwesenheiten mobil in Google Chrome](pictures/tc-07.3/Abwesenheiten-Mobil-Google.jpg)
![TC-07.3 – Abwesenheiten mobil in Firefox](pictures/tc-07.3/Abwesenheiten-Mobil-Firefox.jpg)

**Beobachtungen:** Die Menüführung war sowohl auf dem Desktop als auch mobil sehr gut nachvollziehbar. Der Bereich wurde direkt gefunden. Auf dem Mobilgerät sind die Eingabefelder jedoch nicht alle gleich gross, weshalb die Darstellung mit 2 statt 1 bewertet wurde.

---

### TC-07.4 – Monatsauswertung finden und prüfen

**Zweck:** Prüfen, ob die Monatsauswertung leicht auffindbar ist und die angezeigten Informationen verständlich und übersichtlich dargestellt werden.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Für einen geeigneten Monat sind Testdaten vorhanden.

**Testschritte – Desktop:**
1. Von der Startseite aus die Monatsauswertung suchen.
2. Den Navigationsweg notieren.
3. Die Auswertung für einen geeigneten Monat öffnen.
4. Prüfen, ob Monat, Arbeitszeiten, Summen und weitere angezeigte Informationen verständlich zugeordnet sind.
5. Prüfen, ob die Navigation zwischen Monaten klar erkennbar und bedienbar ist.

**Testschritte – Mobil:**
1. Die Anwendung auf dem iPhone öffnen und die Prüfung in Google Chrome sowie Firefox durchführen.
2. Die Monatsauswertung suchen und öffnen.
3. Prüfen, ob wichtige Werte lesbar bleiben und keine wesentlichen Inhalte oder Bedienelemente abgeschnitten werden.
4. Falls vorhanden, die Navigation zwischen Monaten ausprobieren.

**Erwartetes Ergebnis:**
- Die Monatsauswertung ist einfach auffindbar.
- Die angezeigten Werte und Bezeichnungen sind verständlich.
- Die Navigation zwischen Monaten ist nachvollziehbar.
- Die Auswertung bleibt auch auf kleineren Bildschirmen lesbar und bedienbar.

**Tatsächliches Ergebnis:** Die Monatsauswertung war auf Desktop und mobil direkt über die Startseite erreichbar. Die angezeigten Informationen waren übersichtlich und nachvollziehbar. Auf dem Mobilgerät muss zusätzlich gescrollt werden, um alle Daten zu sehen. Dies beeinträchtigte die Bedienbarkeit jedoch nicht wesentlich.

**Navigationsweg:**
- Desktop: Hauptseite (Übersicht) → Monatsauswertung
- Mobil: Hauptseite (Übersicht) → Monatsauswertung

**Bewertung:**
- Navigation: Desktop 1 · Mobil 1
- Darstellung und Bedienbarkeit: Desktop 1 · Mobil 1

**Status:** Bestanden

**Screenshot / Nachweis:**

![TC-07.4 – Monatsauswertung auf dem Desktop](pictures/tc-07.4/Monatsauswertung-Desktop.png)
![TC-07.4 – Monatsauswertung mobil in Google Chrome](pictures/tc-07.4/Monatsauswertung-Mobil-Google.jpg)
![TC-07.4 – Monatsauswertung mobil in Firefox](pictures/tc-07.4/Monatsauswertung-Mobil-Firefox.jpg)

**Beobachtungen:** Die Monatsauswertung ist schnell auffindbar und sowohl auf dem Desktop als auch mobil übersichtlich aufgebaut. Auf dem Mobilgerät ist zusätzliches Scrollen erforderlich, um alle Daten einzusehen. Dies wurde jedoch nicht als störend empfunden und beeinträchtigt die Übersichtlichkeit nicht.

---

### TC-07.5 – Projektstunden finden und prüfen

**Zweck:** Prüfen, ob der Bereich für Projektstunden auffindbar ist und die vorhandenen Informationen und Aktionen nachvollziehbar dargestellt werden.

**Vorbedingungen:**
- Der Benutzer ist angemeldet.
- Das Testkonto besitzt Zugriff auf den entsprechenden Bereich.
- Falls erforderlich, sind geeignete Testdaten vorhanden.

**Testschritte – Desktop:**
1. Von der Startseite aus den Bereich für Projektstunden suchen.
2. Den Navigationsweg und die verwendeten Bezeichnungen notieren.
3. Den entsprechenden Bereich öffnen.
4. Prüfen, ob Projekte, Stunden und verfügbare Aktionen verständlich dargestellt werden.
5. Falls eine passende Testfunktion vorhanden ist, diese aufrufen, ohne produktive Daten unbeabsichtigt zu verändern.

**Testschritte – Mobil:**
1. Die Anwendung auf dem iPhone öffnen und die Prüfung in Google Chrome sowie Firefox durchführen.
2. Den Bereich für Projektstunden suchen und öffnen.
3. Prüfen, ob Informationen, Tabellen und Bedienelemente auf dem kleineren Bildschirm nutzbar bleiben.

**Erwartetes Ergebnis:**
- Der Bereich für Projektstunden ist nachvollziehbar auffindbar.
- Die angezeigten Informationen und Aktionen sind verständlich.
- Die Ansicht ist auf Desktop und mobil vollständig und ohne störende Darstellungsfehler nutzbar.

**Tatsächliches Ergebnis:** Der Bereich war auf Desktop und mobil direkt auf der Hauptseite unter der Bezeichnung "Stunden pro Projekt" zu finden. Die Informationen waren übersichtlich dargestellt und gut lesbar.

**Navigationsweg:**
- Desktop: Hauptseite (Übersicht) → Stunden pro Projekt
- Mobil: Hauptseite (Übersicht) → Stunden pro Projekt

**Bewertung:**
- Navigation: Desktop 1 · Mobil 1
- Darstellung und Bedienbarkeit: Desktop 1 · Mobil 1

**Status:** Bestanden

**Screenshot / Nachweis:**

![TC-07.5 – Stunden pro Projekt auf dem Desktop](pictures/tc-07.5/Projektstunden-Desktop.png)
![TC-07.5 – Stunden pro Projekt mobil in Google Chrome](pictures/tc-07.5/Projektstunden-Mobil-Google.jpg)
![TC-07.5 – Stunden pro Projekt mobil in Firefox](pictures/tc-07.5/Projektstunden-Mobil-Firefox.jpg)

**Beobachtungen:** Der Bereich ist auf der Hauptseite leicht zu finden. Die Bezeichnung "Stunden pro Projekt" ist zwar nicht identisch mit dem Begriff "Projektstunden", der Inhalt ist jedoch eindeutig erkennbar. Die Darstellung ist auf Desktop und mobil übersichtlich, weshalb keine Abzüge vorgenommen wurden.

---

## 7. Gesamtauswertung

| Kennzahl | Ergebnis |
|---|---:|
| Anzahl Teiltests | 5 |
| Bestanden | 5 |
| Fehlgeschlagen | 0 |
| Blockiert | 0 |
| Offen | 0 |

### Festgestellte Usability-Punkte

| Testfall | Gerät / Ansicht | Beobachtung | Auswirkung auf die Bedienung |
|---|---|---|---|
| TC-07.1 | Desktop | Das Feld "Ende (hh:mm)" ist nicht wie das Feld "Beginn" als Zeiteingabefeld umgesetzt. Ungültige Eingaben werden erst bei der Validierung zurückgewiesen. | Die Eingabe ist weniger intuitiv und weniger konsistent. |
| TC-07.1 | Mobil | Die Eingabefelder sind teilweise unterschiedlich gross und überlagern sich stellenweise. | Die Erfassungsmaske wirkt unübersichtlich und ist schwieriger zu bedienen. |
| TC-07.2 | Desktop und mobil | Die Stempeluhr war beim ersten Versuch nicht sofort auffindbar. Nach dem Kennenlernen des Navigationswegs war sie schnell erreichbar. | Beim ersten Zugriff entsteht eine kleine Suchhürde. |
| TC-07.3 | Mobil | Die Eingabefelder sind teilweise unterschiedlich gross. | Die Darstellung wirkt weniger einheitlich. |
| TC-07.4 | Mobil | Für die vollständige Monatsauswertung ist zusätzliches Scrollen erforderlich. | Keine wesentliche Einschränkung; die Übersichtlichkeit bleibt erhalten. |

### Positive Beobachtungen

- Die Arbeitszeiterfassung, Abwesenheiten, Monatsauswertung und Projektstunden sind über die Hauptseite gut erreichbar.
- Die Stempeluhr lässt sich nach dem ersten Auffinden einfach bedienen.
- Die Stempeluhr sowie die Monatsauswertung und Projektstunden sind auf dem Mobilgerät übersichtlich dargestellt.
- Die geprüften Kernbereiche konnten sowohl auf dem Desktop als auch auf dem iPhone in Google Chrome und Firefox aufgerufen und verwendet werden.

### Fazit

Alle fünf Testfälle konnten erfolgreich durchgeführt werden. Die zentralen Bereiche sind auf dem Desktop und auf mobilen Geräten grundsätzlich gut auffindbar und bedienbar. Besonders positiv ist, dass die meisten Funktionen direkt über die Hauptseite erreichbar sind und die Stempeluhr nach dem ersten Auffinden einfach verwendet werden kann.

Verbesserungspotenzial besteht vor allem bei der mobilen Arbeitszeiterfassung. Dort sind die Eingabefelder teilweise unterschiedlich gross und überlagern sich stellenweise. Auch das Feld für die Endzeit ist weniger intuitiv umgesetzt als das Feld für den Beginn. Bei den Abwesenheiten fallen auf dem Mobilgerät ebenfalls unterschiedlich grosse Eingabefelder auf. Die Stempeluhr könnte zudem beim ersten Zugriff deutlicher erkennbar sein.

Insgesamt erfüllt die Anwendung die grundlegenden Anforderungen an die Bedienbarkeit. Die festgestellten Punkte schränkten die Durchführung der fünf Testfälle nicht grundsätzlich ein, sollten bei einer Weiterentwicklung der Benutzeroberfläche jedoch berücksichtigt werden.

---

## 8. Ablage und Benennung der Nachweise

Die Screenshots werden in den jeweiligen Unterordnern unter `pictures/` abgelegt. Der Ordner liegt direkt neben dieser Markdown-Datei.

```text
docs/
└── testcases/
    └── r6/
        ├── tc-07-r6-bedienbarkeit.md
        └── pictures/
            ├── tc-07.1/
            ├── tc-07.2/
            ├── tc-07.3/
            ├── tc-07.4/
            └── tc-07.5/
```

**Hinweise zu den Nachweisen:**
- Pro relevantem Testfall sollen aussagekräftige Screenshots den geprüften Bereich belegen.
- Bei Desktop-/Mobilvergleichen werden nach Möglichkeit beide Ansichten festgehalten.
- Bei Problemen wird der betroffene Bereich so aufgenommen, dass die Einschränkung erkennbar ist.
- Bei der Stempeluhr kann zusätzlich ein Screenshot des laufenden Status hilfreich sein.
- Screenshots dürfen keine Passwörter, Zugangsdaten oder unnötigen personenbezogenen Daten enthalten.
- In die Dokumentation werden nur tatsächlich erstellte Screenshots eingebunden.
