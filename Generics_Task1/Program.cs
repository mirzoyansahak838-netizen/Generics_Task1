namespace Generics_Task1;

class Program
{
    public sealed class Leaderboard<T> where T : IComparable<T>
    {
        public int Count { get; }
        public List<T> _top { get; set; } = new List<T>();

        public Leaderboard(int capacity)
        {
            Count = capacity;
        }

        public bool TryGetBest(out T best)
        {
            best = default(T);
            if (_top.Count == 0)
                return false;
            else
            {
                best = _top[0];
                return true;
            }
        } // false and default(T) when empty

        public List<T> GetTop()
        {
            return new List<T>(_top);
        }

        public void Add(T item)
        {
            for (int i = 0; i < _top.Count; i++)
            {
                if (item.CompareTo(_top[i]) > 0)
                {
                    _top.Insert(i, item);
                    if(_top.Count > Count-1){
                        _top.RemoveAt(_top.Count - 1);}
                    return;
                }
            }
            if (_top.Count < Count)
            {
                _top.Add(item);
            }
        }
    } // keeps items from biggest to smallest; when full, the smallest falls out

    public class Player : IComparable<Player>
    {
        public string _name { get; }
        public int _score { get; }  
        public Player(string name, int score)
        {
            _name = name;
            _score = score;
        }
        public override string ToString() => $"{_name} {_score}";
        public  int CompareTo(Player? other)
        {
            if (other == null)
                return 1;
            return _score.CompareTo(other._score);
        }
        
    }





    static void Main(string[] args)
    {
        Leaderboard<int> scores = new Leaderboard<int>(3);
        Console.WriteLine($"{scores.TryGetBest(out int none)} {none}");
        foreach (int score in new int[] { 40, 95, 10, 70, 95, 5 })
        {
            scores.Add(score);
        }

        Console.WriteLine(string.Join(", ", scores.GetTop()));
        
        Leaderboard<Player> top = new Leaderboard<Player>(2);
        top.Add(new Player("Arman", 80));
        top.Add(new Player("Ani", 120));
        top.Add(new Player("Mane", 100));
        top.Add(new Player("Bob", 120));
        Console.WriteLine(string.Join(", ", top.GetTop()));
        top.TryGetBest(out Player best);
        Console.WriteLine($"best: {best}, count: {top.Count}");
    }

}