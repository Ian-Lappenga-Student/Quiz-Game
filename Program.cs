using static Question;

Question[] questions =
{
    new Question
    {
        questionText = "What was the first game the character Mario appeared in?",
        answers = [
             "Mario Bros."
            ,"Donkey Kong"
            ,"Plumber Simulator 1985"
            ,"Jumpman"
        ],
        correctAnswer = 1
    },
    new Question
    {
        questionText = "According to Gabe Newell, what number comes after 2?",
        answers = [
             "2.5"
            ,"3"
            ,"Nothing"
            ,"4"
        ],
        correctAnswer = 2
    },
    new Question
    {
        questionText = "Which language is primarily used in Roblox Studio?",
        answers = [
             "Luau"
            ,"C#"
            ,"Lua"
            ,"Python"
        ],
        correctAnswer = 0
    },
    new Question
    {
        questionText = "On which date did Grand Theft Auto VI release?",
        answers = [
             "Nov. 9"
            ,"Oct. 30"
            ,"Nov. 18"
            ,"Nov. 19"
        ],
        correctAnswer = 3
    },
    new Question
    {
        questionText = "Which HTML tag is used to create a dropdown selection?",
        answers = [
             "<drop>"
            ,"<select>"
            ,"<form>"
            ,"<input>"
        ],
        correctAnswer = 1
    },
    new Question
    {
        questionText = "Which CSS property controls text color?",
        answers = [
             "text-color"
            ,"color"
            ,"fill-color"
            ,"text"
        ],
        correctAnswer = 1
    },
    new Question
    {
        questionText = "Which language is commonly used in conjunction with HTML and CSS to make websites dynamic?",
        answers = [
             "Java"
            ,"C++"
            ,"C#"
            ,"JavaScript"
        ],
        correctAnswer = 3
    },
    new Question
    {
        questionText = "How many playable SCP are in the game SCP: Secret Laboratory (non-seasonal)?",
        answers = [
             "7"
            ,"5"
            ,"3"
            ,"12"
        ],
        correctAnswer = 0
    },
    new Question
    {
        questionText = "How much wood could a woodchuck chuck if a woodchuck could chuck wood?",
        answers = [
             "As much wood as a woodchuck could chuck, if a woodchuck could chuck wood"
            ,"None"
            ,"700 lbs"
            ,"A woodchuck can't chuck wood, stupid"
        ],
        correctAnswer = 0
    },
    new Question
    {
        questionText = "\"Kris Get The [?]\"",
        answers = [
             "Potassium"
            ,"Banana"
            ,"Magnesium"
            ,"Asgore"
        ],
        correctAnswer = 1
    },
    new Question
    {
        questionText = "How many bones are in the adult human body?",
        answers = [
             "312"
            ,"206"
            ,"100"
            ,"256"
        ],
        correctAnswer = 1
    },
    new Question
    {
        questionText = "About how many bones are in the newborn human body?",
        answers = [
             "~100"
            ,"~200"
            ,"~300"
            ,"~400"
        ],
        correctAnswer = 2
    },
    new Question
    {
        questionText = "What is Ken Sugimori’s favorite Pokemon?",
        answers = [
             "Cleffa"
            ,"Pikachu"
            ,"Skarmory"
            ,"Gengar"
        ],
        correctAnswer = 3
    },
    new Question
    {
        questionText = "You are loved.",
        answers = [
             "Ok"
            ,"No"
            ,"Nuh uh"
            ,"Nah"
        ],
        correctAnswer = 0
    },
    new Question
    {
        questionText = "When was the first sound recorded?",
        answers = [
             "1859"
            ,"1860"
            ,"1877"
            ,"1894"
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