using NEXTEP.Log;
//using NEXTEP.Configuration;

namespace NEXTEP.Gateway.Tests.Web.MenuManagement
{
	public class StaticTest
    {
        private static readonly NonStaticTest test;
        static StaticTest()
        {
            test = new NonStaticTest();
        }
        public static int AddTwoNumbers(int a, int b)
        {
            otherStaticTest.DoSomething();
            test.something();
            return a + b;
        }
    }
    public static class otherStaticTest
    {
        public static void DoSomething()
        {
            SomethingElse(new NonStaticTest());
            string var = string.Empty;
        }
        private static void SomethingElse(NonStaticTest obj)
        {
            //Log();
        }
        private static void Log()
        {
            Logger.Publish(LogLevel.Informational, "Message");
        }
    }
    public class NonStaticTest
    {
        public int AddNumbers(int a, int b, int c)
        {
            return a + StaticTest.AddTwoNumbers(b, c);
        }
        public void something()
        { }
    }
}
