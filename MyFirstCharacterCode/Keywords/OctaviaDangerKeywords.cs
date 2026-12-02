using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace MyFirstCharacter.MyFirstCharacterCode.Keywords;

public class OctaviaDangerKeywords
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)] 
    public static CardKeyword Ashbound;
    
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Rigged;
    
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Sempiternal;
    
    [CustomEnum, KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Discount;

}