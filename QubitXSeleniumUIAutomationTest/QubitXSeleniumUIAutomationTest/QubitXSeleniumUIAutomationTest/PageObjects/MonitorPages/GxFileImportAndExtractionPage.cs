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
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using RazorEngine.Templating;

using SharpCompress.Common;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CreditPages
{
    public class GxFileImportAndExtractionPage
    {
        IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="_test"></param>
        public GxFileImportAndExtractionPage(IWebDriver driver) => this.driver = driver;


        private By editPptButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[3]//i-tabler)[8]");

        private By editPdfButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[4]//i-tabler)[8]");

        private By editOverridePptButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[1]//i-tabler)[8]");

        private By editOverridePdfButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[2]//i-tabler)[8]");
        private By deleteImportFileButton = By.XPath("(//div[contains(text(),'actions')]/following::tr[1]//i-tabler)[9]");

        private By selectFile = By.XPath("//input[@type='file']");

        private By extractButton = By.XPath("//mat-checkbox[@id='mat-checkbox-1']/following::span[1]");

        private By lstCellTexts = By.XPath("//th[text()='Starting Cell']/following::input");
        // custom methods

        public void handleFileImport(String filePath)
        {

            NetLogger.Log(NetLogger.Severity.Information, "Importing the file....");

            commonMethod.fileUpload(driver, selectFile, filePath, "Selecting PDF file");

            Thread.Sleep(5000);

            driver.Navigate().Refresh();

            NetLogger.Log(NetLogger.Severity.Information, "Refreshed page");


        }
        public void setCellPoints(string start, string end)
        {
            Thread.Sleep(3000);
            IList<IWebElement> elements = driver.FindElements(lstCellTexts);
            elements[0].Click();
            Thread.Sleep(2000);
            elements[0].Clear();
            Thread.Sleep(2000);
            elements[0].SendKeys(start);
            Thread.Sleep(5000);
            elements[1].Click();
            Thread.Sleep(2000);
            elements[1].Clear();
            Thread.Sleep(2000);
            elements[1].SendKeys(end);
            
        }

        public void clickExtractButton()
        {

            commonMethod.clickElementByExplicitWait(driver, extractButton, 20, "Clicked extractButton");

        }

        public String getExtractButtonText()
        {
            commonMethod.explicitWaitByVisibility(driver, extractButton);
            return commonMethod.getElementText(driver, extractButton, "Get Extract Text");
        }

        public void clickEditPdfButton()
        {

            commonMethod.clickElementByExplicitWait(driver, editPdfButton, 20, "Clicked editPdfButton");

        }

        public void clickEditPptButton()
        {

            commonMethod.clickElementByExplicitWait(driver, editPptButton, 20, "Clicked editPptButton");

        }

        public void clickEditOverridePdfButton()
        {

            commonMethod.clickElementByExplicitWait(driver, editOverridePdfButton, 20, "Clicked editOverridePdfButton");

        }
        public void clickDeleteImportedFileButton()
        {

            commonMethod.clickElementByExplicitWait(driver, deleteImportFileButton, 20, "Clicked Delete");

        }

        public void clickEditOverridePptButton()
        {

            commonMethod.clickElementByExplicitWait(driver, editOverridePptButton, 20, "Clicked editOverridePptButton");

        }




        /*
                public void handleFileImportAndExtraction(String filePath, string text1, string text2)
                {

                    bool isFileAlreadyImported = commonMethod.checkElementPresent(driver, commonMethod.getDivLocatorByText(text1), "Checking for already imported file");

                    NetLogger.Log(NetLogger.Severity.Information, "Checking for already imported file : " + isFileAlreadyImported);

                    if (isFileAlreadyImported)
                    {
                        NetLogger.Log(NetLogger.Severity.Information, "File is already imported. Clicking on the edit button.");

                        commonMethod.clickElement(driver, editButton, "Clicked editButton");
                    }
                    else
                    {
                        NetLogger.Log(NetLogger.Severity.Information, "File is not imported. Selecting file.");

                        commonMethod.enterKeys(driver, selectFile, filePath, "Selecting PDF file");

                        Thread.Sleep(5000);

                        commonMethod.clickElementByExplicitWait(driver, commonMethod.getButtonLocatorByText(text2), 20, "Clicked autoDetectionButton");

                        Thread.Sleep(5000);

                        commonMethod.clickElement(driver, extractButton, "Clicked extractButton");


                    }

                }
        */




        /*        public void clickAutoDetectionButton(String text)
                {
                    commonMethod.clickElement(driver, commonMethod.getButtonLocatorByText(text), "Clicked autoDetectionButton");
                }

                public void clickExtractButton()
                {
                    commonMethod.clickElement(driver, extractButton, "Clicked extractButton");
                }*/


        /*

                public void clickCloseCopilot(String text)
                {
                    commonMethod.clickElementByExplicitWait(driver, commonMethod.getButtonLocatorByText(text), 25, "Clicked closeCopilot");
                }

                public void dragAndDropElement()
                {

                    NetLogger.Log(NetLogger.Severity.Information, "Trying to switch to webview 1 frame");

                    // Log and switch to the first iframe
                    commonMethod.switchToFrame(driver, "webviewer-1", "Switched to webview 1 frame");

                    NetLogger.Log(NetLogger.Severity.Information, "switched to webview 1 frame");

                    // Locate the source element inside webview1
                    IWebElement sourceElement = driver.FindElement(By.XPath("//*[@id='Thumbnail-container']/div[1]//div[@id='pageThumb0']"));

                    //By sourceElement = By.XPath("(//div[@role='row']/following::div[@class='thumbnail'])[1]");

                    NetLogger.Log(NetLogger.Severity.Information, "find source element inside webview 1 frame");

                    // Initialize the Actions class
                    Actions actions = new Actions(driver);

                    // Click and hold the source element
                    actions.ClickAndHold(sourceElement).Build().Perform();

                    NetLogger.Log(NetLogger.Severity.Information, "Clicked and hold the source element");

                    // Switch back to the main content
                    driver.SwitchTo().DefaultContent();

                    NetLogger.Log(NetLogger.Severity.Information, "Switched back to main content");

                    // Switch to the second iframe
                    commonMethod.switchToFrame(driver, "webviewer-2", "Switched to webview 2 frame");

                    NetLogger.Log(NetLogger.Severity.Information, "Switched to webview 2 frame");

                    // Locate the target element inside webview2
                    IWebElement targetElement = driver.FindElement(By.XPath("//div[@id='virtualized-thumbnails-container']"));

                    //By targetElement = By.XPath("//div[@id='virtualized-thumbnails-container']");

                    // Add a slight delay to ensure the target element is loaded
                    Thread.Sleep(2000);

                    //commonMethod.dragAndDropElement(driver, sourceElement, targetElement, "Drag and drop element");

                    // Move to the target element and release
                    actions.MoveToElement(targetElement).Release().Build().Perform();
                    NetLogger.Log(NetLogger.Severity.Information, "Moved to the target element and released");

                }

         */
        public void removeAttributesInView()
        {

            // List<String> Attributes = commonMethod.getListElements(driver, lstAttributes, "get");
            try
            {
                Thread.Sleep(3000);
                IList<IWebElement> closeAttributes = driver.FindElements(By.XPath("//span[@class='attribute-close d-none ng-star-inserted']/img"));
                IList<IWebElement> Attributes = driver.FindElements(By.XPath("//span[@class='attribute-close d-none ng-star-inserted']/../.."));
                for (int i = 0; i < Attributes.Count; i++)
                {
                    Thread.Sleep(3000);

                    Actions actions = new Actions(driver);
                    actions.MoveToElement(Attributes[i]);
                    actions.Build().Perform();
                    Thread.Sleep(2000);

                    closeAttributes[i].Click();
                }
            }
            catch (Exception ex) { }
        }

    }
}
