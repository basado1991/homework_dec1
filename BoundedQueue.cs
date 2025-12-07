using System.Collections.Generic;
using System.Collections;

enum BoundedQueueOverflowAction {
	RemoveFirstElement,
	ThrowException
}

class BoundedQueueNode<T> {
	public BoundedQueueNode<T>? Previous;
	public BoundedQueueNode<T>? Next;
	public T Value;

	public BoundedQueueNode(T value) {
		Value = value;
	}
}

class BoundedQueue<T> : ICollection<T> {
	BoundedQueueNode<T>? head, tail;
	public int Capacity { get; }
	public int Count { get; private set; }
	public bool IsReadOnly { get => false; }
	BoundedQueueOverflowAction overflowAction;

	public BoundedQueue(int capacity, BoundedQueueOverflowAction overflowAction) {
		Capacity = capacity;
		this.overflowAction = overflowAction;
	}

	public BoundedQueue(T[] arr, BoundedQueueOverflowAction overflowAction) {
		Capacity = arr.Length;
		for(int i = 0; i < arr.Length; i++)
			Add(arr[i]);
		this.overflowAction = overflowAction;
	}

	public void Add(T value) {
		if(Count == Capacity) {
			switch(overflowAction) {
			case BoundedQueueOverflowAction.RemoveFirstElement:
				_ = Get();
				break;
			case BoundedQueueOverflowAction.ThrowException:
				throw new InvalidOperationException("queue overflow");
			}
		}
		var node = new BoundedQueueNode<T>(value);
		if(tail != null) {
			tail.Next = node;
			node.Previous = tail;
		}
		tail = node;
		if(head == null)
			head = node;
		Count++;
	}

	public void Clear() {
		head = tail = null;
		Count = 0;
	}

	public bool Contains(T value) {
		var node = head;
		while(node != null) {
			if(EqualityComparer<T>.Default.Equals(node.Value, value))
				return true;
			node = node.Next;
		}
		return false;
	}

	public bool Remove(T value) {
		var node = head;
		while(node != null) {
			if(EqualityComparer<T>.Default.Equals(node.Value, value)) {
				if(node.Previous != null)
					node.Previous.Next = node.Next;
				else
					head = node.Next;
				if(node.Next != null)
					node.Next.Previous = node.Previous;
				else
					tail = node.Previous;
				
				Count--;
				return true;
			}
			node = node.Next;
		}
		return false;
	}

	public void CopyTo(T[] array, int startPos) {
		if(startPos < 0) throw new ArgumentOutOfRangeException("start position must be >0");
		if(array.Length - startPos < Count) throw new ArgumentException("array is too small");

		var node = head;
		while(node != null) {
			array[startPos++] = node.Value;
			node = node.Next;
		}
	}

	public IEnumerator<T> GetEnumerator() {
		var node = head;
		while(node != null) {
			yield return node.Value;
			node = node.Next;
		}
	}

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	public T Get() {
		if(head == null) throw new InvalidOperationException("queue is empty");
		var r = head;
		head = head.Next;
		if(r.Next == null)
			tail = null;
		Count--;
		return r.Value;
	}

	public override string ToString() {
		string r = "[";
		var first = true;
		foreach(var v in this) {
			if(first)
				first = false;
			else
				r += ", ";
			r += v!.ToString();
		}
		return r + "]";
	}
}
