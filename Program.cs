using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

var db = new DataContext();
var blogQuery = db.Blogs.OrderBy(b => b.BlogId);
var postQuery = db.Posts.OrderBy(p => p.PostId);

do
{
    // display choices to user
    Console.WriteLine("1) Display All Blogs");
    Console.WriteLine("2) Add Blog");
    Console.WriteLine("3) Create Post");
    Console.WriteLine("4) Display Posts");
    Console.WriteLine("Enter to quit");

    // input selection
    string? choice = Console.ReadLine();
    logger.Info("User choice: {Choice}", choice);

    if (choice == "1")
    {
        // Display all Blogs from the database
        Console.WriteLine("All blogs in the database:");
        foreach (var item in blogQuery)
        {
            Console.WriteLine(item.Name);
        }
    }
    else if (choice == "2")
    {
        Console.Write("Enter a name for a new Blog: ");
        var name = Console.ReadLine();

        var blog = new Blog { Name = name };

        db.AddBlog(blog);
        logger.Info("Blog added - {name}", name);
    }
    else if (choice == "3")
    {
        // Display logs and gather user input
        Console.WriteLine("Select the blog you would like to post to:");
        foreach (var item in blogQuery)
        {
            Console.WriteLine(item.BlogId + ") " + item.Name);
        }
        string? entry = Console.ReadLine();

        // Check if user entered a number
        if (int.TryParse(entry, out int numEntry))
        {
            int blogid = 0;
            var blog = new Blog();

            // Find matching blog id 
            foreach (var item in blogQuery)
            {
                if (item.BlogId == numEntry)
                {
                    blog = item;
                    blogid = item.BlogId;
                }
            }

            if (blogid == 0)
            {
                logger.Error("There are no blogs saved with that Id");
            }
            else
            {
                // Gather post content
                Console.WriteLine("Enter the Post Title:");
                string? postTitle = Console.ReadLine();

                Console.WriteLine("Enter the Post Content:");
                string? postContent = Console.ReadLine();

                // Create Post object
                var post = new Post{ Title = postTitle, Content = postContent, Blog = blog, BlogId = blog.BlogId};

                // Add object to database
                db.AddPost(post);
            }
        }
        else
        {
            logger.Error("Invalid Blog Id");
        }

    }
    if (choice == "4")
    {
        // Display all Blogs from the database
        Console.WriteLine("Select the blog's posts to display:\n0) Posts from all blogs");
        foreach (var item in blogQuery)
        {
            Console.WriteLine(item.BlogId + ") Posts from " + item.Name);
        }

        // Gather user input
        string? entry = Console.ReadLine();

        // Grab posts
        if (entry == "0")
        {
            Console.WriteLine(postQuery.Count() + " post(s) returned");
            foreach (var item in postQuery)
            {
                Console.WriteLine("Blog: " + item.Blog.Name + "\nTitle: " + item.Title + "\nContent: " + item.Content);
            }
        }
        else
        {
            if (int.TryParse(entry, out int numEntry))
            {
                Console.WriteLine(postQuery.Where(p => p.BlogId == numEntry).Count() + " post(s) returned");
                foreach (var item in postQuery.Where(p => p.BlogId == numEntry))
                {
                    Console.WriteLine("Blog: " + item.Blog.Name + "\nTitle: " + item.Title + "\nContent: " + item.Content);
                }
            }
            else
            {
                logger.Error("Invalid option");
            }
        }
    }
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }

} while (true);

logger.Info("Program ended");