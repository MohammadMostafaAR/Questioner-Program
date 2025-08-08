using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace The_Ultimate_Questioner_Program
{
    public class Tools
    {
        public List<int> remained_questions = new List<int>();
        public The_Ultimate_Questioner_Entities database = new The_Ultimate_Questioner_Entities();
        public Random rdm = new Random();
        public List<Arabic> Questions_Arabic = new List<Arabic>();
        public List<English> Questions_English = new List<English>();
        public List<Mathematic> Questions_Math = new List<Mathematic>();
        public List<Literature> Questions_Literature = new List<Literature>();
        public int Question_Number = 0;
        public Arabic final_question_Arabic = new Arabic();
        public English final_question_English = new English();
        public Mathematic final_question_Math = new Mathematic();
        public Literature final_question_Literature = new Literature();

        public List<Arabic> Questions_Arabic_lesson { get; private set; }
        public List<Arabic> Questions_Arabic_type { get; private set; }

        public void Get_Questions(string lesson, string topic, string type)
        {
            if (topic == "Arabic")
            {
                if (lesson == "همه دروس" & type == "همه")
                {
                    Questions_Arabic = database.Arabics.ToList();

                }
                else if (lesson == "همه دروس")
                {
                    Questions_Arabic = database.Arabics.Where(w => w.Type == type).ToList();

                }
                else
                {
                    if (type == "همه")
                    {
                        Questions_Arabic = database.Arabics.Where(w => w.Classification == lesson).ToList();
                    }
                    else
                    {
                        Questions_Arabic_lesson = database.Arabics.Where(w => w.Classification == lesson).ToList();
                        Questions_Arabic_type = database.Arabics.Where(w => w.Type == type).ToList();
                        Questions_Arabic = Questions_Arabic_lesson.Intersect(Questions_Arabic_type).ToList();
                    }

                }
                Questions_Arabic = Questions_Arabic.OrderBy(a => Guid.NewGuid()).ToList();

            }
            else if (topic == "English")
            {
                if (lesson == "همه دروس")
                {
                    Questions_English = database.Englishes.ToList();

                }
                else
                {
                    Questions_English = database.Englishes.Where(w => w.Classification == lesson).ToList();
                }
                Questions_English = Questions_English.OrderBy(a => Guid.NewGuid()).ToList();
            }
            else if (topic == "Literature")
            {
                if (lesson == "همه دروس")
                {
                    Questions_Literature = database.Literatures.ToList();

                }
                else
                {
                    Questions_Literature = database.Literatures.Where(w => w.Classification == lesson).ToList();
                }
                Questions_Literature = Questions_Literature.OrderBy(a => Guid.NewGuid()).ToList();
            }
            else if (topic == "Math")
            {
                if (lesson == "همه دروس")
                {
                    Questions_Math = database.Mathematics.ToList();

                }
                else
                {
                    Questions_Math = database.Mathematics.Where(w => w.Classification == lesson).ToList();
                }
                Questions_Math = Questions_Math.OrderBy(a => Guid.NewGuid()).ToList();
            }
        }
        public List<Arabic> Get_Questions(string lesson)
        {
            if (lesson == "همه دروس")
            {
                Questions_Arabic = database.Arabics.ToList();
            }
            else
            {
                Questions_Arabic = database.Arabics.Where(w => w.Classification == lesson).ToList();
            }
            Questions_Arabic = Questions_Arabic.OrderBy(a => Guid.NewGuid()).ToList();
            return Questions_Arabic;
        }
        public Arabic Ask_Questions(Arabic arabic, string txtQuestion, string txtAnswer)
        {
            try
            {
                final_question_Arabic = Questions_Arabic[Question_Number];
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
            finally
            {
                Question_Number++;
            }
            return final_question_Arabic;

        }
        public Literature Ask_Questions(Literature literature, string txtQuestion, string txtAnswer)
        {
            try
            {
                final_question_Literature = Questions_Literature[Question_Number];
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
            finally
            {
                Question_Number++;
            }
            return final_question_Literature;

        }
        public English Ask_Questions(English english, string txtQuestion, string txtAnswer)
        {
            try
            {
                final_question_English = Questions_English[Question_Number];
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
            finally
            {
                Question_Number++;
            }

            return final_question_English;
        }
        public Mathematic Ask_Questions(Mathematic mathematic, string txtQuestion, string txtAnswer)
        {
            try
            {
                final_question_Math = Questions_Math[Question_Number];
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
            finally
            {
                Question_Number++;
            }

            return final_question_Math;
        }
        public void Add_Question(Arabic word)
        {
            database.Arabics.Add(word);
        }
        public int Get_Number_of_words(string topic)
        {
            int count = 0;
            if (topic == "Arabic")
            {

                count = Questions_Arabic.Count();
            }
            return count;
        }
    }
}
