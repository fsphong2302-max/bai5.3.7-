namespace bai5._3._7__
{
    public class Class
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        // Navigation phía "1"
        public List<Student> Students { get; set; } = new();

        public override string ToString() => Name;
    }
}
