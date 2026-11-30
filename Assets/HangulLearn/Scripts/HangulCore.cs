using System.Collections.Generic;

namespace HangulLearn
{
    // 음절 한 글자를 초성·중성·종성 자모로 나타낸 값. 받침이 없으면 Final은 '\0'.
    public readonly struct Syllable
    {
        public readonly char Initial;
        public readonly char Medial;
        public readonly char Final;

        public Syllable(char initial, char medial, char final = '\0')
        {
            Initial = initial;
            Medial = medial;
            Final = final;
        }
    }

    public readonly struct JudgeResult
    {
        public readonly bool IsCorrect;
        public readonly int WrongIndex; // 오답 글자 위치(0부터). 해당 없으면 -1
        public readonly string Message;

        public JudgeResult(bool isCorrect, int wrongIndex, string message)
        {
            IsCorrect = isCorrect;
            WrongIndex = wrongIndex;
            Message = message;
        }
    }

    // 유니코드 한글 음절 공식: 글자 = 0xAC00 + (초성 index * 21 + 중성 index) * 28 + 종성 index
    public static class HangulCore
    {
        const int BaseCode = 0xAC00;
        const int MedialCount = 21;
        const int FinalCount = 28;

        const string Initials = "ㄱㄲㄴㄷㄸㄹㅁㅂㅃㅅㅆㅇㅈㅉㅊㅋㅌㅍㅎ";
        const string Medials = "ㅏㅐㅑㅒㅓㅔㅕㅖㅗㅘㅙㅚㅛㅜㅝㅞㅟㅠㅡㅢㅣ";
        // 0번은 받침 없음('\0')
        const string Finals = "\0ㄱㄲㄳㄴㄵㄶㄷㄹㄺㄻㄼㄽㄾㄿㅀㅁㅂㅄㅅㅆㅇㅈㅊㅋㅌㅍㅎ";

        public static bool TryCompose(Syllable s, out char result)
        {
            result = '\0';
            int l = Initials.IndexOf(s.Initial);
            int v = Medials.IndexOf(s.Medial);
            int t = Finals.IndexOf(s.Final);
            if (l < 0 || v < 0 || t < 0) return false;

            result = (char)(BaseCode + (l * MedialCount + v) * FinalCount + t);
            return true;
        }

        public static bool TryDecompose(char syllable, out Syllable result)
        {
            result = default;
            int code = syllable - BaseCode;
            if (code < 0 || code >= Initials.Length * MedialCount * FinalCount) return false;

            int l = code / (MedialCount * FinalCount);
            int v = code % (MedialCount * FinalCount) / FinalCount;
            int t = code % FinalCount;
            result = new Syllable(Initials[l], Medials[v], Finals[t]);
            return true;
        }

        // 배치된 자모 조합을 목표 단어와 글자 단위로 비교한다.
        // 판정은 조합 결과(글자 값)만 보므로, 블록을 어느 칸·어느 위치에서 맞췄는지는 상관없다.
        public static JudgeResult Judge(string target, IReadOnlyList<Syllable> built)
        {
            if (built.Count != target.Length)
                return new JudgeResult(false, -1, $"글자 수가 다릅니다. 목표 {target.Length}글자, 현재 {built.Count}글자");

            for (int i = 0; i < target.Length; i++)
            {
                if (!TryCompose(built[i], out char composed))
                    return new JudgeResult(false, i, $"{i + 1}번째 글자는 올바른 자모 조합이 아닙니다.");

                if (composed != target[i])
                    return new JudgeResult(false, i, $"{i + 1}번째 글자: '{composed}' 대신 '{target[i]}'이(가) 필요합니다.");
            }

            return new JudgeResult(true, -1, $"정답! '{target}'");
        }
    }
}
