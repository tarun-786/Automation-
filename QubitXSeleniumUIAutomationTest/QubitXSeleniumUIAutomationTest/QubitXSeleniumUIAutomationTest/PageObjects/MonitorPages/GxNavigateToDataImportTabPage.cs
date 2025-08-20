#region File Header
/*  ----------------------------------------------------------------------------
 *  QubitXSeleniumUIAutomation Automation : 73STrings
 *  ----------------------------------------------------------------------------
 *  ----------------------------------------------------------------------------
 *  File:
 *  Author:    Nagabhushana A
 *  Reworker: 
 *  Description : 
 *  Creation Date: 04-06-2024
 *  Modified Date: 
 *  ----------------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using AventStack.ExtentReports;
using OfficeOpenXml.Sparkline;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using RazorEngine.Templating;

using SharpCompress.Common;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class GxNavigateToDataImportTabPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        
        public GxNavigateToDataImportTabPage(IWebDriver driver) => this.driver = driver;

        //hardcoded now xpath to select investment summary

        //private By gxMonitoringTab = By.XPath("//div[@class='product ng-star-inserted']");

        private By gxMonitoringTab = By.XPath("(//div[contains(text(),'Monitor')])");


        private By enterCompanyName = By.Id("company-input");

        private By addCompany = By.XPath("(//div[contains(text(),'Add')])");

        private String lblCommonDivLocator = "//div[contains(text(),'${text}')]";
        private String lblCommonButtonLocator = "//button[contains(text(),'${text}')]";
        private String lblCommonSpanLocator= "//span[contains(text(),'${text}')]";
        private String lblMappedSpanLocator = "//div[contains(@id,'mat-autocomplete')]//span[contains(text(),'${text}')]";
        private String lblCommonParagraphLocator = "//p[contains(text(),'${text}')]";
        private String lblCommonListLocator = "//li[contains(text(),'${text}')]";


        private String lblCompanyLocator = "//div[contains(text(),'Company Name')]/following::div[contains(text(),'${companyName}')]";

        //common parameterized locator
        private By lblAdd = By.XPath("//span[text()='Add']");

        public void clickOnAdd()
        {
            commonMethod.explicitWaitByVisibility(driver, lblAdd);
            commonMethod.clickElement(driver, lblAdd, "Clicked ");
        }

        public String getDivText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)), "Get " + text +" Text");
        }

        public String getSpanText(String text)
        {
            try
            {
                commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)));
                return commonMethod.getElementText(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)), "Get " + text + " Text");
            }
            catch (Exception e)
            {
                return "blank";
            }
        }
        public Boolean isSpanDisableText(String text)
        {
              commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)));
                return driver.FindElement(By.XPath(lblCommonSpanLocator.Replace("${text}", text))).GetAttribute("class").Contains("dispan");
            
        }

        public String getButtonText(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)), "Get " + text + " Text");
        }

        public void getDivLocatorByText(string text)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonDivLocator.Replace("${text}", text)), "Clicked " + text);

        }

        public void getSpanLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanLocator.Replace("${text}", text)), "Clicked " + text);
        }
        public string getMappedLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblMappedSpanLocator.Replace("${text}", text)));
            return commonMethod.getElementText(driver, By.XPath(lblMappedSpanLocator.Replace("${text}", text)), "Clicked " + text);
        }
        public void clickOnMappedLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblMappedSpanLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblMappedSpanLocator.Replace("${text}", text)), "Clicked " + text);
        }

        public void getButtonLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonButtonLocator.Replace("${text}", text)), "Clicked " + text);
        }
        public void dragpageForExtraction()
        {
            NetLogger.Log(NetLogger.Severity.Information, "******************Starting Drag and drop**********");
            Thread.Sleep(5000);
            IReadOnlyList<IWebElement> iframes = driver.FindElements(By.TagName("iframe"));
            Console.WriteLine("Number of iframes: " + iframes.Count);

           
            driver.SwitchTo().Frame(driver.FindElement(By.Id("webviewer-1")));
            Thread.Sleep(2000);
            NetLogger.Log(NetLogger.Severity.Information, "******************switch to frame1**********");

            // Find the source element
            IWebElement sourceElement = driver.FindElement(By.XPath("//div[@class='container']"));
            Thread.Sleep(2000);
            // Switch back to the main document
            driver.SwitchTo().DefaultContent();
            Thread.Sleep(2000);
            // Switch to the second iframe where the target element is located
            driver.SwitchTo().Frame(driver.FindElement(By.Id("webviewer-2")));
            Thread.Sleep(2000);
            NetLogger.Log(NetLogger.Severity.Information, "******************switch to frame2**********");


            // Find the target element
            IWebElement targetElement = driver.FindElement(By.XPath("//div[@aria-label='Thumbnails']"));
            Thread.Sleep(2000);
            // Switch back to the main document before performing the action
            driver.SwitchTo().DefaultContent();
            Thread.Sleep(2000);
            // Perform drag and drop
            Actions action = new Actions(driver);
            Thread.Sleep(2000);
            // Perform drag and drop from source element in the first iframe to target element in the second iframe
            action.ClickAndHold(sourceElement)
                    .MoveToElement(targetElement)
                    .Release(targetElement)
                    .Build()
                    .Perform();

              /*
            
            IWebElement frameElement = driver.FindElement(By.XPath("(//iframe[contains(@id,'webviewer')])[1]"));
            // Switch to the frame using the WebElement
            driver.SwitchTo().Frame(frameElement);
            NetLogger.Log(NetLogger.Severity.Information, "******************switch to first frame**********");
            IWebElement ele = driver.FindElement(By.XPath("//div[@class='container']"));
            Thread.Sleep(2000);
            ele.Click();
            Actions actions = new Actions(driver);

            Thread.Sleep(2000);
            actions.ClickAndHold(ele);
            NetLogger.Log(NetLogger.Severity.Information, "******************switch to default frame**********");

            driver.SwitchTo().DefaultContent();
            IWebElement ele1 = driver.FindElement(By.XPath("//button[@class='Button button-hover']//..//..//..//..//following::div[@class='virtualized-thumbnails-container']"));

            IWebElement frameElement1 = driver.FindElement(By.XPath("(//iframe[contains(@id,'webviewer')])[2]"));
            // Switch to the frame using the WebElement
            driver.SwitchTo().Frame(frameElement1);
            NetLogger.Log(NetLogger.Severity.Information, "******************switch to second frame**********");

            Thread.Sleep(2000);
           
           
            Thread.Sleep(2000);
            actions.MoveToElement(ele1);
            NetLogger.Log(NetLogger.Severity.Information, "******************Move to second frame**********");

            Thread.Sleep(2000);
             driver.SwitchTo().Frame(frameElement);

            actions.Release(ele);
            Thread.Sleep(2000);
            actions.Build().Perform();
            */
            NetLogger.Log(NetLogger.Severity.Information, "******************Ending Drag and drop**********");

        }

        public void getParagraphLocatorByText(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonParagraphLocator.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(lblCommonParagraphLocator.Replace("${text}", text)), "Clicked " + text);
        }



        // custom methods
        public void clickGxMonitoringTab()
        {
            commonMethod.clickElementsByIndex(driver, gxMonitoringTab, 0, "Clicked GxMonitoringTab");
        }

        public void sendCompanyName(String companyName)
        {
            commonMethod.enterKeys(driver, enterCompanyName, companyName, "Clicked addCompany");
        }

        public void clickCompanyAddButton()
        {
            commonMethod.clickElementsByIndex(driver, addCompany, 1, "Clicked companyAddButton");
        }

        public void clickSelectCompany(String companyName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCompanyLocator.Replace("${companyName}", companyName)));
            commonMethod.clickElement(driver, By.XPath(lblCompanyLocator.Replace("${companyName}", companyName)), "Clicked " + companyName);

        }

        public String getCompanyNameText(String companyName)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCompanyLocator.Replace("${companyName}", companyName)));
            return commonMethod.getElementText(driver, By.XPath(lblCompanyLocator.Replace("${companyName}", companyName)), "Get " + companyName + " Text");

        }

        public String getStatusText(String status)
        {

            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonListLocator.Replace("${text}", status)));
            return commonMethod.getElementText(driver, By.XPath(lblCommonListLocator.Replace("${text}", status)), "Get " + status + " Text");

        }

    }
}
