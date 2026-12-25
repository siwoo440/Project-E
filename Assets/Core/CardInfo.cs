public static class CardInfo // 실제로 발동하는 능력을 전장과 덱 편성에 동일하게 표시한다.
{
    public static string Element(Card c,bool en) => en?c.ElementEn:c.ElementKo; // 카드 원본에서 언어에 맞는 속성을 확인한다.
    public static string Skill(Card c,bool en) => en?c.SkillEn:c.SkillKo; // 새 카드가 늘어도 같은 방식으로 능력을 표시한다.
}
