using System.ComponentModel;

namespace ACTIVITY3_CSELE
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        // instance variables
        private string question = string.Empty;
        private string answers = string.Empty;

        // properties
        public string Questions 
        { 
            get => question; 
            set 
            { 
                // checks current value
                if (question != value)
                {
                    question = value;
                }
                OnPropertyChanged(nameof(Questions)); // checks and update current value in real time
            } 
        }

        public string Answers 
        { 
            get => answers;
            set
            {
                // checks if answers are shown
                if (isShown)
                {
                    // answer shown here --// set by real value from the answerlist
                    // checks current value
                    if (answers != value)
                    {
                        answers = value;
                    }
                }
                else
                {
                    answers = "Answer Hidden"; // answer is hidden
                }
                OnPropertyChanged(nameof(Answers)); // checks and update current value in real time
            } 
        }

        // local variables
        int listCount = 0;
        bool isShown = false;

        // list for questions --// add more questions here
        public List<string> QuestionsList { get; } = new()
        {
            "What is the capital of Japan?",
            "What is MAUI?",
            ""
        };

        // list for answers --// add more answers here
        public List<string> AnswersList { get; } = new()
        {
            "Tokyo",
            "Multi-Platform Application User Interface",
            ""
        };

        public MainPage()
        {
            InitializeComponent();

            // calling and setting questions before bind happens
            InvokedQuestions();
            BindingContext = this; // binds the current page using this
        }

        private void InvokedQuestions()
        {
            // asigning questions from the list by listcount
            Questions = QuestionsList[listCount];
            Answers = AnswersList[listCount];
        }

        private void previousbtn_Clicked(object sender, EventArgs e)
        {
            // checks if list is greater 0
            if (listCount > 0)
            {
                // then decrement by 1
                listCount--;
                isShown = false; // updates answer text to Hidden every changes
            }
            InvokedQuestions(); // updates question
        }

        private void nextbtn_Clicked(object sender, EventArgs e)
        {
            // checks if list is less to the list of question
            if (listCount < QuestionsList.Count - 1)
            {
                // then increment by 1
                listCount++;
                isShown = false; // updates answer text to Hidden every changes
            }
            InvokedQuestions(); // updates question
        }

        private void showanswerbtn_Clicked(object sender, EventArgs e)
        {
            // checks answer is shown and hidden
            if (!isShown) // false (negated by ! mark)
                // then set to true
                isShown = true;
            else // true
                // then set to false
                isShown = false;

            InvokedQuestions(); // updates question
        }

        private void randombtn_Clicked(object sender, EventArgs e)
        {
            listCount = new Random().Next(QuestionsList.Count); // creates a random number
            isShown = false; // updates answer text to Hidden every changes
            InvokedQuestions(); // updates question
        }
    }

}
