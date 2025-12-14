var q = new BoundedQueue<int>([1, 2, 3, 4, 5, 6, 7, 8], BoundedQueueOverflowAction.RemoveFirstElement);

Console.WriteLine("new BoundedQueue<int>([1, 2, ..., 8], BoundedQueueOverflowAction.RemoveFirstElement)\n");
Console.WriteLine("== Console.WriteLine(q) ==");
Console.WriteLine(q);

Console.WriteLine($"\nq.Capacity: {q.Capacity}\n");

for(int i = 0; i < 3; i++) {
	Console.WriteLine($"q.Get(): {q.Get()}");
	Console.WriteLine($"q: {q}");
}
Console.WriteLine();
for(int i = 0; i < 3; i++) {
	Console.WriteLine($"q.Add({i + 10})");
	q.Add(i + 10);
	Console.WriteLine($"q: {q}");
}

Console.WriteLine();
for(int i = 0; i < 3; i++) {
	Console.WriteLine($"q.Add({i - 10})");
	q.Add(i - 10);
	Console.WriteLine($"q: {q}");
}

Console.WriteLine("\nnew BoundedQueue<int>(0, BoundedQueueOverflowAction.ThrowException).Add(7)");
new BoundedQueue<int>(0, BoundedQueueOverflowAction.ThrowException).Add(7);
