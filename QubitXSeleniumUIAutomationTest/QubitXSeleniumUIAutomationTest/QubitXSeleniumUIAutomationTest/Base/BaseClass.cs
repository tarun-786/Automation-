using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Extensions.Configuration;
using QubitXSeleniumUIAutomationTest.Settings;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;
using NUnit.Framework.Interfaces;
using QubitXSeleniumUIAutomationTest.CommonUtilities;
using System.Threading;
using QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages;
using System.Reflection;
using OfficeOpenXml;
using static System.Runtime.InteropServices.JavaScript.JSType;
using QubitXSeleniumUIAutomationTest.PageObjects.CreditPages;

namespace QubitXSeleniumUIAutomationTest
{
    public enum BasePage
    {
        marketing_page,
        home,        
    }

    public class BaseClass
    {
        public static IWebDriver driver;
        //public ThreadLocal<IWebDriver> driver = new ThreadLocal<IWebDriver>();
        public static Verification validation = new Verification();
        public static ExtentReports _extent = new ExtentReports();
        public static ExtentHtmlReporter _extentHtmlReporter;
        public static ExtentTest _test;
        public static string BASE_DIR = System.IO.Directory.GetParent(@"../../../").FullName + Path.DirectorySeparatorChar;
        public static string baseUrl;
        public string filename = "Scrrenshot_" + DateTime.Now.ToString("h_mm_ss") + ".png";
        public static ConfigSettings config;
        static string configPath = System.IO.Directory.GetParent(@"../../../").FullName +
            Path.DirectorySeparatorChar + "Configuration/configuration.json";
        static string reportPath = System.IO.Directory.GetParent(@"../../../").FullName +
            Path.DirectorySeparatorChar + "Reports/";
        static string sourceFile = reportPath + "index.html";
        public static Random random;
        static string destinationFile = reportPath + "TestReport_" + DateTime.Now.ToString("yyyyMMddHHmm") + ".html";


