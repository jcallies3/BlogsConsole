using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

var db = new DataContext();
var query = db.Blogs.OrderBy(b => b.BlogId);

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
        foreach (var item in query)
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
        Console.WriteLine("Select the blog you would like to post to:");
        foreach (var item in query)
        {
            Console.WriteLine(item.BlogId + ") " + item.Name);
        }

        string? entry = Console.ReadLine();
        if (int.TryParse(entry, out int numEntry))
        {
            int blogid = 0;

            foreach (var item in query)
            {
                if (item.BlogId == numEntry)
                {
                    blogid = item.BlogId;
                }
            }

            if (blogid == 0)
            {
                logger.Error("There are no blogs saved with that Id");
            }
        }
        else
        {
            logger.Error("Invalid Blog Id");
        }

    }
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }

} while (true);

logger.Info("Program ended");