using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Calculator
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private double? number1;
        private double? number2;
        private string resultText = "Результат: 0";

        public double? Number1
        {
            get => number1;
            set
            {
                number1 = value;
                OnPropertyChanged();
            }
        }

        public double? Number2
        {
            get => number2;
            set
            {
                number2 = value;
                OnPropertyChanged();
            }
        }

        public string ResultText
        {
            get => resultText;
            set
            {
                resultText = value;
                OnPropertyChanged();
            }
        }

        public ICommand SumCommand { get; }

        public MainViewModel()
        {
            SumCommand = new Command(SumNumbers);
        }

        private void SumNumbers()
        {
            double num1 = Number1 ?? 0;
            double num2 = Number2 ?? 0;

            double sum = num1 + num2;

            ResultText = $"Результат: {sum}";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}