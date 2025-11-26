    using DataEntity;
    using DataEntity.Data;
    using DataEntity.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows;
    using System.Windows.Input;
    using System.Runtime.CompilerServices;
    using System.ComponentModel;

namespace DBC_SP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly InventarDbContext _db = new();

        public ObservableCollection<Notebook> Notebooky { get; } = new();
        public ObservableCollection<Objednavka> Objednavky { get; } = new();
        public ObservableCollection<Uzivatel> Uzivatele { get; } = new();

        private Notebook? _vybranyNotebook;
        public Notebook? VybranyNotebook
        {
            get => _vybranyNotebook;
            set { _vybranyNotebook = value; OnPropertyChanged(); }
        }

        private Uzivatel? _vybranyUzivatel;
        public Uzivatel? VybranyUzivatel
        {
            get => _vybranyUzivatel;
            set { _vybranyUzivatel = value; OnPropertyChanged(); }
        }

        private Objednavka? _vybranaObjednavka;
        public Objednavka? VybranaObjednavka
        {
            get => _vybranaObjednavka;
            set { _vybranaObjednavka = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand ReloadCommand { get; }
        public ICommand DeleteAllCommand { get; }

        public ICommand AddNotebookCommand { get; }
        public ICommand DeleteNotebookCommand { get; }

        public ICommand AddUzivatelCommand { get; }
        public ICommand DeleteUzivatelCommand { get; }

        public ICommand AddObjednavkaCommand { get; }
        public ICommand DeleteObjednavkaCommand { get; }

        public MainViewModel()
        {
            SaveCommand = new RelayCommand(SaveData);
            ReloadCommand = new RelayCommand(ReloadData);
            DeleteAllCommand = new RelayCommand(DeleteAllData);

            AddNotebookCommand = new RelayCommand(AddNotebook);
            DeleteNotebookCommand = new RelayCommand(DeleteNotebook);

            AddUzivatelCommand = new RelayCommand(AddUzivatel);
            DeleteUzivatelCommand = new RelayCommand(DeleteUzivatel);

            AddObjednavkaCommand = new RelayCommand(AddObjednavka);
            DeleteObjednavkaCommand = new RelayCommand(DeleteObjednavka);

            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
            {
                return;
            }

            NactiVse();
        }

        private void NactiVse()
        {
            Notebooky.Clear();
            Objednavky.Clear();
            Uzivatele.Clear();

            try
            {
                foreach (var item in _db.Notebooky.OrderBy(x => x.Model).ToList())
                    Notebooky.Add(item);

                foreach (var item in _db.Uzivatele.OrderBy(x => x.Prijmeni).ToList())
                    Uzivatele.Add(item);

                var objednavkyZDb = _db.Objednavky
                                       .Include(o => o.Uzivatel)
                                       .Include(o => o.Notebook)
                                       .OrderByDescending(x => x.DatumObjdenavky)
                                       .ToList();

                foreach (var item in objednavkyZDb)
                    Objednavky.Add(item);
            }
            catch (Exception)
            {
            }
        }

        // --- IMPLEMENTACE AKCÍ ---

        private void AddNotebook(object? parameter)
        {
            string[] vyrobci = { "Lenovo", "HP", "Dell", "Asus", "Acer", "Apple", "MSI" };
            string[] modely = { "ThinkPad", "Inspiron", "Latitude", "ZenBook", "Aspire", "MacBook", "Legion", "Pavilion", "EliteBook", "Yoga", "ProBook", "XPS" };
            int[] ramMoznosti = { 8, 16, 24, 32, 64 };
            int[] ulozisteMoznosti = { 256, 512, 1024, 2048 };

            var novy = new Notebook
            {
                IDNotebooku = Random.Shared.Next(100000, 1000000),
                Vyrobce = vyrobci[Random.Shared.Next(vyrobci.Length)],
                Model = modely[Random.Shared.Next(modely.Length)] + " G" + Random.Shared.Next(1, 10),
                CPU = "Intel Core i5", // Zjednodušeno
                RAM_GB = ramMoznosti[Random.Shared.Next(ramMoznosti.Length)],
                KapacitaUloziste_GB = ulozisteMoznosti[Random.Shared.Next(ulozisteMoznosti.Length)],
                Cena = Random.Shared.Next(10000, 50000),
                PocetKusuSkladem = Random.Shared.Next(0, 150),
                Detail = "Automaticky vygenerováno"
            };

            _db.Notebooky.Add(novy);
            Notebooky.Add(novy);
            VybranyNotebook = novy;
        }

        private void DeleteNotebook(object? parameter)
        {
            if (VybranyNotebook == null) return;

            if (MessageBox.Show($"Smazat notebook {VybranyNotebook.Model}?", "Smazat", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _db.Notebooky.Remove(VybranyNotebook);
                    Notebooky.Remove(VybranyNotebook);
                    VybranyNotebook = null;
                }
                catch (Exception)
                {
                    MessageBox.Show("Nelze smazat notebook, protože je součástí objednávky!", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // --- ZDE JE ZMĚNĚNÁ METODA PRO PŘIDÁNÍ UŽIVATELE PŘES FORMULÁŘ ---
        private void AddUzivatel(object? parameter)
        {
            // 1. Vytvoříme novou instanci uživatele (zatím prázdnou, ale s ID)
            var novyUzivatel = new Uzivatel
            {
                IDUzivatele = Random.Shared.Next(100000, 1000000), // Generujeme náhodné ID
                Jmeno = "",
                Prijmeni = "",
                Email = "@",
                Telefon = "",
                Adresa = ""
            };

            // 2. Vytvoříme okno formuláře
            var formular = new UzivatelWindow();

            // 3. Předáme data (nového uživatele) do okna
            formular.DataContext = novyUzivatel;

            // 4. Zobrazíme okno jako modální dialog a čekáme na výsledek
            bool? vysledek = formular.ShowDialog();

            // 5. Pokud uživatel klikl na "Hotovo" (vrátilo se true)
            if (vysledek == true)
            {
                // Rychlá kontrola, zda uživatel něco vyplnil
                if (string.IsNullOrWhiteSpace(novyUzivatel.Jmeno) || string.IsNullOrWhiteSpace(novyUzivatel.Prijmeni))
                {
                    MessageBox.Show("Jméno a příjmení musí být vyplněno! Záznam nebyl přidán.", "Chyba", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Přidáme do databáze a do seznamu
                _db.Uzivatele.Add(novyUzivatel);
                Uzivatele.Add(novyUzivatel);

                // Vybereme ho v tabulce
                VybranyUzivatel = novyUzivatel;
            }
        }

        private void DeleteUzivatel(object? parameter)
        {
            if (VybranyUzivatel == null) return;

            if (MessageBox.Show($"Smazat uživatele {VybranyUzivatel.Jmeno} {VybranyUzivatel.Prijmeni}?",
                "Smazat", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _db.Uzivatele.Remove(VybranyUzivatel);
                    Uzivatele.Remove(VybranyUzivatel);
                    VybranyUzivatel = null;
                }
                catch (Exception)
                {
                    MessageBox.Show("Nelze smazat uživatele, protože má existující objednávky!", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddObjednavka(object? parameter)
        {
            var user = Uzivatele.FirstOrDefault();
            var notebook = Notebooky.FirstOrDefault();

            if (user == null || notebook == null)
            {
                MessageBox.Show("Pro vytvoření objednávky musí existovat alespoň jeden uživatel a notebook.", "Info");
                return;
            }

            var novy = new Objednavka
            {
                IDObjednavky = Random.Shared.Next(100000, 1000000),
                DatumObjdenavky = DateTime.Now,
                CenaBezDPH = notebook.Cena,
                CenaSDPH = notebook.Cena * 1.21m,
                ICO = "AUTO-GEN",
                Uzivatel = user,
                Notebook = notebook
            };

            _db.Objednavky.Add(novy);
            Objednavky.Add(novy);
            VybranaObjednavka = novy;
        }

        private void DeleteObjednavka(object? parameter)
        {
            if (VybranaObjednavka == null) return;

            if (MessageBox.Show($"Smazat objednávku z data {VybranaObjednavka.DatumObjdenavky}?", "Smazat", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _db.Objednavky.Remove(VybranaObjednavka);
                Objednavky.Remove(VybranaObjednavka);
                VybranaObjednavka = null;
            }
        }

        private void SaveData(object? parameter)
        {
            try
            {
                _db.SaveChanges();
                MessageBox.Show("Všechna data byla úspěšně uložena.", "Úspěch");
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Chyba při ukládání:\n{msg}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReloadData(object? parameter)
        {
            foreach (var entry in _db.ChangeTracker.Entries().ToList())
                entry.Reload();
            NactiVse();
        }

        private void DeleteAllData(object? parameter)
        {
            if (MessageBox.Show("OPRAVDU SMAZAT VŠECHNA DATA?\nTato akce je nevratná!", "Kritické varování",
                MessageBoxButton.YesNo, MessageBoxImage.Stop) == MessageBoxResult.Yes)
            {
                try
                {
                    _db.ChangeTracker.Clear();

                    var vsechnyObjednavky = _db.Objednavky.ToList();
                    _db.Objednavky.RemoveRange(vsechnyObjednavky);
                    _db.SaveChanges();

                    var vsichniUzivatele = _db.Uzivatele.ToList();
                    _db.Uzivatele.RemoveRange(vsichniUzivatele);

                    var vsechnyNotebooky = _db.Notebooky.ToList();
                    _db.Notebooky.RemoveRange(vsechnyNotebooky);

                    _db.SaveChanges();

                    Objednavky.Clear();
                    Uzivatele.Clear();
                    Notebooky.Clear();

                    MessageBox.Show("Databáze byla kompletně vymazána.", "Hotovo");
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show($"Chyba při mazání:\n{msg}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}