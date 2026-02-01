using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ReviewText : MonoBehaviour
{
    private string[] star1Text = {  "hj**님\n이게 냉동피자인지\n피자 배달을 시킨건지 모르겠어요", 
                                    "jw**님\n이 피자는 너무 식어서\n 용암에 한번 담가야겠어요",
                                    "hs**님\n별점 한개도 아깝네요.\n 타이어를 대신 씹겠어요",
                                    "ik**님\n닌자 치고는 느리네요\n내가 더 빠를듯 ㅋ",   
                                    "mr**님\n피자에서 머리카락이 나왔어요!!!\n 환불해주세요!!!"};
                                        

    private string[] star2Text = {  "tt**님\n다이어트 피자인가봐요.\n몇 조각이 없었어요",
                                    "no**님\n배달이 너무 느려요...\n거북이가 더 빨랐을 거예요",
                                    "mu**님\n이 집은 시간을 먹는거지\n피자를 먹는 것이 아니다",
                                    "ra**님\n왜 피자가 몇 조각 빠져있죠?\n 던지기라도 하셨나?",
                                    "ka**님\n피자가 식고 몇개가 비었어요...\n배달원이 먹은 건가요?"};


    private string[] star3Text = {  "ll**님\n피자가 친절하고\n 사장님이 맛있어요",
                                    "im**님\n피자가 방금 막\n태어난 것 같이 따뜻해요",
                                    "te**님\n맛있으면 짖는개 :\n왈왈왈왈왈왈왈!",
                                    "rk**님\n이게 내가 알던 배달이 맞나?\n 가슴이 웅장해진다",
                                    "sa**님\n와! 닌자피자 아시는구나!\n겁.나.맛.있.습.니.다 "};

    [SerializeField]
    private TextMeshProUGUI reviewText;

    private string[] text;


    public void ShowReviews(int stars)
    {
        if(stars>0 && stars<4)
        {
            switch (stars)
            {
                case 1:
                    text = star1Text;
                    break;
                case 2:
                    text = star2Text;
                    break;
                case 3:
                    text = star3Text;
                    break;
            }
        }

        int randomIndex = Random.Range(0, text.Length);

        Debug.Log(randomIndex);
        reviewText.text = text[randomIndex];
    }

   

}
