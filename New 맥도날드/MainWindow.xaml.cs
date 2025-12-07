using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace 맥도날드
{
    public class MenuItem
    {
        public string id { get; set; }
        public string category { get; set; }      // burgers.json엔 없어서 null이어도 괜찮음
        public string rawText { get; set; }       // 없는 파일에서는 null
        public string name_ko { get; set; }
        public string name_en { get; set; }
        public string? kcal { get; set; }         // 문자열 + null 허용
        public int price { get; set; }
        public string url { get; set; }
        public string imageUrl { get; set; }
    }

    public partial class MainWindow : Window
    {
        public ObservableCollection<MenuItem> Burgers { get; set; }
        public ObservableCollection<MenuItem> Cafes { get; set; }
        public ObservableCollection<MenuItem> Snacks { get; set; }

        public ObservableCollection<MenuItem> Cart { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Burgers = new ObservableCollection<MenuItem>();
            Cafes = new ObservableCollection<MenuItem>();
            Snacks = new ObservableCollection<MenuItem>();
            Cart = new ObservableCollection<MenuItem>();

            DataContext = this;

            
            SplashGrid.Visibility = Visibility.Visible;
            MainGrid.Visibility = Visibility.Collapsed;

            LoadMenus();
            UpdateTotalPrice();
        }

        private void LoadMenus()
        {
            try
            {
                // 실행 파일 폴더 기준
                string basePath = AppDomain.CurrentDomain.BaseDirectory;

                string burgersPath = System.IO.Path.Combine(basePath, "mc-burgers.json");
                string cafePath = System.IO.Path.Combine(basePath, "cafe.json");
                string snacksPath = System.IO.Path.Combine(basePath, "snacks.json");

                if (File.Exists(burgersPath))
                {
                    string json = File.ReadAllText(burgersPath);
                    var list = JsonSerializer.Deserialize<List<MenuItem>>(json);
                    if (list != null)
                        foreach (var item in list)
                            Burgers.Add(item);
                }

                if (File.Exists(cafePath))
                {
                    string json = File.ReadAllText(cafePath);
                    var list = JsonSerializer.Deserialize<List<MenuItem>>(json);
                    if (list != null)
                        foreach (var item in list)
                            Cafes.Add(item);
                }

                if (File.Exists(snacksPath))
                {
                    string json = File.ReadAllText(snacksPath);
                    var list = JsonSerializer.Deserialize<List<MenuItem>>(json);
                    if (list != null)
                        foreach (var item in list)
                            Snacks.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("메뉴 로드 중 오류: " + ex.Message);
            }
        }

        // ✅ 시작 화면의 [주문하기] 버튼 클릭
        private void StartOrderButton_Click(object sender, RoutedEventArgs e)
        {
            // 시작 화면 숨기고 메인 UI 보여주기
            SplashGrid.Visibility = Visibility.Collapsed;
            MainGrid.Visibility = Visibility.Visible;
        }

        // [담기] 버튼 클릭
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is MenuItem item)
            {
                Cart.Add(item);
                UpdateTotalPrice();
            }
        }

        // 총 금액 계산
        private void UpdateTotalPrice()
        {
            int total = Cart.Sum(i => i.price);
            TotalPriceTextBlock.Text = $"{total:N0} 원";
        }

        // [주문하기] 버튼 클릭 (장바구니 주문)
        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.Count == 0)
            {
                MessageBox.Show("장바구니가 비어 있습니다.");
                return;
            }

            int total = Cart.Sum(i => i.price);

            MessageBox.Show($"주문이 완료되었습니다!\n총 금액: {total:N0} 원");

            Cart.Clear();
            UpdateTotalPrice();
        }
    }
}
