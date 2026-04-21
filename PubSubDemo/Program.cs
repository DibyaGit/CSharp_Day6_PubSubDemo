namespace PubSubDemo
{
    // Article class to hold article data
    public class Article
    {
        public string Topic { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishedDate { get; set; }
    }

    // NewsAgency class - Publisher
    public class NewsAgency
    {
        private List<Reader> subscribers = new List<Reader>();

        public void Subscribe(Reader reader)
        {
            subscribers.Add(reader);
            Console.WriteLine($"{reader.Name} subscribed to news updates.\n");
        }

        public void Unsubscribe(Reader reader)
        {
            subscribers.Remove(reader);
            Console.WriteLine($"{reader.Name} unsubscribed from news updates.\n");
        }

        public void PublishArticle(Article article)
        {
            Console.WriteLine($"[NEWS AGENCY] Publishing article on {article.Topic}: \"{article.Title}\"");
            Console.WriteLine($"Content: {article.Content}\n");

            foreach (var subscriber in subscribers)
            {
                subscriber.ReceiveArticle(article);
            }
            Console.WriteLine("-----------------------------------\n");
        }
    }

    // Reader class - Subscriber
    public class Reader
    {
        public string Name { get; set; }
        public List<string> InterestedTopics { get; set; }

        public Reader(string name, List<string> topics)
        {
            Name = name;
            InterestedTopics = topics;
        }

        public void ReceiveArticle(Article article)
        {
            if (InterestedTopics.Contains(article.Topic))
            {
                Console.WriteLine($"[{Name}] Received article on {article.Topic}: {article.Title}");
            }
            else
            {
                Console.WriteLine($"[{Name}] Ignored article on {article.Topic} (not interested)");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Create the publisher (NewsAgency)
            NewsAgency newsAgency = new NewsAgency();

            // Create subscribers (Readers) with their interested topics
            Reader reader1 = new Reader("Rajesh", new List<string> { "Sports", "Entertainment" });
            Reader reader2 = new Reader("Priya", new List<string> { "Politics", "Entertainment" });
            Reader reader3 = new Reader("Arjun", new List<string> { "Sports", "Politics" });

            // Subscribe readers to news updates
            newsAgency.Subscribe(reader1);
            newsAgency.Subscribe(reader2);
            newsAgency.Subscribe(reader3);

            // Publish articles on different topics
            Article article1 = new Article
            {
                Topic = "Sports",
                Title = "India wins Cricket World Cup",
                Content = "India has won the cricket world cup after an amazing performance.",
                PublishedDate = DateTime.Now
            };
            newsAgency.PublishArticle(article1);

            Article article2 = new Article
            {
                Topic = "Politics",
                Title = "New Government Policy Announced",
                Content = "The government has announced a new policy for infrastructure development.",
                PublishedDate = DateTime.Now
            };
            newsAgency.PublishArticle(article2);

            Article article3 = new Article
            {
                Topic = "Entertainment",
                Title = "Bollywood Movie Breaks Box Office Records",
                Content = "A new Bollywood movie has broken all box office records.",
                PublishedDate = DateTime.Now
            };
            newsAgency.PublishArticle(article3);

            Article article4 = new Article
            {
                Topic = "Technology",
                Title = "New AI Technology Released",
                Content = "A breakthrough in artificial intelligence technology has been announced.",
                PublishedDate = DateTime.Now
            };
            newsAgency.PublishArticle(article4);

            // Unsubscribe a reader
            Console.WriteLine("Unsubscribing Rajesh...\n");
            newsAgency.Unsubscribe(reader1);

            // Publish another article after unsubscription
            Article article5 = new Article
            {
                Topic = "Sports",
                Title = "India wins Tennis Championship",
                Content = "Indian player wins the international tennis championship.",
                PublishedDate = DateTime.Now
            };
            newsAgency.PublishArticle(article5);
        }
    }
}
