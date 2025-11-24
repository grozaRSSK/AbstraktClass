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
using Classu;

namespace AbstraktClass
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private Port port;
        private int selectedIndex = -1;
        public MainWindow()
        {
            InitializeComponent();
            port = new Port();
            UpdateListBox();
        }

            private void Add_Click(object sender, RoutedEventArgs e) // Добавление судна
            {
                if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(FlagTextBox.Text) || string.IsNullOrWhiteSpace(IMOTextBox.Text))
                {
                    MessageBox.Show(" Карамба! Заполните все поля!");
                    return;
                }

                if (ShipType.SelectedIndex == -1)
                {
                    MessageBox.Show(" Черт возьми! Выберите тип судна!");
                    return;
                }

                Ship newShip = CreateShipByType();
                if (newShip != null)
                {
                    newShip.ChangeProperties(NameTextBox.Text, FlagTextBox.Text, IMOTextBox.Text);
                    port.AddShip(newShip);
                    UpdateListBox();
                    ClearFields();
                }
            }

        private void Resize_Click(object sender, RoutedEventArgs e) // Изменение судна
        {
            if (selectedIndex == -1)
            {
                MessageBox.Show(" Разрази меня гром! Выберите судно для изменения!");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(FlagTextBox.Text) || string.IsNullOrWhiteSpace(IMOTextBox.Text))
            {
                MessageBox.Show(" Карамба! Заполните все поля!");
                return;
            }

            if (ShipType.SelectedIndex == -1)
            {
                MessageBox.Show(" Тысяча чертей! Выберите тип судна!");
                return;
            }

            Ship newShip = CreateShipByType();
            if (newShip != null)
            {
                port.ChangeShip(selectedIndex, NameTextBox.Text, FlagTextBox.Text, IMOTextBox.Text); 
                UpdateListBox();
                ClearFields();
                selectedIndex = -1;
            }
        }

            private void Delete_Click(object sender, RoutedEventArgs e) // Удаление судна
            {
                if (selectedIndex == -1)
                {
                    MessageBox.Show(" Тысяча чертей! Выберите судно для удаления!");
                    return;
                }

                port.RemoveShip(selectedIndex);
                UpdateListBox();
                ClearFields();
                selectedIndex = -1;
            }

            private void Exit_Click(object sender, RoutedEventArgs e) // Выход
            {
                this.Close();
            }

            private void About_Click(object sender, RoutedEventArgs e) // О программе
            {
                MessageBox.Show("\"Выполнил Громов Андрей Васильевич, Вариант - 6 Работа с абстрактными классами, Реализовать расчет задачи: " +
                    "Создать класс, содержащий коллекцию объектов < Порт > " +
                    "Создать базовый абстрактный класс < Судно > " +
                    "Создать производные классы: корабль -> пароход -> катер. ");
            }

            private void Sudno_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) // Выбор судна в списке
            {
                selectedIndex = Sudno.SelectedIndex;
                if (selectedIndex != -1)
                {
                    Ship selectedShip = port.GetShip(selectedIndex);
                    if (selectedShip != null)
                    {
                        NameTextBox.Text = selectedShip.Name;
                        FlagTextBox.Text = selectedShip.Flag;
                        IMOTextBox.Text = selectedShip.IMO;

                        if (selectedShip is Warship)
                            ShipType.SelectedIndex = 0;
                        else if (selectedShip is Steamship)
                            ShipType.SelectedIndex = 1;
                        else if (selectedShip is Boat)
                            ShipType.SelectedIndex = 2;
                    }
                }
            }

            // Вспомогательные методы
            private Ship CreateShipByType() // Создание нового коробля
            {
                switch (ShipType.Text)
                {
                    case "Корабль": return new Warship();
                    case "Пароход": return new Steamship();
                    case "Катер": return new Boat();
                    default: return null;
                }
            }

            private void UpdateListBox() // Обновление списка короблей
            {
                Sudno.Items.Clear();
                var shipsInfo = port.GetAllShipsInfo();
                for (int i = 0; i < shipsInfo.Count; i++)
                {
                    Sudno.Items.Add(shipsInfo[i]);
                }
            }

            private void ClearFields() // очистки 
            {
                NameTextBox.Text = "";
                FlagTextBox.Text = "";
                IMOTextBox.Text = "";
                ShipType.SelectedIndex = -1;
            }

        private void NameTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e) // Ввод только букв и '-'
        {
            e.Handled = !e.Text.All(c => char.IsLetter(c) || c == ' ' || c == '-');
        }

        private void FlagTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e) // Ввод только букв
        {
            e.Handled = !e.Text.All(char.IsLetter);
        }

        private void IMOTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e) // Ввод только цифр 
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }
    }
}