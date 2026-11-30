using System.Collections.Generic;

namespace HangulLearn
{
    // 계획서 3.4: 단어마다 필요한 조각을 공급한다. 1차는 조각 수 제한이 없다.
    // 나중에 제한을 두려면 이 클래스만 고치면 된다.
    public static class TileSupply
    {
        public static List<char> PiecesFor(string word)
        {
            return new List<char>(JamoSequence.Of(word));
        }
    }
}
