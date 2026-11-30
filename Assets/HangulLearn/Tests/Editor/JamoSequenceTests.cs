using System.Collections.Generic;
using HangulLearn;
using NUnit.Framework;

public class JamoSequenceTests
{
    // 기대값은 두벌식 키 입력 순서 기준 (꽃: ㄱ,ㄱ,ㅗ,ㅊ / 사과: ㅅ,ㅏ,ㄱ,ㅗ,ㅏ / 닭: ㄷ,ㅏ,ㄹ,ㄱ)
    [Test]
    public void Of_FollowsKeyboardInputOrder()
    {
        Assert.AreEqual("ㄱㄱㅗㅊ", JamoSequence.Of("꽃"));
        Assert.AreEqual("ㅅㅏㄱㅗㅏ", JamoSequence.Of("사과"));
        Assert.AreEqual("ㄷㅏㄹㄱ", JamoSequence.Of("닭"));
    }

    [Test]
    public void Judge_AcceptsExactOrder()
    {
        var placed = new List<char> { 'ㄱ', 'ㄱ', 'ㅗ', 'ㅊ' };
        Assert.IsTrue(JamoSequence.Judge("꽃", placed).IsCorrect);
    }

    [Test]
    public void Judge_RejectsWrongOrderAtFirstDifference()
    {
        var placed = new List<char> { 'ㄱ', 'ㅗ', 'ㄱ', 'ㅊ' };
        JudgeResult r = JamoSequence.Judge("꽃", placed);

        Assert.IsFalse(r.IsCorrect);
        Assert.AreEqual(1, r.WrongIndex);
    }

    [Test]
    public void Judge_RejectsWrongCount()
    {
        var placed = new List<char> { 'ㄱ', 'ㄱ', 'ㅗ' };
        JudgeResult r = JamoSequence.Judge("꽃", placed);

        Assert.IsFalse(r.IsCorrect);
        Assert.AreEqual(-1, r.WrongIndex);
    }
}
