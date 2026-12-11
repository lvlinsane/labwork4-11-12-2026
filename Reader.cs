public class Reader
{
    public int ReaderId { get; set; }
    public string FullName { get; set; }
    public int RequestedBookId { get; set; }

    public Reader(int readerId, string fullName, int requestedBookId)
    {
        ReaderId = readerId;
        FullName = fullName;
        RequestedBookId = requestedBookId;
    }

    public override string ToString()
    {
        return $"ID читателя: {ReaderId} | ФИО: {FullName} | ID запрашиваемой книги: {RequestedBookId}";
    }
}
