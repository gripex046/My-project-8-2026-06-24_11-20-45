using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Gallows : MonoBehaviour
{
    private static Gallows instance;
    private static System.Random rng = new System.Random();
    private static readonly Dictionary<string, Queue<WordPuzzle>> wordQueues = new();
    private static string currentDifficulty = "easy";

    private static readonly Dictionary<string, int> hintThresholdByDifficulty = new()
    {
        { "easy", 2 },
        { "medium", 3 },
        { "hard", 4 }
    };

    private static bool hintShown = false;

    private GallowsUI ui;
    [SerializeField] private bool autoStart = true;
    [SerializeField] private string startDifficulty = "easy";

    private Coroutine gameCoroutine;

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        try { StopAllCoroutines(); } catch { }
        if (instance == this) instance = null;
    }

    private void Start()
    {
        if (!Application.isPlaying) return;

        if (autoStart)
            StartGame(startDifficulty);
    }

    public void StartGameButton(string difficulty)
    {
        StartGame(difficulty);
    }

    public void StartGameButton()
    {
        StartGame("easy");
    }

    public static void StartGame(string difficulty)
    {
        currentDifficulty = string.IsNullOrWhiteSpace(difficulty) ? "easy" : difficulty.ToLower();

        var words = LoadWordsFromFile(currentDifficulty);
        if (words.Count == 0)
        {
            words = currentDifficulty.ToLower() switch
            {
                "easy" => new List<WordPuzzle>
                {
                    new WordPuzzle("cat","A small pet that says meow"),
                    new WordPuzzle("dog","A loyal pet"),
                    new WordPuzzle("sun","Gives light during the day"),
                    new WordPuzzle("book","You read it to learn new things"),
                    new WordPuzzle("tree","It has leaves and branches"),
                    new WordPuzzle("pen","You write with it"),
                    new WordPuzzle("cup","You drink from it"),
                    new WordPuzzle("fish","Lives in water"),
                    new WordPuzzle("ball","You can throw or kick it"),
                    new WordPuzzle("car","A vehicle with four wheels"),
                    new WordPuzzle("bird","It flies in the sky"),
                    new WordPuzzle("milk","White drink from cows"),
                    new WordPuzzle("star","Shines in the night sky"),
                    new WordPuzzle("shoe","You wear it on your feet"),
                    new WordPuzzle("hat","You wear it on your head"),
                    new WordPuzzle("apple","A common fruit"),
                    new WordPuzzle("chair","You sit on it"),
                    new WordPuzzle("house","A place to live"),
                    new WordPuzzle("cake","Sweet dessert"),
                    new WordPuzzle("phone","Device to call people"),
                    new WordPuzzle("door","You open and close it"),
                    new WordPuzzle("water","You drink it"),
                    new WordPuzzle("bread","Basic food made from flour"),
                    new WordPuzzle("clock","Shows the time"),
                    new WordPuzzle("egg","Food from chickens"),
                    new WordPuzzle("table","You eat on it"),
                    new WordPuzzle("lamp","Gives light"),
                    new WordPuzzle("bag","You carry things in it"),
                    new WordPuzzle("key","Opens a lock")
                },
                "medium" => new List<WordPuzzle>
                {
                    new WordPuzzle("giraffe","A tall animal with a long neck"),
                    new WordPuzzle("pyramid","A famous structure in Egypt"),
                    new WordPuzzle("volcano","An opening in the Earth's crust that can erupt"),
                    new WordPuzzle("dolphin","A smart marine mammal"),
                    new WordPuzzle("astronaut","A person who travels to space"),
                    new WordPuzzle("diamond","A precious gemstone"),
                    new WordPuzzle("sphinx","A mythical creature with lion's body"),
                    new WordPuzzle("telescope","Used to look at stars"),
                    new WordPuzzle("mountain","A high elevation of land"),
                    new WordPuzzle("desert","A dry sandy area"),
                    new WordPuzzle("cactus","A plant that stores water"),
                    new WordPuzzle("butterfly","Insect with colorful wings"),
                    new WordPuzzle("penguin","A bird that cannot fly"),
                    new WordPuzzle("balloon","Filled with air or gas"),
                    new WordPuzzle("camera","Used to take photos"),
                    new WordPuzzle("castle","A medieval fortress"),
                    new WordPuzzle("rocket","Flies into space"),
                    new WordPuzzle("violin","A string instrument"),
                    new WordPuzzle("jungle","Dense forest area"),
                    new WordPuzzle("planet","Celestial body orbiting a star"),
                    new WordPuzzle("bridge","Connects two places"),
                    new WordPuzzle("river","Flows with water"),
                    new WordPuzzle("forest","Large area with trees"),
                    new WordPuzzle("train","Moves on rails"),
                    new WordPuzzle("market","Place to buy goods"),
                    new WordPuzzle("school","Place to study"),
                    new WordPuzzle("doctor","Helps sick people"),
                    new WordPuzzle("museum","Place with historical objects"),
                    new WordPuzzle("stadium","Place for sports")
                },
                "hard" => new List<WordPuzzle>
                {
                    new WordPuzzle("quizzical","Expressing puzzlement"),
                    new WordPuzzle("xylophone","A musical instrument with wooden bars"),
                    new WordPuzzle("mnemonic","A device to aid memory"),
                    new WordPuzzle("juxtaposition","Placing things side by side for comparison"),
                    new WordPuzzle("zephyr","A gentle breeze"),
                    new WordPuzzle("labyrinth","A complicated maze"),
                    new WordPuzzle("anachronism","Something out of its proper time"),
                    new WordPuzzle("cryptography","The art of writing secret codes"),
                    new WordPuzzle("photosynthesis","Process by which plants make food"),
                    new WordPuzzle("onomatopoeia","Words that imitate sounds"),
                    new WordPuzzle("kaleidoscope","A tube with mirrors creating patterns"),
                    new WordPuzzle("philosophy","Study of fundamental nature of knowledge"),
                    new WordPuzzle("ephemeral","Lasting for a very short time"),
                    new WordPuzzle("idiosyncrasy","A peculiar trait of a person"),
                    new WordPuzzle("perspicacious","Having keen insight"),
                    new WordPuzzle("serendipity","Unexpected good fortune"),
                    new WordPuzzle("ubiquitous","Present everywhere"),
                    new WordPuzzle("paradigm","A model or pattern"),
                    new WordPuzzle("quintessential","The perfect example"),
                    new WordPuzzle("mellifluous","Pleasant sounding"),
                    new WordPuzzle("eloquence","Fluent persuasive speech"),
                    new WordPuzzle("ambiguous","Having multiple meanings"),
                    new WordPuzzle("conundrum","A difficult problem"),
                    new WordPuzzle("aesthetic","Concerned with beauty"),
                    new WordPuzzle("benevolent","Kind and generous"),
                    new WordPuzzle("camaraderie","Mutual trust among friends"),
                    new WordPuzzle("metamorphosis","Transformation or change"),
                    new WordPuzzle("transcendent","Beyond ordinary limits"),
                    new WordPuzzle("equanimity","Calmness under stress")
                },
                _ => new List<WordPuzzle>()
            };
            SaveWordsToFile(words, currentDifficulty);
        }

        if (!wordQueues.ContainsKey(currentDifficulty))
        {
            wordQueues[currentDifficulty] = new Queue<WordPuzzle>(words.OrderBy(_ => rng.Next()));
        }

        var puzzle = wordQueues[currentDifficulty].Dequeue();
        wordQueues[currentDifficulty].Enqueue(puzzle);

        if (instance == null)
        {
            var go = new GameObject("GallowsRuntime");
            instance = go.AddComponent<Gallows>();
        }

        instance.ui = FindObjectOfType<GallowsUI>();

        if (instance.ui != null)
        {
            instance.ui.HideHint();
            instance.ui.SetTimer(0f);
            instance.ui.ShowWord(instance.GetMasked(puzzle));
            instance.ui.SetLives(6);
            instance.ui.HideEndMenu();
        }
        else
        {
            Debug.LogWarning("Gallows: GallowsUI not found. Ensure a GallowsUI exists in the scene.");
        }

        hintShown = false;

        if (instance.gameCoroutine != null)
        {
            instance.StopCoroutine(instance.gameCoroutine);
            instance.gameCoroutine = null;
        }

        instance.gameCoroutine = instance.StartCoroutine(instance.PlayGameCoroutine(puzzle));
    }

    private IEnumerator PlayGameCoroutine(WordPuzzle puzzle)
    {
        int lives = 6;
        int wrongGuesses = 0;

        float elapsed = 0f;

        ui?.SetLives(lives);
        ui?.SetTimer(elapsed);

        while (lives > 0 && !puzzle.IsSolved)
        {
            elapsed += Time.deltaTime;
            ui?.SetTimer(elapsed);

            string typed = Input.inputString;
            if (!string.IsNullOrEmpty(typed))
            {
                foreach (var ch in typed)
                {
                    if (!char.IsLetter(ch)) continue;

                    char lower = char.ToLower(ch);
                    if (puzzle.RevealLetter(lower))
                    {
                        ui?.ShowWord(GetMasked(puzzle));
                    }
                    else
                    {
                        wrongGuesses++;
                        lives--;
                        ui?.SetLives(lives);
                    }

                    MaybeShowHint(puzzle, currentDifficulty, wrongGuesses);

                    if (puzzle.IsSolved || lives <= 0) break;
                }
            }

            yield return null;
        }

        ui = FindObjectOfType<GallowsUI>();

        if (ui != null)
        {
            var panel = FindObjectOfType<Panel>();
            panel?.SetFeedback(lives);

            ui.ShowEndMenu();

            yield return new WaitUntil(() => ui != null && (ui.continueRequested || ui.exitRequested));

            if (ui.continueRequested)
            {
                ui.HideEndMenu();
                StartGame(currentDifficulty);
                yield break;
            }
            else if (ui.exitRequested)
            {
                ui.HideEndMenu();
                ui.HideTimer();
                ui.HideHint();
                ui.ShowWord(string.Empty);

                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

                yield break;
            }
        }
        else
        {
            Debug.LogWarning("Gallows: GallowsUI not found when showing end menu.");
        }
    }

    public static void MaybeShowHint(WordPuzzle puzzle, string difficulty, int wrongGuesses)
    {
        if (hintShown || puzzle == null) return;
        if (!hintThresholdByDifficulty.TryGetValue(difficulty.ToLower(), out var threshold))
            threshold = 3;

        if (wrongGuesses >= threshold)
        {
            ShowHint(puzzle);
            hintShown = true;
        }
    }

    private static void ShowHint(WordPuzzle puzzle)
    {
        var uiObj = instance?.ui;
        uiObj?.ShowHint(puzzle.Hint);
    }

    private static List<WordPuzzle> LoadWordsFromFile(string difficulty)
    {
        return new List<WordPuzzle>();
    }

    private static void SaveWordsToFile(List<WordPuzzle> words, string difficulty)
    {
    }

    private string GetMasked(WordPuzzle p) => string.Concat(p.Word.Select(c => p.IsRevealed(c) ? c : '_'));

    public class WordPuzzle
    {
        public string Word { get; }
        public string Hint { get; }

        private readonly HashSet<char> revealed = new HashSet<char>();

        public WordPuzzle(string word, string hint)
        {
            Word = word.ToLowerInvariant();
            Hint = hint;
        }

        public bool RevealLetter(char c)
        {
            c = char.ToLower(c);
            if (Word.Contains(c))
            {
                revealed.Add(c);
                return true;
            }
            return false;
        }

        public bool IsRevealed(char c) => revealed.Contains(char.ToLower(c));
        public bool IsSolved => Word.All(ch => revealed.Contains(ch));
    }
}