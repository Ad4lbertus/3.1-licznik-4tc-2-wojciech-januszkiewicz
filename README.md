# Minutnik (Zadanie 3.1)

Aplikacja minutnika (praca / przerwa) napisana w Avalonia UI (.NET 10), spełniająca siedem zasad z lekcji:
- czas pracy `25` min i przerwy `5` min z możliwością zmiany w oknie,
- jeden przycisk `Start` / `Pauza` i drugi `Reset`,
- widoczny licznik skończonych cykli,
- automatyczny start przerwy po zakończeniu pracy,
- czas wyświetlany w formacie `mm:ss`,
- interfejs po polsku, nazwy w kodzie po angielsku,
- brak dodatkowych bibliotek (cała logika w `minutnik/MainWindow.axaml.cs`, zegar `DispatcherTimer`).

## Uruchomienie

```powershell
dotnet run --project minutnik/minutnik.csproj
```

---

## Liczby z lekcji

- **Data pomiaru:** 2026-12-01
- **Narzędzie:** Antigravity IDE (model: Gemini 4 Hydrogen)

| Pomiar | Wartość | Źródło / uwagi |
| --- | --- | --- |
| Liczba tokenów pierwszej wiadomości (PL) | *do uzupełnienia* | Zmierz w [Tokenizer Playground](https://huggingface.co/spaces/Xenova/the-tokenizer-playground) |
| Liczba tokenów pierwszej wiadomości (EN) | *do uzupełnienia* | Zmierz w [Tokenizer Playground](https://huggingface.co/spaces/Xenova/the-tokenizer-playground) |
| Okno kontekstu modelu | *brak liczby / do uzupełnienia* | Uzupełnij linkiem do dokumentacji modelu lub zostaw informację o braku publicznej liczby |
| Maksymalna długość odpowiedzi modelu | *brak liczby / do uzupełnienia* | Uzupełnij linkiem do dokumentacji modelu lub zostaw informację o braku publicznej liczby |

---

## Próba wpisania `25,5` i `25.5` w pole długości

W `MainWindow.axaml.cs` wartości pól długości są parsowane metodą `int.TryParse(input.Text, out int minutes)` w `GetDurationMinutes`:

- **Wpisanie `25,5`:** pole tekstowe przyjmuje wpisany tekst, ale `int.TryParse` zwraca `false` (przecinek nie jest częścią liczby całkowitej), więc aplikacja nie zgłasza błędu i używa wartości domyślnej (`25` min dla pracy / `5` min dla przerwy; licznik pokazuje `25:00` w fazie pracy).
- **Wpisanie `25.5`:** pole tekstowe przyjmuje wpisany tekst, ale `int.TryParse` również zwraca `false` (kropka nie jest częścią liczby całkowitej), więc aplikacja także używa wartości domyślnej (`25` min dla pracy / `5` min dla przerwy; licznik pokazuje `25:00` w fazie pracy).
