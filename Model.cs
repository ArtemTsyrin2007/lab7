using System;
using System.Collections;
using System.Collections.Generic;

namespace LabWork
{
    public class Node
    {
        public long Value { get; set; }
        public Node Next { get; set; }
        public Node Prev { get; set; }
        public Node(long value) => Value = value;
    }

    public class DoublyLinkedList : IEnumerable<long>
    {
        public Node Head { get; private set; }
        public Node Tail { get; private set; }
        public int Count { get; private set; }

        public void AddLast(long value)
        {
            Node newNode = new Node(value);
            if (Head == null) Head = Tail = newNode;
            else
            {
                Tail.Next = newNode;
                newNode.Prev = Tail;
                Tail = newNode;
            }
            Count++;
        }


        public long this[int index]
        {
            get
            {
                if (index < 0 || index >= Count) throw new IndexOutOfRangeException();
                Node current = Head;
                for (int i = 0; i < index; i++) current = current.Next;
                return current.Value;
            }
        }


        public IEnumerator<long> GetEnumerator()
        {
            Node current = Head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public long? FindFirstMultipleOfFive()
        {
            foreach (var value in this)
            {
                if (value % 5 == 0) return value;
            }
            return null;
        }

        public long SumEvenPositions()
        {
            long sum = 0;
            int pos = 1;
            foreach (var value in this)
            {
                if (pos % 2 == 0) sum += value;
                pos++;
            }
            return sum;
        }

        public DoublyLinkedList FilterGreater(long threshold)
        {
            DoublyLinkedList newList = new DoublyLinkedList();
            foreach (var value in this)
            {
                if (value > threshold) newList.AddLast(value);
            }
            return newList;
        }

        public void RemoveGreaterThenAverage()
        {
            if (Head == null) return;

            double sum = 0;
            foreach (var value in this) sum += value;
            double avg = sum / Count;

            Node current = Head;
            while (current != null)
            {
                Node next = current.Next;
                if (current.Value > avg)
                {
                    if (current.Prev != null) current.Prev.Next = current.Next;
                    else Head = current.Next;
                    if (current.Next != null) current.Next.Prev = current.Prev;
                    else Tail = current.Prev;
                    Count--;
                }
                current = next;
            }
        }
    }
}
