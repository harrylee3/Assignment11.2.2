// Given the head of a singly linked list, reverse
// the list, and return the reversed list.

ListNode head = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4, new ListNode(5)))));

Console.WriteLine("Original List:");
ListNode? current = head;
while (current != null)
{
    Console.Write(current.Val + " ");
    current = current.Next;
}
Console.WriteLine();
ListNode reversedHead = ReverseList(head);
Console.WriteLine("Reversed List:");
current = reversedHead;
while (current != null)
{
    Console.Write(current.Val + " ");
    current = current.Next;
}
static ListNode ReverseList(ListNode head)
{
    ListNode? prev = null;
    ListNode? current = head;
    while (current != null)
    {
        ListNode? nextTemp = current.Next;
        current.Next = prev;
        prev = current;
        current = nextTemp;
    }
    return prev;
}

public class ListNode
{
    public int Val;
    public ListNode? Next;
    public ListNode(int val = 0, ListNode? next = null)
    {
        Val = val;
        Next = next;
    }
}