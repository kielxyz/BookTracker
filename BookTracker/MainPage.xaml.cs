using Microsoft.EntityFrameworkCore;
using BookTracker.Data;
using BookTracker.Models;
using System;
using System.Linq;

namespace BookTracker
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            //LoadData();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadData(); // ma ty byc bo inaczej nie działa
        }

        private async void LoadData()
        {
            try
            {
                using (var db = new BookTracker.Data.BookTrackerContext())
                {
                    // pobieranie list danych z bazy
                    var listaKsiazek = db.Ksiazki.OrderByDescending(k => k.Id).ToList();
                    var listaWypozyczeń = db.Wypozyczenia.ToList();

                    // przypisanie danych
                    BooksCollectionView.ItemsSource = listaKsiazek;
                    PckKsiazki.ItemsSource = listaKsiazek.Where(k => k.CzyDostepna).ToList();

                    // zliczenie danych na statystyki
                    int wszystkie = listaKsiazek.Count;
                    int dostepne = listaKsiazek.Count(k => k.CzyDostepna);
                    int wypozyczone = listaKsiazek.Count(k => !k.CzyDostepna);
                    int lacznie = listaWypozyczeń.Count;
                    int przeterminowane = listaWypozyczeń.Count(w => w.DataZwrotu == null && w.PlanowanyZwrot < DateTime.Now);

                    // przypisz statystyki
                    LblWszystkie.Text = wszystkie.ToString();
                    LblDostepne.Text = dostepne.ToString();
                    LblWypozyczone.Text = wypozyczone.ToString();
                    LblLacznie.Text = lacznie.ToString();
                    LblPrzeterminowane.Text = przeterminowane.ToString();
                }
            }
            catch (Exception ex)
            {
                // wyłapanie błędów
                string komunikatBledu = $"Nie można połączyć się z LocalDB.\n\nPowód podstawowy: {ex.Message}";

                if (ex.InnerException != null)
                {
                    komunikatBledu += $"\n\nSzczegóły techniczne: {ex.InnerException.Message}";
                }

                // wyświetlanie okna z błędem w MAUI
                await DisplayAlert("Błąd bazy danych (SQL)", komunikatBledu, "OK");
            }
        }

        // rejestracja wypożyczenia
        private void OnRentBookClicked(object sender, EventArgs e)
        {
            var wybranaKsiazka = PckKsiazki.SelectedItem as Ksiazka;

            if (wybranaKsiazka == null)
            {
                DisplayAlert("Błąd", "Wybierz książkę z listy!", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EntImie.Text) || string.IsNullOrWhiteSpace(EntNazwisko.Text))
            {
                DisplayAlert("Błąd", "Wprowadź imię i nazwisko czytelnika!", "OK");
                return;
            }

            using (var db = new BookTrackerContext())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // towrzenie wpisu wypożyczenia
                        var wypozyczenie = new Wypozyczenie
                        {
                            KsiazkaId = wybranaKsiazka.Id,
                            ImieCzytelnika = EntImie.Text.Trim(),
                            NazwiskoCzytelnika = EntNazwisko.Text.Trim(),
                            DataWypozyczenia = (DateTime)DpDataWypozyczenia.Date,
                            PlanowanyZwrot = (DateTime)DpPlanowanyZwrot.Date,
                            DataZwrotu = null
                        };

                        db.Wypozyczenia.Add(wypozyczenie);

                        // aktualizacja statusu książki
                        var ksiazka = db.Ksiazki.FirstOrDefault(k => k.Id == wybranaKsiazka.Id);
                        if (ksiazka != null)
                        {
                            ksiazka.CzyDostepna = false;
                        }

                        db.SaveChanges();
                        transaction.Commit();

                        DisplayAlert("Sukces", "Wypożyczenie zostało zapisane w bazie.", "OK");

                        EntImie.Text = string.Empty;
                        EntNazwisko.Text = string.Empty;

                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        DisplayAlert("Błąd SQL", $"Transakcja odrzucona: {ex.Message}", "OK");
                    }
                }
            }
        }

        //  zwroty książek
        private void OnReturnBookClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null || button.CommandParameter == null) return;

            int ksiazkaId = (int)button.CommandParameter;

            using (var db = new BookTrackerContext())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // znajdź czy jest data zwrotu (nie ma = nie oddane)
                        var wypozyczenie = db.Wypozyczenia
                            .FirstOrDefault(w => w.KsiazkaId == ksiazkaId && w.DataZwrotu == null);

                        if (wypozyczenie != null)
                        {
                            wypozyczenie.DataZwrotu = DateTime.Now;
                        }

                        // zmień status książki
                        var ksiazka = db.Ksiazki.FirstOrDefault(k => k.Id == ksiazkaId);
                        if (ksiazka != null)
                        {
                            ksiazka.CzyDostepna = true;
                        }

                        db.SaveChanges();
                        transaction.Commit();

                        DisplayAlert("Sukces", "Książka została zwrócona pomyślnie.", "OK");
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        DisplayAlert("Błąd", $"Nie udało się dokonać zwrotu: {ex.Message}", "OK");
                    }
                }
            }
        }

        // dodawanie nowej książki
        private void OnAddBookClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntTytul.Text) || string.IsNullOrWhiteSpace(EntAutor.Text))
            {
                DisplayAlert("Wymagane pola", "Tytuł i Autor są polami obowiązkowymi.", "OK");
                return;
            }

            if (!int.TryParse(EntRok.Text, out int rok))
            {
                DisplayAlert("Błąd danych", "Podaj poprawny rok wydania.", "OK");
                return;
            }

            try
            {
                using (var db = new BookTrackerContext())
                {
                    var nowaKsiazka = new Ksiazka
                    {
                        Tytul = EntTytul.Text.Trim(),
                        Autor = EntAutor.Text.Trim(),
                        RokWydania = rok,
                        ISBN = string.IsNullOrWhiteSpace(EntISBN.Text) ? null : EntISBN.Text.Trim(),
                        CzyDostepna = true,
                        DataDodania = DateTime.Now
                    };

                    db.Ksiazki.Add(nowaKsiazka);
                    db.SaveChanges();

                    DisplayAlert("Katalog zaktualizowany", $"Dodano: \"{nowaKsiazka.Tytul}\"", "OK");

                    // czyszczenie pól formularza
                    EntTytul.Text = string.Empty;
                    EntAutor.Text = string.Empty;
                    EntRok.Text = string.Empty;
                    EntISBN.Text = string.Empty;

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Błąd zapisu", ex.Message, "OK");
            }
        }
    }
}