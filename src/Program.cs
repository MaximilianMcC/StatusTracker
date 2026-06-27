using DisCatSharp;
using DisCatSharp.Enums;

class Program
{
	public static void Main(string[] args)
	{
		MainAsync().GetAwaiter().GetResult();
	}

	public static async Task MainAsync()
	{
		// Read the token from the config file
		string token = File.ReadAllText("./config.txt");

		// Create the bot
		DiscordClient bot = new DiscordClient(new DiscordConfiguration()
		{
			// Test bot
			Token = token,
			TokenType = TokenType.Bot,
			Intents = DiscordIntents.AllUnprivileged | DiscordIntents.MessageContent
		});

		bot.MessageCreated += async (sender, e) =>
		{
			if (e.Message.Content.ToLower().StartsWith("ping"))
			{
				await e.Message.RespondAsync("Pong!");
			}
		};

		// Start the bot and run it for ever
		await bot.ConnectAsync();
		await Task.Delay(-1);
	}
}