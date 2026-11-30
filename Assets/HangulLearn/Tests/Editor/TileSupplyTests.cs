using System.Collections.Generic;
using HangulLearn;
using NUnit.Framework;

public class TileSupplyTests
{
    // 기대값은 두벌식 키 입력 순서 기준 (꽃: ㄱ,ㄱ,ㅗ,ㅊ)
    [Test]
    public void PiecesFor_ReturnsAllPiecesWithoutLimit()
    {
        List<char> pieces = TileSupply.PiecesFor("꽃");
        CollectionAssert.AreEqual(new List<char> { 'ㄱ', 'ㄱ', 'ㅗ', 'ㅊ' }, pieces);
    }
}
