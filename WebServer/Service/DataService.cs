using Data;
using Microsoft.EntityFrameworkCore;
using shared.Model;

namespace WebServer.Service;

    public class DataService
    {
        private PostContext db { get; }

        public DataService(PostContext db)
        {
            this.db = db;
        }
        public void SeedData()
        {
            if (!db.Posts.Any())
            {
                var rnd = new Random(1);
                var authors = new[] { "Kristian","Søren","Mette","Ida","Jonas","Fatima","Noah","Alma","Oliver","Freja" };
                var baseUrls = new[]
                {
                    "https://sport.tv2.dk/fodbold/2025-10-12-saadan-kommer-danmark-til-vm",
                    "https://www.dr.dk/nyheder/folk-staar-i-koe-blive-en-del-af-usa-s-berygtede-immigrationshaer",
                    "https://www.bt.dk/royale/meghan-markle-delte-video-taet-paa-prinsesse-dianas-doedssted-jeg-formoder-at-harry-er-ekstremt-vred",
                    "https://www.bt.dk/int.-kendte/usaedvanligt-nyt-kendispar-defaar-os-virkelig-til-at-spaerre-oejnene-op"
                };
                
                var titles = new[]
                {
                    "Kommer Danmark til VM? Her er alle scenarierne 🇩🇰⚽",
                    "Folk står i kø for at komme ind i USA’s berygtede immigrationshær 😬",
                    "Meghan Markle deler video tæt på Dianas dødssted 😳 Harry må være rasende",
                    "Nyt kendispar får nettet til at gå amok 😅 ingen så den komme!"
                };
                
                var bodies = new[]
                {
                    "Jeg håber virkelig vi kvalificerer os denne gang. Det er næsten for vildt at tænke på, hvor meget det betyder for holdet og fansene. Hvis Hjulmand bare får styr på midtbanen, så tror jeg faktisk vi klarer den. 🇩🇰⚽",
                    "Det er så absurd og tragisk på samme tid. Folk står i kø for et system, der nærmest mishandler dem. Det siger alt om, hvor desperat mange er – og hvor fucked up USA’s immigration egentlig er. 😞",
                    "Wow… det der virker totalt ufølsomt. Selv hvis det ikke var med vilje, burde hun vide bedre. Diana var hans mor – det her må ramme Harry hårdt. 🤦‍♀️",
                    "Haha, jeg havde aldrig set *det* par komme 😅 Kendisser mixer på de mest random måder – men hey, hvis de er glade, hvorfor ikke?"
                };

                // 50 datoer: i dag minus 49 dage … til i dag (kl. 00:00:00)
                var start = DateTime.Today.AddDays(-49);

                var posts = Enumerable.Range(0, 10).Select(i => new Post
                {
                    Forfatter = authors[i % authors.Length],
                    Title = titles[i % titles.Length],
                    Content = bodies[i % bodies.Length],
                    Url       = $"{baseUrls[i % baseUrls.Length]}?seed={i + 1}", // gør URL'erne unikke
                    CreatedAt = start.AddDays(i), // kun dato (midnat)
                    Upvotes   = rnd.Next(0, 101),
                    Downvotes = rnd.Next(0, 101)
                }).ToList();

                db.Posts.AddRange(posts);
                db.SaveChanges();
            }
        }
        
        // Hent alle posts (med comments)
        public List<Post> GetPosts()
        {
            return db.Posts
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
        }

        // Hent ét post (med comments)
        public Post? GetPost(int id)
        {
            return db.Posts.Include(p => p.Comments).FirstOrDefault(p => p.PostId == id);
        }

        // Hent comments for et givent post
        public List<Comment> GetComments(int postId)
        {
            return db.Comments.Where(c => c.PostId == postId).ToList();
        }

        // Hent ét comment
        public Comment? GetComment(int id)
        {
            return db.Comments.FirstOrDefault(c => c.CommentId == id);
        }

        // Opret et post (returtekst beholdes for minimal ændring)
        public Post CreatePost(string forfatter, string url, string title, string content, int upvotes, int downvotes)
        {
            var post = new Post
            {
                Url = url,
                Title = title,
                Content = content,
                Forfatter = forfatter,
                Upvotes = upvotes,
                Downvotes = downvotes,
                CreatedAt = DateTime.UtcNow
            };

            db.Posts.Add(post);
            db.SaveChanges();
            return post;  // ✅ Returnerer Post objektet
        }
        public Comment CreateComment(string text, int postId, string  forfatter, int upvotes, int downvotes )
        {
            var post = db.Posts.FirstOrDefault(p => p.PostId == postId);
            if (post == null) return null;

            var comment = new Comment 
            { 
                Text =  text, 
                PostId = postId,
                Forfatter =  forfatter,
                Upvotes = upvotes,
                Downvotes = downvotes,
            };
    
            db.Comments.Add(comment);
            db.SaveChanges();
            return comment;
        }

        public async Task<Post?>UpvotePost(int id)
        {
            var post = db.Posts.FirstOrDefault(p => p.PostId == id);
            if (post == null) return null;

            post.Upvotes++;
            await db.SaveChangesAsync();
            return post;
        }

        public async Task<Post?> DownvotePost(int id)
        {
            var post = db.Posts.FirstOrDefault(p => p.PostId == id);
            if (post is null) return null;

            post.Downvotes++;
            await db.SaveChangesAsync();
            return post;
        }

        
        public async Task<Comment?> UpvoteComment(int postId, int commentId)
        {
            var comment = db.Comments.FirstOrDefault(c => c.PostId == postId && c.CommentId == commentId);
            if (comment is null) return null;

            comment.Upvotes++;
            await db.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment?> DownvoteComment( int postId, int commentId )
        {
            var comment = db.Comments.FirstOrDefault(c => c.PostId == postId && c.CommentId == commentId);
            if (comment == null) return null;

            comment.Downvotes++;
            await db.SaveChangesAsync();
            return comment;
        }
        
        
    }