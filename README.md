# StickyFlow

Desktopová aplikace pro Windows (.NET 8, C#, WPF) ve stylu tabule s lístečky, které lze vytáhnout ven na plochu jako samostatná okna.

## Použité knihovny třetích stran
- **WPF-UI (`Wpf.Ui`)** – moderní WPF ovládací prvky
- **Newtonsoft.Json** – ukládání a načítání lístečků do `%AppData%\StickyFlow\notes.json`

## Hlavní funkce
- Správa lístečků na hlavní tabuli (přidání, mazání, změna barvy, úpravy názvu)
- To-do seznam s odškrtáváním, přidáváním a mazáním úkolů
- Vytažení lístečku na plochu (tlačítkem `↗` nebo přetažením mimo hranice tabule) a vrácení zpět (`↩`)
- Připnutí samostatného lístečku navždy navrch (`Topmost`) s vizuálním zvýrazněním špendlíku
- Automatické ukládání stavu, úkolů i pozic oken do JSONu

## Sestavení a spuštění
```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o publish
.\publish\StickyFlow.exe
```

## Ukázkové video
- Neveřejný odkaz na Youtube: https://youtu.be/TcFe-_2Sqts
