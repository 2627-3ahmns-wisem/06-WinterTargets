# Frosty Targets – 3AHMNS

Unity-Version: **6000.3.24f1**. Projekt: Frosty Targets.

## Projekt öffnen
1. Unity Hub öffnen, **Add project from disk** wählen und diesen Ordner auswählen.
2. Unity **6000.3.24f1** verwenden und den ersten Paketimport abwarten.
3. Szene `Assets/MyGame/Scenes/ShootingScene.unity` öffnen, **Play** drücken.
4. `Assets/MyGame/Scripts/GameManager.cs` und `Target.cs` untersuchen.

## Hinweis bei `UnityEngine.UI` / `Text`-Fehlern
Das Paket **Unity UI (uGUI)** ist unter `Packages/manifest.json` als `com.unity.ugui` eingetragen. Falls trotzdem CS0234 oder CS0246 erscheint: `Window > Package Management > Package Manager` öffnen und unter **In Project** prüfen, ob Unity UI geladen ist. Im Paketmanager **Refresh/Resolve** ausführen; gegebenenfalls Unity schließen und den Ordner `Library` löschen, dann erneut öffnen. Nicht die `using UnityEngine.UI`-Zeile entfernen: sie wird für die vorhandene Punkteanzeige gebraucht.

## Unterricht
Das vorhandene Spawning, der Score und der Sieg bei zehn Treffern sind **Ausgangscode**. Schüler:innen erweitern diese Mechaniken anhand der GitHub-Issues. Der Erstimport ist eine Ausgangsversion; keine Aufgaben sind vorweg implementiert.

# E00

## Spielablauf
Nachdem das Spiel startet, spawnen jede Sekunde targets, welche bei Linksclick verschwinden. Oben in der Mitte befindet sich ein Text der den Score angibt. Hat der spieler 10 targets abgeschossen, erscheint ein "GEWONNEN" text und das Spiel ist vorbei.

## Methoden Aufgaben

### Start

Spawned jede Sekunde ein target

### Update

- Produziert einen Sound beim Schießen.
- Cancelled die target spawn Methode nachdem der Spieler gewonnen hat.

### Spawn

- Spawned ein target an einer random x (-365f, 365f) und y (-202f, 202f) position

### OnMouseDown

- Zerstört das target sobald es angeclickt wird

# P05

## Quellen

Hintergrund Bild: https://www.amazon.com/dp/B07VCYS5BB?lv=shuf&channelId=500&plpRedirect=mhFallback&th=1

Shooting-sfx: https://pixabay.com/sound-effects/film-special-effects-chunks-of-ice-shattering-ice-blocks-breaking-466220/