        [OneTimeSetUp]
        public void SetupTest()
        {
            config = new ConfigSettings();
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile(configPath, false, true);
            IConfigurationRoot configuration = builder.Build();
            configuration.Bind(config);
            random = new Random();
            baseUrl = config.MktgUrl;

            NetLogger.Log(NetLogger.Severity.Information, "Base ************Project Directory: " + BASE_DIR);
            try
            {
                _extentHtmlReporter = new ExtentHtmlReporter(sourceFile);
                _extent.AttachReporter(_extentHtmlReporter);
                _extent.AddSystemInfo("Host Name", "Local Host");
                _extent.AddSystemInfo("Environment", config.Env);
                _test = _extent.CreateTest(TestContext.CurrentContext.Test.Name);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: Unable to initialize test report : " + e.Message);
                throw;
            }

            try
            {
                //var chromeOptions = new ChromeOptions();
                //chromeOptions.AddArguments("headless");
                //driver = new ChromeDriver(chromeOptions);

                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();
                driver.Navigate().GoToUrl(baseUrl);
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(50);

            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception: Unable to initialize web driver : " + e.Message);
                throw;
            }
        }
        [SetUp]
        public void baseSetUp()
        {

            _test = _extent.CreateTest(TestContext.CurrentContext.Test.Name);
            _test.Log(Status.Info, "Stating test Case : " + TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void baseTearDown()
        {
            //Print log at time of ending a testcase
            try
            {

                var status = TestContext.CurrentContext.Result.Outcome.Status;
                var stacktrace = " " + TestContext.CurrentContext.Result.StackTrace + " ";
                var errorMsg = TestContext.CurrentContext.Result.Message;
                Status logstatus;
                switch (status)
                {
                    case TestStatus.Failed:
                        logstatus = Status.Fail;
                        _test.Fail("Test Case " + logstatus);
                        break;
                    case TestStatus.Skipped:
                        logstatus = Status.Skip;
                        _test.Skip("Test Case " + logstatus);
                        break;
                    case TestStatus.Passed:
                        logstatus = Status.Pass;
                        _test.Pass("Test Case " + logstatus);
                        break;
                }

            }
            catch (Exception ex)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in endTest method : " + ex.Message);
            }
        }
        [OneTimeTearDown]
        public void TearDownTest()
        {
            try
            {
                driver.Quit();
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception in quit driver instance : " + e.Message);
                throw;
            }
            try
            {
                NetLogger.Log(NetLogger.Severity.Information, "Copy test report... ");
                _extent.Flush();
                File.Copy(sourceFile, destinationFile, true);
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception while flush extent report : " + e.Message);
                throw;
            }

        }

        public void clickOnADLogin()
        {

        }
        public void gotoBaseURL(BasePage pg)
        {
            switch (pg)
            {
                case BasePage.marketing_page:
                    baseUrl = config.MktgUrl;
                    break;
                case BasePage.home:
                    baseUrl = config.BaseUrl;
                    break;
                default:
                    Console.WriteLine(" Wrong option in method gotoBaseUrl");
                    break;
            }
            try
            {
                driver.Navigate().GoToUrl(baseUrl);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unable to go to baseurl" + e.StackTrace);
                throw;
            }

        }
        public MediaEntityModelProvider captureScreenshot(IWebDriver driver, string name)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            var ss = ts.GetScreenshot().AsBase64EncodedString;
            return MediaEntityBuilder.CreateScreenCaptureFromBase64String(ss).Build();

        }
        public static JsonReader getDataParser()
        {
            return new JsonReader();
        }
        public List<string> getPropertyList(string name)
        {

            List<string> list = name.ToString().Split(',').ToList();
            return list;

        }
        public List<string> getPropertyListPlus(string name)
        {

            List<string> list = name.ToString().Split('+').ToList();
            return list;

        }
        public void deleteCompany(GxTemplatePage templatePage, string companyName)
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting deleteCompany");
            try
            {
                Thread.Sleep(3000);
                templatePage.clickEntitySwitcherButton();
                Thread.Sleep(3000);
                templatePage.enterSearchEntityName(companyName);
                Thread.Sleep(5000);
                templatePage.clickOnDeleteEntity();
                Thread.Sleep(2000);
                templatePage.SelectDeleteCheckboxes();
                Thread.Sleep(2000);
                templatePage.ClickButton(" Yes ");
                Thread.Sleep(5000);

            }
            catch (Exception e)
            {
                Assert.Fail("Exception occuered in verifyDeleteCompany action");
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in verifyDeleteCompany action" + e.Message);
            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending verifyDeleteCompany");
        }
        public bool ContainsAll(List<string> list1, List<string> list2)
        {
            NetLogger.Log(NetLogger.Severity.Information, " item***********List1");
            foreach (string item in list1)
            {

                NetLogger.Log(NetLogger.Severity.Information, item);

            }
            NetLogger.Log(NetLogger.Severity.Information, " item***********List2");
            foreach (string item in list2)
            {

                NetLogger.Log(NetLogger.Severity.Information, item);

            }
            foreach (string item in list2)
            {

                if (!list1.Contains(item))
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Not contained item***********" + item);
                    return false;
                }
            }
            return true;
        }
        public List<string> convertUppercase(List<string> words)
        {
            return words.Select(word => word.ToUpper()).ToList();
        }

        public List<string> ReadFirstColumn(string filePath, string sheetName)
        {
            var columnData = new List<string>();

            FileInfo fileInfo = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[sheetName];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // Start at 2 if you want to skip the header
                {
                    var cellValue = worksheet.Cells[row, 1].Text; // Reading the first column (column index 1)
                    columnData.Add(cellValue);
                }
            }

            return columnData;
        }
        public static IEnumerable<object[]> ReadExcelFile(string filePath, string sheetName)
        {
            NetLogger.Log(NetLogger.Severity.Information, "Starting ReadExcelFile");
            var data = new List<object[]>();
            try
            {
               

                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[sheetName];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;

                    for (int row = 2; row <= rowCount; row++) // Skipping the header row
                    {
                        var rowData = new object[7];

                        rowData[0] = worksheet.Cells[row, 1].Text;
                        rowData[1] = worksheet.Cells[row, 3].Text;
                        rowData[2] = worksheet.Cells[row, 4].Text;
                        rowData[3] = worksheet.Cells[row, 5].Text;
                        rowData[4] = worksheet.Cells[row, 6].Text;
                        rowData[5] = worksheet.Cells[row, 8].Text;
                        rowData[6] = worksheet.Cells[row, 9].Text;

                        data.Add(rowData);
                    }
                }

                
            }
            catch (Exception e)
            {
                NetLogger.Log(NetLogger.Severity.Exception, "Exception occuered in ReadExcelFile action" + e.Message);
              

            }
            NetLogger.Log(NetLogger.Severity.Information, "Ending ReadExcelFile");
            return data;
        }
       
    }
}
#region Revision History

/*  ----------------------------------------------------------------------------
*Author:    Nagabhushana
            Introduction To Archieve
*Modified Date: 04-06-2024
*
*  ----------------------------------------------------------------------------
*/

#endregion Revision History

