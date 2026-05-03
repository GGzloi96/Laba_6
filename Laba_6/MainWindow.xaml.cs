using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laba_6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Apartment> apartments;
        private ObservableCollection<Room> rooms;

        public MainWindow()
        {
            InitializeComponent();
            InitializeDataGrids();

        }
        private void InitializeDataGrids()
        {
            apartments = new ObservableCollection<Apartment>();
            rooms = new ObservableCollection<Room>();
            LoadData();
            DgApartments.ItemsSource = apartments;
            DgRooms.ItemsSource = rooms;


        }

        private async Task LoadData()
        {
            try
            {
                // Загрузка квартир 

                var _apartments = await DatabaseManager.GetAllApartments();
                apartments.Clear();
                foreach (var item in _apartments)
                {
                    item.OnApartChanged += UpdateApartInDB;
                    apartments.Add(item);
                }

                var _rooms = await DatabaseManager.GetAllRooms();
                rooms.Clear();
                foreach (var item in _rooms)
                {
                    item.OnRoomChanged += UpdateRoomInDB;
                    rooms.Add(item);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void UpdateApartInDB(Apartment apart)
        {
            DatabaseManager.UpdateApartments(apart);
        }
        void UpdateRoomInDB(Room room)
        {
            DatabaseManager.UpdateRoom(room);
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            Apartment r = new Apartment();

            r.OnApartChanged += UpdateApartInDB;
            //Выполним код для вставки нашего объекта в базу данных.
            DatabaseManager.AddApart(r);

            //Добавим объект в список.
            apartments.Add(r);

        }

        private void AddRoomInDB(object sender, RoutedEventArgs e)
        {
            Room r = new Room("Новая комната")
            {
                ApartId = apartments.Last().Id //Для комнаты назначим айди последней добавленной квартиры
            };

            r.OnRoomChanged += UpdateRoomInDB;
            //Выполним код для вставки нашего объекта в базу данных.
            DatabaseManager.AddRoom(r);

            //Добавим объект в список.
            rooms.Add(r);
        }

        private async void DeleateApartmentInDB(object sender, RoutedEventArgs e)
        {
            var selected = DgApartments.SelectedItem as Apartment;
            if (selected == null)
            {
                MessageBox.Show("Выберите квартиру для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить квартиру №{selected.Number} и все её комнаты?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                await DatabaseManager.DeleteApartment(selected.Id);
                apartments.Remove(selected);

                // Обновляем список комнат
                await LoadData();

            }
        }

        private async void DeleateRoomInDB(object sender, RoutedEventArgs e)
        {
            var selected = DgRooms.SelectedItem as Room;
            if (selected == null)
            {
                MessageBox.Show("Выберите комнату для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить комнату '{selected.Name}'?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                await DatabaseManager.DeleteRoom(selected.Id);
                rooms.Remove(selected);

            }
        }
    }
    
}