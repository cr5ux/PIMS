
using Patient_IMS.Data;
using Patient_IMS.Models;

namespace PIMS.Repository
{
    public class TestRepositorycs
    {
        DataContext context = new DataContext();

        public List<Test> Tests()
        {
            List<Test> LT = new List<Test>();

            var tests = from t in context.Test
                        where t.TestID > 1
                        select new { ID = t.TestID, TestName = t.TestName, TestDes = t.TestDescription };
            foreach (var t in tests)
            {
                Test test = new Test();

                test.TestID=t.ID;
                test.TestName=t.TestName;
                test.TestDescription = t.TestDes;


                LT.Add(test);
            }

            return LT;
        }

        public List<Test> TestFromName(string name)
        {
            var TL = new List<Test>();
            var T = new Test();
            var p = (from test in context.Test
                     where test.TestName == name
                     select new { test.TestName, test.TestDescription });

            foreach (var vaccine in p)
            {
                T.TestName = vaccine.TestName;
                T.TestDescription = vaccine.TestDescription;

                TL.Add(T);
            }

            return TL;
        }
    }
}
