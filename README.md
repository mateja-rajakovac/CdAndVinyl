# CdAndVinyl

Eine schlanke Desktop-Anwendung in C# (Windows Forms), mit der ich meine eigene CD- und Schallplattensammlung verwalte – ohne aufgeblähte Datenbanken oder unübersichtliche Tabellen.

## Aktuelle Funktionen
- **Medien erfassen:** Hinzufügen von Alben mit Titel, Interpret und Format (`CD` oder `Vinyl`).
- **Eingabevalidierung:** Abfangen von leeren Feldern, Texten über 50 Zeichen sowie ungültigen Medientypen inklusive direkter Rückmeldung auf der Oberfläche.
- **Live-Übersicht:** Anzeige der aktuellen Sammlung in einem `DataGridView`.
- **JSON-Serialisierung:** Strukturierte Aufbereitung der Sammlung im JSON-Format über `System.Text.Json`.

## Aufbau des Projekts
- `Form1.cs` – Steuert die Benutzeroberfläche, Hinweise bei Fehleingaben und die Aktualisierung der Tabellenansicht.
- `Logic.cs` – Beinhaltet die Validierungslogik, die Verwaltung der Sammlung sowie die JSON-Serialisierung.
- `Medium.cs` – Datenmodell für ein einzelnes Medium (`Title`, `Artist`, `Type`).

## Verwendete Technologien
- C# / .NET (Windows Forms)
- `System.Text.Json`

## Geplante Erweiterungen
Das Projekt wird laufend weiterentwickelt. Als Nächstes stehen an:
- Speichern und Laden der JSON-Daten in einer lokalen Datei, damit die Sammlung nach dem Schließen erhalten bleibt.
- Such- und Filterfunktionen sowie das Bearbeiten und Löschen bestehender Einträge.
- Anbindung an die Spotify API, um Albumdaten automatisch abzugleichen.
