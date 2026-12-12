using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class GrueCommandTests
{
	private static string Play(params string[] commands)
	{
		TextWriter originalOut = Console.Out;
		TextReader originalIn = Console.In;
		using StringWriter output = new StringWriter();
		using StringReader input = new StringReader(string.Join(Environment.NewLine, commands) + Environment.NewLine);

		try
		{
			Console.SetOut(output);
			Console.SetIn(input);
			Program.Main();
		}
		finally
		{
			Console.SetOut(originalOut);
			Console.SetIn(originalIn);
		}

		return output.ToString();
	}

	[Fact]
	public void Treasure_LockedThenReleasedAndTakenEndsGameInVictory()
	{
		string output = Play(
			"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
			"GO SOUTH", "OPEN IRON DOOR", "GO EAST", "TAKE WEAPON",
			"INTERACT LEVER", "GO NORTH", "GO EAST", "TAKE POTION",
			"USE POTION", "USE WEAPON ON GOBLIN", "GO EAST", "OPEN TREASURE CHEST",
			"TAKE TREASURE", "TAKE CHEST KEY", "OPEN TREASURE CHEST",
			"LOOK", "TAKE TREASURE", "QUIT");

		int locked = output.IndexOf("The Treasure Chest is locked. You need its key.", StringComparison.Ordinal);
		int earlyTake = output.IndexOf("There is no TREASURE in Inner Hall.", StringComparison.Ordinal);
		int released = output.IndexOf("The Treasure is now in Inner Hall.", StringComparison.Ordinal);
		Assert.True(released >= 0);
		int listed = output.IndexOf("  Items: Treasure", released, StringComparison.Ordinal);
		int taken = output.IndexOf("You take the Treasure.", released, StringComparison.Ordinal);
		int victory = output.IndexOf("You recovered the Treasure. Victory!", StringComparison.Ordinal);

		Assert.True(locked >= 0);
		Assert.True(earlyTake > locked);
		Assert.True(released > earlyTake);
		Assert.True(listed > released);
		Assert.True(taken > listed);
		Assert.True(victory > taken);
		Assert.Equal(victory, output.LastIndexOf("You recovered the Treasure. Victory!", StringComparison.Ordinal));
		Assert.DoesNotContain("You leave the dungeon.", output);
		Assert.DoesNotContain("A Grue devours you.", output);
	}

	[Fact]
	public void Treasure_OpeningWithoutTakeDoesNotWin()
	{
		string output = Play(
			"GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
			"GO SOUTH", "OPEN IRON DOOR", "GO EAST", "TAKE WEAPON",
			"INTERACT LEVER", "GO NORTH", "USE WEAPON ON GOBLIN", "GO EAST",
			"TAKE CHEST KEY", "OPEN TREASURE CHEST", "LOOK", "QUIT");

		Assert.Contains("The Treasure is now in Inner Hall.", output);
		Assert.Contains("  Items: Treasure", output);
		Assert.DoesNotContain("You recovered the Treasure. Victory!", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	[Fact]
	public void Open_UnsafeWellFormedAttemptInDarknessIsInterrupted()
	{
		string fatal = Play("GO EAST", "GO NORTH", "OPEN TREASURE CHEST", "QUIT");
		Assert.Contains("A Grue devours you.", fatal);
		Assert.DoesNotContain("There is no TREASURE CHEST to open", fatal);
		Assert.DoesNotContain("You leave the dungeon.", fatal);

		string malformed = Play("GO EAST", "GO NORTH", "OPEN", "GO SOUTH", "QUIT");
		Assert.Contains("Use OPEN followed by an object name.", malformed);
		Assert.Contains("You move SOUTH to Gallery.", malformed);
		Assert.DoesNotContain("A Grue devours you.", malformed);
		Assert.Contains("You leave the dungeon.", malformed);
	}
}