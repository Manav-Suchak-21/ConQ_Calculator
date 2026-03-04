using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GamaConn_Calculator
{
    /// <summary>
    /// Interaction logic for Calc_Button.xaml
    /// </summary>
    public partial class Calc_Button : UserControl
    {
        private SolidColorBrush Brush = new SolidColorBrush(Colors.Silver);
        public Calc_Button()
        {
            InitializeComponent();
        }
        public SolidColorBrush Button_Back_Color
        {
            get { return (SolidColorBrush)Button_Back.Background; }
            set { Button_Back.Background = value; }
        }
        public string Button_Text
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        public static readonly DependencyProperty ButtonTextProperty = DependencyProperty.Register(nameof(Button_Text), typeof(string), typeof(Calc_Button), new PropertyMetadata(string.Empty));
        public FontFamily Font
        {
            get { return (FontFamily)GetValue(FamilyProperty); }
            set { SetValue(FamilyProperty, value); }
        }
        public static readonly DependencyProperty FamilyProperty = DependencyProperty.Register(nameof(Font), typeof(FontFamily), typeof(Calc_Button), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontWeight Weight
        {
            get { return (FontWeight)GetValue(WeightProperty); }
            set { SetValue(WeightProperty, value); }
        }
        public static readonly DependencyProperty WeightProperty = DependencyProperty.Register(nameof(Weight), typeof(FontWeight), typeof(Calc_Button), new PropertyMetadata(FontWeights.Bold));

        public double Font_Size
        {
            get { return(double)GetValue(SizeProperty); }
            set { SetValue(SizeProperty, value); }
        }

        public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(nameof(Font_Size), typeof(double), typeof(Calc_Button), new PropertyMetadata(24.0));

        public Thickness Button_Padding
        {
            get { return (Thickness)GetValue(Button_PaddingProperty); }
            set { SetValue(Button_PaddingProperty, value); }
        }

        public static readonly DependencyProperty Button_PaddingProperty = DependencyProperty.Register(nameof(Button_Padding), typeof(Thickness), typeof(Calc_Button), new PropertyMetadata(new Thickness(0)));

        //public static readonly RoutedEvent ButtonClickEvent = EventManager.RegisterRoutedEvent("ButtonClick",RoutingStrategy.Direct,typeof(RoutedEventHandler),typeof(Calc_Button));
        public event RoutedEventHandler ButtonClick;
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ButtonClick?.Invoke(this, e);
        }

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            Button_Back.Background = new SolidColorBrush(Color.FromArgb(255,225,225,225));
        }

        private void Button_MouseLeave(object sender, MouseEventArgs e)
        {
            Button_Back.Background = new SolidColorBrush(Colors.White);
        }
    }
}
