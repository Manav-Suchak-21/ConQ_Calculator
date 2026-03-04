using PeterO.Numbers;
using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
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
    public partial class MainWindow : Window
    {
        char[] All_Signs = new char[] { '+', '-', '×', '÷', '%', '.' };
        char[] Numbers = new char[] { '(' ,'1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Close_Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Minimize_Button_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }
        
        private async void Set_Value(string Value, Calc_Button Back)
        {
            Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
            Text.Text = Value;
            Text.UpdateLayout();
            this.Focus();
            Text_ScrollViewer.ScrollToRightEnd();
            await Task.Delay(100);
            Back.Button_Back_Color = new SolidColorBrush(Colors.White);
            Ques.Text = "";
        }
        private async void Add_Value(string Value,Calc_Button Back)
        {
            if (Ques.Text == "")
            {
                if (!Text.Text.EndsWith(')') || ( Value != "+" && Value != "-"))
                {
                    Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                    Text.Text += Value;
                    Text.UpdateLayout();
                    this.Focus();
                    Text_ScrollViewer.ScrollToRightEnd();
                    await Task.Delay(100);
                    Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                }
                else
                {
                    if(Value == "×" || Value == "÷" || Value == "%")
                    {
                        Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                        Text.Text += Value;
                        Text.UpdateLayout();
                        this.Focus();
                        Text_ScrollViewer.ScrollToRightEnd();
                        await Task.Delay(100);
                        Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                    }
                    else if(Value.IndexOfAny(Numbers) == 0)
                    {
                        Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                        Text.Text += "×" + Value;
                        Text.UpdateLayout();
                        this.Focus();
                        Text_ScrollViewer.ScrollToRightEnd();
                        await Task.Delay(100);
                        Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                    }
                }
            }
            else
            {
                if (Value != "+" && Value != "-" && Value != "×" && Value != "÷" && Value != "%")
                {
                    Set_Value(Value, Back);
                }
                else
                {
                    if (Text.Text.StartsWith("-"))
                    {
                        Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                        Text.Text = "(" + Text.Text + ")" + Value;
                        Ques.Text = "";
                        Text.UpdateLayout();
                        this.Focus();
                        Text_ScrollViewer.ScrollToRightEnd();
                        await Task.Delay(100);
                        Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                    }
                    else
                    {
                        Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                        Text.Text += Value;
                        Ques.Text = "";
                        Text.UpdateLayout();
                        this.Focus();
                        Text_ScrollViewer.ScrollToRightEnd();
                        await Task.Delay(100);
                        Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                    }
                }
            }
        }
        private async void Add_Sub_Value(string Value, Calc_Button Back)
        {
            Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
            Text.Text = Text.Text.Substring(0, Text.Text.Length - 1) + Value;
            Text.UpdateLayout();
            this.Focus();
            Text_ScrollViewer.ScrollToRightEnd();
            await Task.Delay(100);
            Back.Button_Back_Color = new SolidColorBrush(Colors.White);
        }
        private List<object> Expression_Split(String Input)
        {
            List<object> Input_Array = new List<object>();
            while (Input.Length != 0)
            {
                int FirstIndexOfSigns = Input.IndexOfAny(new char[] { '+', '-', '×', '÷', '%' });
                int FirstIndexOfBraces = Input.IndexOf(')');
                if (FirstIndexOfSigns > 0)
                {
                    if (Input.Substring(0, FirstIndexOfSigns).StartsWith("("))
                    {
                        Input_Array.Add(EDecimal.FromString(Input.Substring(0, FirstIndexOfBraces + 1).TrimEnd(')').TrimStart('(')));
                        if (Input.Substring(FirstIndexOfBraces + 1) != "")
                        {
                            Input_Array.Add(Input.Substring(FirstIndexOfBraces + 1, 1));
                            Input = Input.Substring(FirstIndexOfBraces + 2);
                        }
                        else
                        {
                            Input = Input.Substring(FirstIndexOfBraces + 1);
                        }

                    }
                    else
                    {
                        Input_Array.Add(EDecimal.FromString(Input.Substring(0, FirstIndexOfSigns)));
                        Input_Array.Add(Input.Substring(FirstIndexOfSigns, 1));
                        Input = Input.Substring(FirstIndexOfSigns + 1);
                    }
                }
                else
                {
                    Input_Array.Add(EDecimal.FromString(Input));
                    Input = "";
                }
            }
            return Input_Array;
        }
        private string Calculate(String Input)
        {
            string Result = "";
            try
            {
                List<object> Input_Array = Expression_Split(Input);
                while (Input_Array.Count != 1)
                {
                    if (Input_Array.Contains("÷"))
                    {
                        int Index = Input_Array.IndexOf("÷");
                        if (Index > 0)
                        {
                            EDecimal ans = (EDecimal)Input_Array[Index - 1] / (EDecimal)Input_Array[Index + 1];
                            Input_Array.RemoveAt(Index + 1);
                            Input_Array.RemoveAt(Index);
                            Input_Array[Index - 1] = ans;
                        }
                    }
                    else if (Input_Array.Contains("×"))
                    {
                        int Index = Input_Array.IndexOf("×");
                        if (Index > 0)
                        {
                            EDecimal ans = (EDecimal)Input_Array[Index - 1] * (EDecimal)Input_Array[Index + 1];
                            Input_Array.RemoveAt(Index + 1);
                            Input_Array.RemoveAt(Index);
                            Input_Array[Index - 1] = ans;
                        }
                    }
                    else if (Input_Array.Contains("%"))
                    {
                        int Index = Input_Array.IndexOf("%");
                        if (Index > 0)
                        {
                            EDecimal Div = ((EDecimal)Input_Array[Index - 1]).DivideToExponent(((EDecimal)Input_Array[Index + 1]), 0, ERounding.Down);
                            EDecimal Mul = Div * ((EDecimal)Input_Array[Index + 1]);
                            EDecimal ans = (EDecimal)Input_Array[Index - 1] - Mul;
                            Input_Array.RemoveAt(Index + 1);
                            Input_Array.RemoveAt(Index);
                            Input_Array[Index - 1] = ans;
                        }
                    }
                    else if (Input_Array.Contains("+"))
                    {
                        int Index = Input_Array.IndexOf("+");
                        if (Index > 0)
                        {
                            EDecimal ans = (EDecimal)Input_Array[Index - 1] + (EDecimal)Input_Array[Index + 1];
                            Input_Array.RemoveAt(Index + 1);
                            Input_Array.RemoveAt(Index);
                            Input_Array[Index - 1] = ans;
                        }
                    }
                    else if (Input_Array.Contains("-"))
                    {
                        int Index = Input_Array.IndexOf("-");
                        if (Index > 0)
                        {
                            EDecimal ans = (EDecimal)Input_Array[Index - 1] - (EDecimal)Input_Array[Index + 1];
                            Input_Array.RemoveAt(Index + 1);
                            Input_Array.RemoveAt(Index);
                            Input_Array[Index - 1] = ans;
                        }
                    }
                }
                if (((EDecimal)Input_Array[0]).ToPlainString().Length < 19)
                {
                    Result = ((EDecimal)Input_Array[0]).ToPlainString();
                }
                else if (((EDecimal)Input_Array[0]).ToPlainString().Length > 19 && ((EDecimal)Input_Array[0]).ToPlainString().Length <= 27)
                {
                    Result = ((EDecimal)Input_Array[0]).ToPlainString().Substring(0, 17) + "e" + ((EDecimal)Input_Array[0]).ToPlainString().Substring(17).Length.ToString();
                }
                else if (((EDecimal)Input_Array[0]).ToPlainString().Length > 27 && ((EDecimal)Input_Array[0]).ToPlainString().Length <= 118)
                {

                    Result = ((EDecimal)Input_Array[0]).ToPlainString().Substring(0, 16) + "e" + ((EDecimal)Input_Array[0]).ToPlainString().Substring(16).Length.ToString();
                }
                else if (((EDecimal)Input_Array[0]).ToPlainString().Length > 118 && ((EDecimal)Input_Array[0]).ToPlainString().Length < 1015)
                {

                    Result = ((EDecimal)Input_Array[0]).ToPlainString().Substring(0, 15) + "e" + ((EDecimal)Input_Array[0]).ToPlainString().Substring(15).Length.ToString();
                }
                else
                {
                    Result = "0";
                    Ques.Text = "";
                }
            }
            catch(Exception ex)
            {
                Text.Text = ex.Message;
            }
            return Result;
        }
        private void _1_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("1", _1);
            }
            else
            {
                Add_Value("1", _1);
            }
        }
        private void _2_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("2", _2);
            }
            else
            {
                Add_Value("2", _2);
            }
        }
        private void _3_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("3", _3);
            }
            else
            {
                Add_Value("3", _3);
            }
        }
        private void _4_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("4", _4);
            }
            else
            {
                Add_Value("4", _4);
            }
        }
        private void _5_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("5", _5);
            }
            else
            {
                Add_Value("5", _5);
            }
        }
        private void _6_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("6", _6);
            }
            else
            {
                Add_Value("6", _6);
            }
        }
        private void _7_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("7", _7);
            }
            else
            {
                Add_Value("7", _7);
            }
        }
        private void _8_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("8", _8);
            }
            else
            {
                Add_Value("8", _8);
            }
        }
        private void _9_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text == "0")
            {
                Set_Value("9", _9);
            }
            else
            {
                Add_Value("9", _9);
            }
        }
        private void _0_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text != "0")
            {
                Add_Value("0", _0);
            }
            else
            {
                e.Handled = true;
            }
        }
        private async void _Back_Click(object sender, RoutedEventArgs e)
        {
            if (Ques.Text.Length == 0)
            {
                if (Text.Text.Length > 0)
                {
                    if (Text.Text.Substring(Text.Text.Length - 1) == ")")
                    {
                        Text.Text = Text.Text.TrimEnd(')');
                        Text.Text = Text.Text.Remove(Text.Text.LastIndexOf('('), 2);
                    }
                    else
                    {
                        Text.Text = Text.Text.Remove(Text.Text.Length - 1);
                        _Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                        Text.UpdateLayout();
                        if (Text.Text == "")
                        {
                            Text.Text = "0";
                            e.Handled = true;
                        }
                        this.Focus();
                        Text_ScrollViewer.ScrollToRightEnd();
                        await Task.Delay(100);
                        _Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                        e.Handled = true;
                    }
                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                _Back.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                Ques.Text = "";
                Text.Text = "0";
                await Task.Delay(100);
                _Back.Button_Back_Color = new SolidColorBrush(Colors.White);
                e.Handled = true;
            }
        }
        private async void _Clear_Click(object sender, RoutedEventArgs e)
        {   
            if (Text.Text.Length > 0)
            {
                Text.Text = Text.Text.Remove(0, Text.Text.Length);
                Text.Text = "0";
                _Clear.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                Text.UpdateLayout();
                this.Focus();
                Text_ScrollViewer.ScrollToRightEnd();
                await Task.Delay(100);
                _Clear.Button_Back_Color = new SolidColorBrush(Colors.White);
            }
            else
            {
                e.Handled = true;
            }
        }
        private void _Add_Click(object sender, RoutedEventArgs e)
        {
            bool Starts_With = StartsWithAny(Numbers) || Text.Text.StartsWith("-");
            bool Ends_With = EndsWithAny(All_Signs);
            if (Starts_With)
            {
                if (!Ends_With)
                {
                    Add_Value("+",_Add);
                }
                else
                {
                    Add_Value("+", _Add);
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void _Sub_Click(object sender, RoutedEventArgs e)
        {
            bool Starts_With = StartsWithAny(Numbers) || Text.Text.StartsWith("-");
            bool Ends_With = EndsWithAny(All_Signs);
            if (Starts_With)
            {
                if (!Ends_With)
                {
                    Add_Value("-", _Sub);
                }
                else
                {
                    Add_Sub_Value("-", _Sub);
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void _Mul_Click(object sender, RoutedEventArgs e)
        {
            bool Starts_With = StartsWithAny(Numbers);
            bool Ends_With = EndsWithAny(All_Signs);
            if (Starts_With)
            {
                if (!Ends_With)
                {
                    Add_Value("×", _Mul);
                }
                else
                {
                    Add_Sub_Value("×", _Mul);
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void _Div_Click(object sender, RoutedEventArgs e)
        {
            bool Starts_With = StartsWithAny(Numbers);
            bool Ends_With = EndsWithAny(All_Signs);
            if (Starts_With)
            {
                if (!Ends_With)
                {
                    Add_Value("÷", _Div);
                }
                else
                {
                    Add_Sub_Value("÷", _Div);
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void _Mod_Click(object sender, RoutedEventArgs e)
        {
            bool Starts_With = StartsWithAny(Numbers);
            bool Ends_With = EndsWithAny(All_Signs);
            if (Starts_With)
            {
                if (!Ends_With)
                {
                    Add_Value("%", _Mod);
                }
                else
                {
                    Add_Sub_Value("%", _Mod);
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private async void _Sign_Click(object sender, RoutedEventArgs e)
        {
            char[] Func_Signs = new char[] { '+', '-', '×', '÷', '%' };
            bool Text_EndsWith = EndsWithAny(Func_Signs);
            if (Text.Text != "0")
            {
                if (Text_EndsWith == false)
                {
                    if (Text.Text.IndexOfAny(Func_Signs) > 0)
                    {
                        if (Text.Text.LastIndexOfAny(Func_Signs) == 1)
                        {
                            Text.Text = Text.Text.Replace("(-", "");
                            Text.Text = Text.Text.TrimEnd(')');
                            _Sign.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                            Text.UpdateLayout();
                            this.Focus();
                            Text_ScrollViewer.ScrollToRightEnd();
                            await Task.Delay(100);
                            _Sign.Button_Back_Color = new SolidColorBrush(Colors.White);
                        }
                        else
                        {
                            int LastIndex = Text.Text.LastIndexOfAny(Func_Signs);
                            if (Text.Text.Length > LastIndex)
                            {
                                if (Text.Text.Substring(LastIndex - 1, 1) == "(")
                                {
                                    string BeforeIndex = Text.Text.Substring(0, LastIndex - 1);
                                    string AfterIndex = Text.Text.Substring(LastIndex - 1);
                                    Ques.Text = BeforeIndex;
                                    AfterIndex = AfterIndex.Replace("(-", "");
                                    AfterIndex = AfterIndex.TrimEnd(')');
                                    Text.Text = BeforeIndex + AfterIndex;
                                    _Sign.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                                    Text.UpdateLayout();
                                    this.Focus();
                                    Text_ScrollViewer.ScrollToRightEnd();
                                    await Task.Delay(100);
                                    _Sign.Button_Back_Color = new SolidColorBrush(Colors.White);
                                }
                                else
                                {
                                    string BeforeIndex = Text.Text.Substring(0, LastIndex + 1);
                                    string AfterIndex = Text.Text.Substring(LastIndex + 1);
                                    AfterIndex = "(-" + AfterIndex + ")";
                                    Text.Text = BeforeIndex + AfterIndex;
                                    _Sign.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                                    Text.UpdateLayout();
                                    this.Focus();
                                    Text_ScrollViewer.ScrollToRightEnd();
                                    await Task.Delay(100);
                                    _Sign.Button_Back_Color = new SolidColorBrush(Colors.White);
                                }
                            }
                            else
                            {
                                e.Handled = true;
                            }
                        }
                    }
                    else
                    {
                        Text.Text = "(-" + Text.Text + ")";
                        _Sign.Button_Back_Color = new SolidColorBrush(Colors.Silver);
                        Text.UpdateLayout();
                        this.Focus();
                        Text_ScrollViewer.ScrollToRightEnd();
                        await Task.Delay(100);
                        _Sign.Button_Back_Color = new SolidColorBrush(Colors.White);
                    }
                }
                else
                {
                    e.Handled = true; 
                }
            }
            else
            {
                e.Handled= true;
            }
        }
        private void _Dot_Click(object sender, RoutedEventArgs e)
        {
            int LastIndexOfSigns = Text.Text.LastIndexOfAny(new char[] { '+', '-', '×', '÷', '%' });
            int LastIndexOfDot = Text.Text.LastIndexOf(".");
            bool Starts_With = StartsWithAny(Numbers);
            bool Ends_With = EndsWithAny(All_Signs);
            if (Starts_With)
            {
                if (LastIndexOfDot <= LastIndexOfSigns)
                {
                    if (!Ends_With)
                    {
                        Add_Value(".",_Dot);
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
                else
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void _Eq_Click(object sender, RoutedEventArgs e)
        {
            if (Text.Text.Length > 0)
            {
                if (!EndsWithAny(new char[] { '+', '-', '×', '÷', '%' }) && Text.Text.IndexOfAny(new char[] { '+', '-', '×', '÷', '%' }) > 0)
                {
                    Ques.Text = Text.Text;
                    Ques.UpdateLayout();
                    Ques_ScrollViewer.ScrollToRightEnd();
                    Text.Text = Calculate(Ques.Text);
                    this.Focus();
                    e.Handled = true;
                }
                else if (Text.Text.EndsWith(".") && Text.Text.IndexOfAny(new char[] { '+', '-', '×', '÷', '%' }) > 0)
                {
                    Ques.Text = Text.Text.TrimEnd('.');
                    Ques.UpdateLayout();
                    Ques_ScrollViewer.ScrollToRightEnd();
                    Text.Text = Calculate(Ques.Text);
                    this.Focus();
                    e.Handled = true;
                }
                else
                {
                    if (Ques.Text.Length > 0)
                    {
                        int LastIndexOfSign = Ques.Text.LastIndexOfAny(new char[] { '+', '-', '×', '÷', '%' });
                        string LastDigit = Ques.Text.Substring(LastIndexOfSign + 1);
                        string LastOperator = Ques.Text.Substring(LastIndexOfSign, 1);
                        Ques.Text = Text.Text + LastOperator + LastDigit;
                        Text.Text = Calculate(Ques.Text);
                        this.Focus();
                        e.Handled = true;
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
            }
            else
            {
                e.Handled = true;
            }
        }
        private void Window_TextInput(object sender, TextCompositionEventArgs e)
        {
            if (e.Text == "1")
            {
                _1_Click(sender, e);
            }
            else if (e.Text == "2")
            {
                _2_Click(sender, e);
            }
            else if (e.Text == "3")
            {
                _3_Click(sender, e);
            }
            else if (e.Text == "4")
            {
                _4_Click(sender, e);
            }
            else if (e.Text == "5")
            {
                _5_Click(sender, e);
            }
            else if (e.Text == "6")
            {
                _6_Click(sender, e);
            }
            else if (e.Text == "7")
            {
                _7_Click(sender, e);
            }
            else if (e.Text == "8")
            {
                _8_Click(sender, e);
            }
            else if (e.Text == "9")
            {
                _9_Click(sender, e);
            }
            else if (e.Text == "0")
            {
                _0_Click(sender, e);
            }
            else if (e.Text == "+")
            {
                _Add_Click(sender, e);
            }
            else if (e.Text == "-")
            {
                _Sub_Click(sender, e);
            }
            else if (e.Text == "x" || e.Text == "*")
            {
                _Mul_Click(sender, e);
            }
            else if (e.Text == "/")
            {
                _Div_Click(sender, e);
            }
            else if (e.Text == "%")
            {
                _Mod_Click(sender, e);
            }
            else if (e.Text == ".")
            {
                _Dot_Click(sender, e);
            }
            else if (e.Text == "=")
            {
                _Eq_Click(sender, e);
            }
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                if (e.Key == Key.Back)
                {
                    _Clear_Click(sender, e);
                }
            }
            else if (e.Key == Key.Back)
            {
                _Back_Click(sender, e);
            }
            if (((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) && ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control))
            {
                if (e.Key == Key.OemPlus || e.Key == Key.OemMinus)
                {
                    _Sign_Click(sender, e);
                }
            }
            if (e.Key == Key.Enter)
            {
                _Eq_Click(sender, e);
            }
        }
        private bool EndsWithAny(char[] Signs)
        {
            bool End = false;
            int LastIndex = Text.Text.LastIndexOfAny(Signs);
            if (Text.Text.Length - 1 == LastIndex)
            {
                End = true;
            }
            return End;
        }
        private bool StartsWithAny(char[] Signs)
        {
            bool Start = false;
            int FirstIndex = Text.Text.IndexOfAny(Signs);
            if (FirstIndex == 0)
            {
                Start = true;
            }
            return Start;
        }
        private void Text_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(Text.Text))
            {
                Text.Text = "0";
                e.Handled = true;
            }
        }
        private void Ques_ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer SV = (ScrollViewer)sender;
            double ScrollAmount;
            if (e.Delta > 0)
                ScrollAmount = 16;
            else
                ScrollAmount = -16;
            double TargetOffset = SV.HorizontalOffset + ScrollAmount;
            if (TargetOffset < 0)
                TargetOffset = 0;
            if (TargetOffset > SV.ScrollableWidth)
                TargetOffset = SV.ScrollableWidth;
            SV.ScrollToHorizontalOffset(TargetOffset);
            e.Handled = true;
        }
        private void Text_ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer SV = (ScrollViewer)sender;
            double ScrollAmount;
            if (e.Delta > 0)
                ScrollAmount = 16;
            else
                ScrollAmount = -16;
            double TargetOffset = SV.HorizontalOffset + ScrollAmount;
            if(TargetOffset < 0)
                TargetOffset = 0;
            if(TargetOffset>SV.ScrollableWidth)
                TargetOffset = SV.ScrollableWidth;
            SV.ScrollToHorizontalOffset(TargetOffset);
            e.Handled = true;
        }
    }
}