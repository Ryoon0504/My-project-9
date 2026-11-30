using System.Collections.Generic;

namespace HangulLearn
{
    // 1차 단어 데이터 표. 단어를 추가·수정할 때는 이 표만 고치면 된다.
    // Jamo는 두벌식 키 입력 순서 기준 자모 조각이며, WordTableTests가 JamoSequence.Of 결과와 맞는지 검사한다.
    public readonly struct WordEntry
    {
        public readonly string Word;
        public readonly string Meaning;
        public readonly string Jamo;

        public WordEntry(string word, string meaning, string jamo)
        {
            Word = word;
            Meaning = meaning;
            Jamo = jamo;
        }
    }

    public static class WordTable
    {
        public static readonly IReadOnlyList<WordEntry> All = new List<WordEntry>
        {
            new WordEntry("가방", "물건을 넣어 드는 것", "ㄱㅏㅂㅏㅇ"),
            new WordEntry("사과", "빨갛거나 초록색인 과일", "ㅅㅏㄱㅗㅏ"),
            new WordEntry("꽃", "식물에 피는 예쁜 부분", "ㄱㄱㅗㅊ"),
            new WordEntry("고기", "먹을 수 있는 동물의 살", "ㄱㅗㄱㅣ"),
            new WordEntry("우유", "소에게서 얻는 흰 음료", "ㅇㅜㅇㅠ"),
            new WordEntry("연필", "글씨를 쓰는 도구", "ㅇㅕㄴㅍㅣㄹ"),
            new WordEntry("시계", "시간을 알려 주는 도구", "ㅅㅣㄱㅖ"),
            new WordEntry("사탕", "달콤한 간식", "ㅅㅏㅌㅏㅇ"),
            new WordEntry("책", "글이 적힌 묶음", "ㅊㅐㄱ"),
            new WordEntry("공", "둥근 놀이 도구", "ㄱㅗㅇ"),
            new WordEntry("병", "목이 긴 유리 그릇", "ㅂㅕㅇ"),
            new WordEntry("컵", "물을 마시는 그릇", "ㅋㅓㅂ"),
            new WordEntry("빗", "머리카락을 빗는 도구", "ㅂㅣㅅ"),
            new WordEntry("종이", "글씨를 쓰는 얇은 것", "ㅈㅗㅇㅇㅣ"),
            new WordEntry("모자", "머리에 쓰는 것", "ㅁㅗㅈㅏ"),
            new WordEntry("우산", "비를 막는 도구", "ㅇㅜㅅㅏㄴ"),
            new WordEntry("신발", "발에 신는 것", "ㅅㅣㄴㅂㅏㄹ"),
            new WordEntry("양말", "발에 신는 얇은 천", "ㅇㅑㅇㅁㅏㄹ"),
            new WordEntry("장갑", "손에 끼는 것", "ㅈㅏㅇㄱㅏㅂ"),
            new WordEntry("냄비", "음식을 끓이는 그릇", "ㄴㅐㅁㅂㅣ"),
            new WordEntry("바구니", "물건을 담는 그릇", "ㅂㅏㄱㅜㄴㅣ"),
            new WordEntry("책상", "책을 놓고 쓰는 상", "ㅊㅐㄱㅅㅏㅇ"),
            new WordEntry("지우개", "글씨를 지우는 도구", "ㅈㅣㅇㅜㄱㅐ"),
            new WordEntry("열쇠", "문을 여는 도구", "ㅇㅕㄹㅅㅗㅣ"),
            new WordEntry("오리", "물에 사는 새", "ㅇㅗㄹㅣ"),
        };
    }
}
