using static Question;

Question[] questions =
{
    new Question
    {
        questionText = "question goes here",
        answers = [
             "ans1"
            ,"ans2"
            ,"ans3"
            ,"ans4"
        ],
        correctAnswer = 0
    }
};

print(questions[0].questionText);

// Prints text one character at a time; pressing a key skips it
static void print(string s)
{
    int delay = 50;
    for (int i = 0; i < s.Length; i++)
    {
        Console.Write(s[i]);
        if (Console.KeyAvailable) { delay = 0; }
        Thread.Sleep(delay);
    }
    Console.Write("\n");
}