ИСПРАВЛЕННЫЙ ПАКЕТ MySolution + WPF MVVM

1. Открывать нужно именно MySolution.sln, который лежит в этой папке MySolution.
2. Проекты Presenter и PizzaWpf находятся рядом.
3. В PizzaWpf/PizzaWpf.csproj есть ссылка на ..\Presenter\Presenter.csproj.
4. ViewModel-классы физически находятся прямо в Presenter, но сохраняют пространство имён Presenter.ViewModels.
5. В ActionButton убрано сравнение интерфейсных значений через ==. Команда подключается/отключается без сравнений.
6. DAL, PizzaModel и PizzaLogic не переписывались.

После открытия решения в Visual Studio:
- Сборка -> Восстановить пакеты NuGet.
- В обозревателе решений проверить, что Presenter и PizzaWpf загружены без значка ошибки.
- Сначала отдельно собрать Presenter.
- Затем собрать PizzaWpf и всё решение.
- Запускать PizzaWpf.

Если Presenter не загружается, проверь, что рядом с PizzaWpf находится папка Presenter,
а внутри неё лежит Presenter.csproj.
