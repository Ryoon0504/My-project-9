using System.Collections.Generic;
using HangulLearn;
using NUnit.Framework;

public class WordTableTests
{
    [Test]
    public void Table_HasFirstStageSize()
    {
        Assert.That(WordTable.All.Count, Is.InRange(20, 30));
    }

    [Test]
    public void Table_WordsAreUnique()
    {
        var seen = new HashSet<string>();
        foreach (WordEntry e in WordTable.All)
            Assert.IsTrue(seen.Add(e.Word), $"중복 단어: {e.Word}");
    }

    [Test]
    public void Table_JamoMatchesKeyboardRule()
    {
        foreach (WordEntry e in WordTable.All)
            Assert.AreEqual(e.Jamo, JamoSequence.Of(e.Word), $"자모 순서 불일치: {e.Word}");
    }
}
