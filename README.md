# 3D Roguelike Dungeon Arena

Top-down 3D roguelike arena / dungeon crawler w Unity. Gracz czyści kolejne pokoje, wybiera ulepszenia, walczy z falami przeciwnikow i docelowo dochodzi do bossa.

Stworzone przez: [mily6](https://github.com/mily6)

## Plan realizacji

1. Fundament gracza: ruch WASD po plaszczyznie 3D, obracanie w strone kursora, dash, kamera top-down.
2. Prototyp areny: jedna testowa scena, granice pokoju, spawn pointy, proste drzwi/wyjscie po wyczyszczeniu walki.
3. System walki: HP, obrazenia, cooldown ataku, hitbox melee albo podstawowy projectile weapon.
4. Przeciwnicy MVP: melee, ranged i tank, kazdy jako prosty state machine: idle/chase/attack/dead.
5. Fale i kontroler pokoju: start walki po wejsciu, liczenie zywych przeciwnikow, nagroda po pokoju.
6. Upgrade'y: ScriptableObjects z nazwa, opisem i efektem na statystyki gracza, wybor 1 z 3 po pokoju.
7. Dungeon: prefabrykaty pokojow, losowy uklad, laczenie drzwiami, boss co kilka pokojow.
8. UI i przebieg runu: pasek HP, licznik pokoju, menu pauzy, ekran smierci, restart, ekran zwyciestwa.
9. Progres i zapis: najlepszy wynik, liczba oczyszczonych pokojow, proste dane JSON albo PlayerPrefs.
10. Polish: animacje, VFX, SFX, balans, build Windows/WebGL, trailer i finalne README pod CV.

## Zaimplementowane kroki

- `PlayerStats` - bazowe statystyki gracza potrzebne do ruchu i przyszlych upgrade'ow.
- `PlayerMovement` - ruch WASD po osi XZ, obracanie do kursora i dash pod `Space`.
- `TopDownCameraFollow` - kamera podazajaca za graczem z offsetem top-down.
- `PrototypeSceneBuilder` - narzedzie edytora tworzace testowa scene areny z graczem, kamera i spawn pointami.
- `Health` - wspolny komponent HP dla gracza, przeciwnikow, bossow i obiektow treningowych.
- `DamageInfo` / `IDamageable` - prosty kontrakt przyjmowania obrazen.
- `MeleeWeapon` - atak obszarowy przed postacia z obrazeniami i knockbackiem.
- `PlayerCombat` - atak lewym przyciskiem myszy z cooldownem opartym o `PlayerStats`.
- `EnemyStats` - konfiguracja statystyk przeciwnikow: HP, ruch, zasieg, damage i cooldown ataku.
- `EnemyAI` - prosta state machine przeciwnikow: `Idle`, `Chase`, `Retreat`, `Attack`.
- `Projectile` - pocisk uzywany przez ranged enemy.
- `EnemyFactory` - runtime factory tworzace przeciwnikow na potrzeby fal i przyszlej generacji pokojow.
- `EnemyWave` / `EnemyWaveEntry` - definicje fal przeciwnikow.
- `RoomController` - kontroler pokoju: start encountera, spawn fal, liczenie zywych przeciwnikow i stan `Cleared`.
- `UpgradeData` - ScriptableObject opisujacy pojedyncze ulepszenie.
- `UpgradeManager` - losuje 3 upgrade'y i aplikuje wybrany efekt na statystyki gracza.
- `UpgradeSelectionUI` - prosty ekran wyboru nagrody po wyczyszczeniu pokoju.
- `GameHud` - prosty HUD pokazujacy HP, fale, stan pokoju, liczbe zywych przeciwnikow i komunikaty.
- `RunManager` - zarzadza koncem runu po smierci gracza i restartem sceny.
- `GameOverScreenUI` - ekran smierci z restartem przyciskiem albo klawiszem `R`.
- `RunProgress` - licznik oczyszczonych pokojow i zapis najlepszego wyniku przez `PlayerPrefs`.
- `VictoryScreenUI` - ekran zwyciestwa po zakonczeniu prototypowego runu.

## Podpiecie w Unity

1. Otworz ten katalog w Unity Hub jako istniejacy projekt. Unity moze zaktualizowac `ProjectVersion.txt` do Twojej zainstalowanej wersji.
2. Po pierwszym otwarciu Unity wygeneruje katalogi cache, pliki `.meta` i brakujace ustawienia projektu.
3. Poczekaj, az Unity zakonczy import i w `Console` nie bedzie bledow kompilacji.
4. W Unity wybierz `Tools > Roguelike Arena > Create Prototype Scene`.
5. Otworzona scena zapisze sie jako `Assets/Scenes/ArenaPrototype.unity`.
6. Kliknij `Play` i przetestuj ruch: `WASD`, obracanie myszka, dash pod `Space`.
7. Podejdz do czerwonych dummy i klikaj lewym przyciskiem myszy, zeby testowac atak melee.
8. Trafienia dummy beda widoczne w `Console`; dummy znika po spadku HP do zera.
9. Po starcie sceny `RoomController` automatycznie zacznie pierwsza fale przeciwnikow.
10. Po wyczyszczeniu jednej fali kolejna pojawi sie po krotkim opoznieniu.
11. Po wyczyszczeniu wszystkich fal pojawi sie zlota nagroda `Room Clear Reward`.
12. Postep fal i stany pokoju sa wypisywane w `Console`.
13. Po wyczyszczeniu pokoju gra zatrzyma sie i pojawi sie wybor 1 z 3 upgrade'ow.
14. Domyslne assety upgrade'ow sa tworzone w `Assets/Upgrades` przez `PrototypeSceneBuilder`.
15. W lewym gornym rogu widoczny jest HUD z HP, fala, stanem pokoju i liczba przeciwnikow.
16. Po spadku HP gracza do zera pojawi sie ekran `Run Failed`; kliknij `Restart Run` albo nacisnij `R`.
17. `PrototypeSceneBuilder` dodaje `ArenaPrototype.unity` do Build Settings, zeby restart sceny dzialal w Play Mode.
18. Po wybraniu upgrade'u po ostatniej fali pojawi sie ekran `Run Complete` z wynikiem i najlepszym runem.
19. Najlepszy wynik jest zapisywany w `PlayerPrefs` pod kluczem `BestRoomsCleared`.
