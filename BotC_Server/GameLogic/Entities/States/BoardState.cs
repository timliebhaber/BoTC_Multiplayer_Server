using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;

namespace BotC_Server.Handlers;

public class BoardState
{
   public static int[,] LembasFields { get; set; }

   public BoardState(int[] lembasFields)
   {
      // LembasFields = lembasFields;
   }
}
