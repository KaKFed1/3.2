# 3.2 – Notatnik i cztery rundy próśb

Aplikacja: Avalonia / .NET 8. Uruchomienie: `dotnet run`.
Notatki: `%APPDATA%/Notatnik/notatki.json` (UTF-8, najnowsza na górze, zapis przez plik tymczasowy).

## Rundy
Kopie próśb i wyników: `rundy/runda-1.md` … `runda-4.md`, `runda-5.md` (prośba poprawiona przez model).

## Powtórka
Powtórzona runda: **runda-X** (uzupełnij numer), wynik w `rundy/runda-X-powtorka.md`.

Co się różni: TODO (wpisz własnymi słowami po porównaniu obu plików).

Jedno zdanie: TODO — ile z różnicy między rundami 1–4 mogło wziąć się z tego samego zjawiska
(model daje różne odpowiedzi na tę samą prośbę, więc część różnic między rundami to losowość, a nie skutek zmiany prośby).

## Rada ze strony producenta modelu
- Strona: TODO (link do oficjalnej strony z zaleceniami dot. promptów, np. dokumentacja Anthropic / OpenAI)
- Data odczytania: TODO
- Rada (inna niż z lekcji): TODO
- Co zrobiła z moim notatnikiem: TODO (jedno zdanie)

## Obsługa błędu (blok „Własną ręką”)
`NoteStore.Load` łapie uszkodzony plik, robi kopię `.bak` i pokazuje komunikat;
`NoteStore.Save` przy błędzie wycofuje notatkę z listy i pokazuje komunikat zamiast fałszywego „Zapisano”.
