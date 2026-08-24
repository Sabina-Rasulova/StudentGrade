using static System.Formats.Asn1.AsnWriter;

namespace OOP_Tapsiriqlar.Task1
{
    public class StudentGrade
    {
        private string _studentName;
        private double _score;

        public string StudentName
        {
            get { return _studentName; }
        }
        public double Score
        {
            get { return _score; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _score = value;
                         
                }
                 else
                {
                    Console.WriteLine("Xeta: Bal 0-100 araliginda olmalidir!");
                    _score = 0;
                }
            }
        }

       public string LetterGrade
        {
            get
            {
                if (Score >= 90 )
                {
                    return "A";
                }
                else if (Score >= 80)
                {
                    return "B";
                }
                else if (Score >= 70)
                {
                    return "C";
                }
                else
                {
                    return "F";
                }

            }
        }

        public StudentGrade(string name, double score)
        {
            _studentName = name;
            Score = score;
        }

    }
}
