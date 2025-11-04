using System;
using System.Collections.Generic;

public class Assignment11_2
{
    public static int MaxProfit(int[] prices)
    {
        int minPrice = int.MaxValue, maxProfit = 0;
        foreach (int price in prices)
        {
            if (price < minPrice) minPrice = price;
            else if (price - minPrice > maxProfit) maxProfit = price - minPrice;
        }
        return maxProfit;
    }

    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    public static ListNode ReverseList(ListNode head)
    {
        ListNode prev = null, curr = head;
        while (curr != null)
        {
            ListNode nextTemp = curr.next;
            curr.next = prev;
            prev = curr;
            curr = nextTemp;
        }
        return prev;
    }

    public static void PrintList(ListNode head)
    {
        var values = new List<int>();
        while (head != null)
        {
            values.Add(head.val);
            head = head.next;
        }
        Console.WriteLine("[" + string.Join(", ", values) + "]");
    }

    public static void Main()
    {
        Console.WriteLine("Problem 1: Max Profit from Stock Prices");
        int[] prices1 = { 7, 1, 5, 3, 6, 4 };
        Console.WriteLine("Input: [7,1,5,3,6,4] -> Output: " + MaxProfit(prices1));
        int[] prices2 = { 7, 6, 4, 3, 1 };
        Console.WriteLine("Input: [7,6,4,3,1] -> Output: " + MaxProfit(prices2));

        Console.WriteLine("\nProblem 2: Reverse Linked List");
        ListNode head = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4, new ListNode(5)))));
        Console.Write("Input: [1,2,3,4,5] -> Output: ");
        PrintList(ReverseList(head));

        ListNode head2 = new ListNode(1, new ListNode(2));
        Console.Write("Input: [1,2] -> Output: ");
        PrintList(ReverseList(head2));

        ListNode head3 = null;
        Console.Write("Input: [] -> Output: ");
        PrintList(ReverseList(head3));
    }
}
