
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
           

            var p =context.Test.Where(x => x.TestName.Contains(name));
            //var p = context.Test.Where(x => x.TestName == (name));

            foreach (var test in p)
            {
                var T = new Test();

                T.TestName = test.TestName;
                T.TestDescription = test.TestDescription;
                T.IsActive = test.IsActive;

                TL.Add(T);
            }

            return TL;
        }
    }
}
