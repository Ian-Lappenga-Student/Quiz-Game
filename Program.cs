using static Question;

Question[] questions =
{
    new Question
    {
        questionText = "What were the first Pokemon games?",
        answers = [
             "Pokemon Red and Pokemon Blue"
            ,"Pokemon Yellow"
            ,"Pokemon Red and Pokemon Green"
            ,"Pokemon Gold and Pokemon Silver"
        ],
        correctAnswer = 2
    },

    new Question
    {
        questionText = "How much is too much?",
        answers = [
             "Enough"
            ,"A lot"
            ,"Many"
            ,"Too much"
        ],
        correctAnswer = 3
    },

    new Question
    {
        questionText = "What sound does a cat make?",
        answers = [
             "Meow"
            ,"Arf"
            ,"Beep"
            ,"AAAAAAAHHH"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "What is the meaning of life, the universe, and everything?",
        answers = [
             "To seek wisdom and knowledge and to tame the mind, as to avoid suffering caused by ignorance and find happiness."
            ,"42"
            ,"Ultimately, a person should not ask what the meaning of their life is, but rather must recognize that it is they themselves who are asked. In a word, each person is questioned by life; and they can only answer to life by answering for their own life; to life they can only respond by being responsible."
            ,"Jimmy John’s Picklewich"
        ],
        correctAnswer = 1
    },

    new Question
    {
        questionText = "Is pineapple on pizza good?",
        answers = [
             "No"
            ,"Depends"
            ,"Yes"
            ,"Why does it matter?"
        ],
        correctAnswer = 2
    },

    new Question
    {
        questionText = "What are the 7 main colors?",
        answers = [
             "Red, Orange, Yellow, Green, Blue, Indigo, and Violet"
            ,"Red, Yellow, Green, Cyan, Blue, Violet, and Purple"
            ,"Red, Orange, Green, Blue, Cyan, Purple, and Violet"
            ,"Red, Yellow, Green, Cyan, Blue, Indigo, and Purple"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "What year did the Atari 2600 launch?",
        answers = [
             "1977"
            ,"1975"
            ,"1979"
            ,"1972"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "How many United States presidents have been assassinated?",
        answers = [
             "4"
            ,"22"
            ,"18"
            ,"12"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "What Call of Duty game was the first to have the Zombies side mode?",
        answers = [
             "World at War"
            ,"Black Ops 1"
            ,"Modern Warfare"
            ,"World War 2"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "What does LOL stand for?",
        answers = [
             "Laugh out Loud"
            ,"Lots of Love"
            ,"Love Of the Lord"
            ,"Literary Outstanding Life"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "What is the title of the first ever YouTube video?",
        answers = [
             "Me at the zoo"
            ,"Hello world!"
            ,"My cats"
            ,"Let's Play: Mario Bros."
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "Who is “Old Sport” in the great Gatsby?",
        answers = [
             "Nick Carraway"
            ,"Gatsby"
            ,"Tom Beucanan"
            ,"Daisy Beucannan"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "WHAT IS 9+10?",
        answers = [
             "21"
            ,"19"
            ,"18"
            ,"24"
        ],
        correctAnswer = 0
    },

    new Question
    {
        questionText = "What is Chuck. E. Cheese’s full name?",
        answers = [
             "Charles Entertainment Cheese"
            ,"Charles Expressive Cheeserton"
            ,"Chucky Excelsior Cheese"
            ,"Chucky Expressive Cheese"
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