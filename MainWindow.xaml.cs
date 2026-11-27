using System;
using System.Windows;

namespace WelcomeApp
{
    public partial class MainWindow : Window
    {
        private readonly Random rnd = new Random();
        private int num1 = 0;
        private int num2 = 0;
        private int correctAnswer = 0;

        public MainWindow()
        {
            InitializeComponent();

            StartButton.Click += StartButton_Click;
            CheckButton.Click += CheckButton_Click;
        }

        private void GenerateNewExercise()
        {
            num1 = rnd.Next(1, 11);
            num2 = rnd.Next(1, 11);

            if (rnd.Next(2) == 0)
            {
                PlusText.Text = "+";
                correctAnswer = num1 + num2;
            }
            else
            {
                PlusText.Text = "-";
                correctAnswer = num1 - num2;
            }

            Num1Text.Text = num1.ToString();
            Num2Text.Text = num2.ToString();
            UserAnswerBox.Text = string.Empty;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.Visibility = Visibility.Collapsed;

            Num1Text.Visibility = Visibility.Visible;
            PlusText.Visibility = Visibility.Visible;
            Num2Text.Visibility = Visibility.Visible;
            EqualsText.Visibility = Visibility.Visible;
            UserAnswerBox.Visibility = Visibility.Visible;
            CheckButton.Visibility = Visibility.Visible;

            GenerateNewExercise();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            string userInput = UserAnswerBox.Text;

            if (!int.TryParse(userInput, out int userAns))
            {
                ResultLabel.Text = "Put A whole number only";
                return;
            }

            if (userAns == correctAnswer)
            {
                ResultLabel.Text = "Good Job!";
                GenerateNewExercise();
            }
            else
            {
                ResultLabel.Text = "wrong";
            }
        }
    }
}