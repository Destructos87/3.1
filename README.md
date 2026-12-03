Opis: 

Aplikacja odmierza czas pracy i przerwy. Domyślnie ustawia 25 minut pracy i 5 minut przerwy, ale długości można zmienić w oknie. Po zakończeniu pracy automatycznie rozpoczyna się przerwa. Aplikacja wyświetla pozostały czas oraz liczbę ukończonych sesji pracy. Przyciski pozwalają wstrzymać lub wznowić odliczanie oraz zresetować minutnik.



Uruchomienie:

Wymagany jest .NET 10 SDK. W terminalu, uruchomienie za pomocą dotnet run 



Pomiar z lekcji:



Wiadomość dla ai: "Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących."



Polski tekst: 163 tokeny, 462 characterów



Angielski tekst: 118 tokens, 566 characters

Data: 3.12.2026

Nazwa narzędzia: gpt-4 / gpt-3.5-turbo / text-embedding-ada-002



Próby długości:

Przy wpisaniu 25,5: Program odbiera długość jako 25godzin i 30min

Przy wpisaniu 25.5: Program nie przyjmuje .5 i po prostu wyświetla 25godzin

