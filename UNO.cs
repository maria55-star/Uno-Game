using System;
using System.Collections.Generic;
using System.Linq;

enum CardColor { Red, Yellow, Green, Blue, Wild }
enum CardType { Number, Skip, Reverse, DrawTwo, Wild, WildDrawFour }

class Card {
    public CardColor color { get; private set; }
    public CardType type { get; private set; }
    public int number { get; private set; }
    
    public Card(CardColor color, CardType type, int number = 0){
        this.color = color;
        this.type = type;
        this.number = number;
    }
    
    public void SetColor(CardColor color){
        this.color = color;
    }
    
    public int ScoreValue(){
        if(type == CardType.Number) return number;
        if(type == CardType.Wild || type == CardType.WildDrawFour) return 50;
        return 20;
    }
    
    public override string ToString(){
        return type switch {
            CardType.Number => $"{color} {number}",
            CardType.Skip => $"{color} Skip",
            CardType.Reverse => $"{color} Reverse",
            CardType.DrawTwo => $"{color} +2",
            CardType.Wild => $"Wild",
            CardType.WildDrawFour => $"Wild +4",
            _ => "Unknown"
        };
    }
}

class Player {
    public string name { get; }
    public List<Card> hand = new List<Card>();
    public int points { get; set; }
    
    public Player(string name){
        this.name = name;
    }
}

class Deck {
    private List<Card> cards = new List<Card>();
    private Random rnd = new Random();
    
    public Deck(){
        Build();
        Shuffle();
    }
    
    void Build(){
        CardColor[] colors = { CardColor.Red, CardColor.Yellow, CardColor.Green, CardColor.Blue };
        
        // pentru fiecare culoare, intr un pachet sunt:
        foreach(var color in colors){
            // o carte 0
            cards.Add(new Card(color, CardType.Number, 0));
            
            // doua carti 1-9
            for(int i=1; i<=9; i++){
                cards.Add(new Card(color, CardType.Number, i));
                cards.Add(new Card(color, CardType.Number, i));
            }
            
            // doua carti skip, reverse, draw two
            cards.Add(new Card(color, CardType.Skip));
            cards.Add(new Card(color, CardType.Skip));
            
            cards.Add(new Card(color, CardType.Reverse));
            cards.Add(new Card(color, CardType.Reverse));
            
            cards.Add(new Card(color, CardType.DrawTwo));
            cards.Add(new Card(color, CardType.DrawTwo));
        }
        
        // pe langa culori: 4 wild, 4 wild +4
        for(int i=0; i<4; i++){
            cards.Add(new Card(CardColor.Wild, CardType.Wild));
            cards.Add(new Card(CardColor.Wild, CardType.WildDrawFour));
        }
    }
    
    void Shuffle(){
        for(int i=0; i<cards.Count; i++){
            // index random pt pozitiile ramase
            int r = i + rnd.Next(cards.Count - i);
            // swap
            Card aux = cards[r];
            cards[r] = cards[i];
            cards[i] = aux;
        }
    }
    
    public Card Draw(){
        // luam ultima carte
        Card c = cards[cards.Count - 1];
        // o scoatem din pachet
        cards.RemoveAt(cards.Count - 1);
        return c;
    }
    
    public int Count(){
        return cards.Count;
    }
}

class UnoGame {
    public List<Player> players;
    public Deck deck;
    public List<Card> discard = new List<Card>();
    
    int current;
    int direction = 1;
    int pendingDraw = 0;
    bool skip = false;
    
    Random rnd = new Random();
    
    public UnoGame(string[] names){
        players = names.Select(n => new Player(n)).ToList();
    }
    
    public void Play(){
        
        while(!HasWinner500()){
            
            int direction = 1;
            int pendingDraw = 0;
            bool skip = false;

            Setup();
        
            Console.WriteLine("\n---------------------------------------------");
            Console.WriteLine("Runda noua!");
            Console.WriteLine($"Cartea de jos: {discard[discard.Count - 1]}");
            Console.WriteLine("---------------------------------------------");
            
            while(true){
                Player p = players[current];
                
                if(skip){
                    Console.WriteLine($"Skip {p.name}");
                    skip = false;
                    Next();
                    continue;
                }
                
                if(pendingDraw > 0){
                    Console.WriteLine($"{p.name} trage {pendingDraw} carti");
                    for(int i=0; i<pendingDraw; i++){
                        p.hand.Add(deck.Draw());
                    }
                    pendingDraw = 0;
                    Next();
                    continue;
                }
                
                Card playable = p.hand.FirstOrDefault(c => CanPlay(c));
                
                if(playable == null){
                    Console.WriteLine($"{p.name} nu poate juca, trage o carte");
                    p.hand.Add(deck.Draw());
                } else{
                    p.hand.Remove(playable);
                    PlayCard(playable);
                    Console.WriteLine($"{p.name} joaca {playable}");
                }
                
                if(p.hand.Count == 1){
                    Console.WriteLine($"{p.name}: Uno!");
                }
                
                if(p.hand.Count == 0){
                    EndRound(p);
                    break;
                }
                
                Next();
            }
            
            Console.WriteLine("\n----- Scor dupa runda: -----");
            foreach(var p in players){
                Console.WriteLine($"{p.name}: {p.points} puncte");
            }
        }
        
        Player winner = players.OrderByDescending(p => p.points).First();
        Console.WriteLine($"\nCastigator: {winner.name} cu {winner.points} puncte!");
    }
    
    private bool HasWinner500(){
        foreach (var p in players)
            if (p.points >= 500)
                return true;
        return false;
    }
    
    private void Setup(){
        deck = new Deck();
        discard.Clear();
        
        foreach(var p in players){
            p.hand.Clear();
            for(int i=0; i<7; i++){
                p.hand.Add(deck.Draw());
            }
        }
        
        discard.Add(deck.Draw());
        current = rnd.Next(players.Count);
    }
    
    private bool CanPlay(Card c){
        Card top = discard[discard.Count - 1];
        
        if (c.type == CardType.Wild || c.type == CardType.WildDrawFour)
            return true;

        if (c.color == top.color)
            return true;

        if (c.type == CardType.Number && top.type == CardType.Number)
            return c.number == top.number;

        if (c.type == top.type && c.type != CardType.Number)
            return true;

        return false;
    }
    
    private void PlayCard(Card c){
        if (c.type == CardType.Wild || c.type == CardType.WildDrawFour){
            c.SetColor(RandomColor());
        }
            
        discard.Add(c);
        
        if (c.type == CardType.Skip) skip = true;
        if (c.type == CardType.Reverse) direction *= -1;
        if (c.type == CardType.DrawTwo) pendingDraw += 2;
        if (c.type == CardType.WildDrawFour) pendingDraw += 4;
    }
    
    private CardColor RandomColor(){
        CardColor[] colors = { CardColor.Red, CardColor.Yellow, CardColor.Green, CardColor.Blue };
        return colors[rnd.Next(4)];
    }
    
    private void Next(){
        current = (current + direction + players.Count) % players.Count;
    }
    
    private void EndRound(Player winner){
        int score = players
            .Where(p => p != winner)
            .SelectMany(p => p.hand)
            .Sum(c => c.ScoreValue());

        winner.points += score;
        Console.WriteLine($"\n{winner.name} castiga runda si primeste {score} puncte");
    }
}

class Program{
    public static void Main(){
        UnoGame game = new UnoGame(new[] { "Maria", "Diana", "Catalina", "Isabela", "Marian" });
        game.Play();
    }
}