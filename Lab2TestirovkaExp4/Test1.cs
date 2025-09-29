namespace Lab2TestirovkaExp4
{
    [TestClass]
    public class StudentListTests
    {
        [TestMethod]
        public void RemoveStudentsWithThreeOrMoreTwos_RemovesCorrectStudents()
        {
            var students = new List<Student>
            {
                new Student("Dubinin", new[] { 2, 2, 2, 4 }),
                new Student("Khromnekov", new[] { 3, 4, 5 }),
                new Student("Shalkovskaya", new[] { 2, 2, 3 })
            };

            var studentList = new StudentList(students);
            studentList.RemoveStudentsWithThreeOrMoreTwos();

            var remaining = studentList.GetAllStudents();
            Assert.AreEqual(2, remaining.Count);
            Assert.IsFalse(remaining.Any(s => s.LastName == "Ivanov"));
        }

        [TestMethod]
        public void GetScholarshipStudents_ReturnsOnlyStudentsAllGradesAtLeastFour()
        {
            var students = new List<Student>
            {
                new Student("Dubinin", new[] { 4, 5, 4 }),
                new Student("Khromenkov", new[] { 4, 3, 5 }),
                new Student("Shalkovskaya", new[] { 6, 5, 4 }),
            };

            var studentList = new StudentList(students);
            var scholarshipStudents = studentList.GetScholarshipStudents();

            Assert.AreEqual(2, scholarshipStudents.Count);
            Assert.IsTrue(scholarshipStudents.Any(s => s.LastName == "Dubinin"));
            Assert.IsTrue(scholarshipStudents.Any(s => s.LastName == "Shalkovskaya"));
            Assert.IsFalse(scholarshipStudents.Any(s => s.LastName == "Khromenkov"));
        }
    }
}