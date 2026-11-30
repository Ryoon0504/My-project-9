using System.Collections.Generic;
using HangulLearn;
using NUnit.Framework;

public class HangulCoreTests
{
    [Test]
    public void Compose_ReturnsExpectedSyllable()
    {
        Assert.IsTrue(HangulCore.TryCompose(new Syllable('ㄱ', 'ㅏ'), out char ga));
        Assert.AreEqual('가', ga);

        Assert.IsTrue(HangulCore.TryCompose(new Syllable('ㅂ', 'ㅏ', 'ㅇ'), out char bang));
        Assert.AreEqual('방', bang);

        Assert.IsTrue(HangulCore.TryCompose(new Syllable('ㅎ', 'ㅏ', 'ㄴ'), out char han));
        Assert.AreEqual('한', han);
    }

    [Test]
    public void Compose_RejectsUnknownJamo()
    {
        Assert.IsFalse(HangulCore.TryCompose(new Syllable('x', 'ㅏ'), out _));
        Assert.IsFalse(HangulCore.TryCompose(new Syllable('ㄱ', 'ㄱ'), out _));
    }

    [Test]
    public void Decompose_Then_Compose_RoundTripsAllSyllables()
    {
        for (char c = '\uAC00'; c <= '\uD7A3'; c++)
        {
            Assert.IsTrue(HangulCore.TryDecompose(c, out Syllable s));
            Assert.IsTrue(HangulCore.TryCompose(s, out char back));
            Assert.AreEqual(c, back);
        }
    }

    [Test]
    public void Judge_AcceptsSameSyllablesRegardlessOfFrame()
    {
        // 같은 자모 값이라면 어느 칸에서 만들었는지와 관계없이 같은 결과여야 한다.
        var frameA = new List<Syllable> { new Syllable('ㄱ', 'ㅏ'), new Syllable('ㅂ', 'ㅏ', 'ㅇ') };
        var frameB = new List<Syllable> { new Syllable('ㄱ', 'ㅏ', '\0'), new Syllable('ㅂ', 'ㅏ', 'ㅇ') };

        Assert.IsTrue(HangulCore.Judge("가방", frameA).IsCorrect);
        Assert.IsTrue(HangulCore.Judge("가방", frameB).IsCorrect);
    }

    [Test]
    public void Judge_ReportsFirstWrongSyllable()
    {
        var built = new List<Syllable> { new Syllable('ㄴ', 'ㅏ'), new Syllable('ㅂ', 'ㅏ', 'ㅇ') };
        JudgeResult r = HangulCore.Judge("가방", built);

        Assert.IsFalse(r.IsCorrect);
        Assert.AreEqual(0, r.WrongIndex);
    }

    [Test]
    public void Judge_RejectsWrongLength()
    {
        var built = new List<Syllable> { new Syllable('ㄱ', 'ㅏ') };
        JudgeResult r = HangulCore.Judge("가방", built);

        Assert.IsFalse(r.IsCorrect);
        Assert.AreEqual(-1, r.WrongIndex);
    }
}
