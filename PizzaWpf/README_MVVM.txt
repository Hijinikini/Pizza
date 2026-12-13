PizzaWpf — MVVM / ViewModel First

Старт: App.OnStartup -> ViewManager.Start -> ViewModelManager.Start -> создание PizzaListViewModel -> Initialize -> Ready -> ViewManager.ShowView -> MainWindow(DataContext = ViewModel).

Классы ViewModel, их наследники, ViewModelManager и RelayCommand расположены непосредственно в корне проекта Presenter, без вложенной папки ViewModels. ViewModelManager создаёт и отслеживает ViewModel. ViewManager выбирает конкретное окно по типу ViewModel и хранит соответствия Dictionary<ViewModel, View>. ViewModel не содержит ссылок на окна.

Кнопки используют IUiCommand без параметров. ActionButton хранит типизированную ссылку на IUiCommand. ViewManager назначает команды типизированным полям кнопок соответствующего окна; CodeBehind окон содержит только InitializeComponent и не содержит обработчиков событий или бизнес-логики.

ViewModel получает бизнес-операции через ILogic. Результаты чтения преобразуются DtoMapper в DTO. Коллекции представления — BindingList<PizzaDto> и BindingList<DiscountDto>.
