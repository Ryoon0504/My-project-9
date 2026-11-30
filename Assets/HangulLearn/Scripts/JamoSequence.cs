using System.Collections.Generic;
using System.Text;

namespace HangulLearn
{
    // 두벌식 키보드 입력 순서로 자모 조각을 만든다. 쌍자음·복합모음·겹받침은 두 조각으로 나눈다.
    public static class JamoSequence
    {
        static readonly Dictionary<char, string> Split = new Dictionary<char, string>
        {
            ['ㄲ'] = "ㄱㄱ", ['ㄸ'] = "ㄷㄷ", ['ㅃ'] = "ㅂㅂ", ['ㅆ'] = "ㅅㅅ", ['ㅉ'] = "ㅈㅈ",
            ['ㅘ'] = "ㅗㅏ", ['ㅙ'] = "ㅗㅐ", ['ㅚ'] = "ㅗㅣ", ['ㅝ'] = "ㅜㅓ", ['ㅞ'] = "ㅜㅔ", ['ㅟ'] = "ㅜㅣ", ['ㅢ'] = "ㅡㅣ",
            ['ㄳ'] = "ㄱㅅ", ['ㄵ'] = "ㄴㅈ", ['ㄶ'] = "ㄴㅎ", ['ㄺ'] = "ㄹㄱ", ['ㄻ'] = "ㄹㅁ", ['ㄼ'] = "ㄹㅂ",
            ['ㄽ'] = "ㄹㅅ", ['ㄾ'] = "ㄹㅌ", ['ㄿ'] = "ㄹㅍ", ['ㅀ'] = "ㄹㅎ", ['ㅄ'] = "ㅂㅅ",
        };

        // 단어를 자모 조각 순서로 바꾼다. 예: 꽃 → ㄱㄱㅗㅊ
        public static string Of(string word)
        {
            var sb = new StringBuilder();
            foreach (char c in word)
            {
                if (!HangulCore.TryDecompose(c, out Syllable s)) continue;
                Append(sb, s.Initial);
                Append(sb, s.Medial);
                Append(sb, s.Final);
            }
            return sb.ToString();
        }

        // 배치된 조각 순서가 목표 단어의 조각 순서와 완전히 같을 때만 정답이다.
        public static JudgeResult Judge(string target, IReadOnlyList<char> placed)
        {
            string expected = Of(target);
            if (placed.Count != expected.Length)
                return new JudgeResult(false, -1, $"조각 수가 다릅니다. 필요 {expected.Length}개, 현재 {placed.Count}개");

            for (int i = 0; i < expected.Length; i++)
            {
                if (placed[i] != expected[i])
                    return new JudgeResult(false, i, $"{i + 1}번째 조각: '{placed[i]}' 대신 '{expected[i]}'이(가) 필요합니다.");
            }

            return new JudgeResult(true, -1, $"정답! '{target}'");
        }

        static void Append(StringBuilder sb, char jamo)
        {
            if (jamo == '\0') return;
            sb.Append(Split.TryGetValue(jamo, out string parts) ? parts : jamo.ToString());
        }
    }
}
