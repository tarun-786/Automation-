
using System.Diagnostics.Eventing.Reader;
using System.Xml.Linq;
using AventStack.ExtentReports.Utils;
using OpenQA.Selenium;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class AuditTrailPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public AuditTrailPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By tabAuditTrail = By.XPath("//a[normalize-space()='Audit Trail']");
        private By icnFile = By.XPath("//i[@class='far fa-file-excel']");
        private By btnSave = By.XPath("//button[@class='primary-bg mat-focus-indicator mat-raised-button mat-button-base']/span[normalize-space()='Save']");
        private By icnQuestionMark = By.XPath("//mat-icon[@class='actionDetails mat-icon notranslate material-icons mat-icon-no-color']");
        private By tabValuationSummary = By.XPath("//h4[normalize-space()='Valuation Summary']");
        private By icnPlus = By.XPath("//p[normalize-space()='Approach Weights']/parent::mat-panel-title/parent::span/following-sibling::span");
        private By hdrApproachWeights = By.XPath("//div[@class='row table-header d-flex align-items-center']/div");
        private By row1ApproachWeights1 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[1]/div[1]");
        private By row1ApproachWeights2 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[1]/div[2]/span");
        private By row1ApproachWeights3 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[1]/div[3]/span");
        private By row1ApproachWeights4 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[1]/div/div");
      
        private By row2ApproachWeights1 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[2]/div[1]");
        private By row2ApproachWeights2 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[2]/div[2]/span");
        private By row2ApproachWeights3 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[2]/div[3]/span");
        private By row2ApproachWeights4 = By.XPath("(//div[@class='row table-details d-flex align-items-center ng-star-inserted'])[2]/div/div");
     

        public void clickOnAuditTrailTab()
        {
            commonMethod.explicitWaitByVisibility(driver, tabAuditTrail);
            commonMethod.clickElement(driver, tabAuditTrail,"opening Audit trail Tab");
        }
        public bool checkFileIconPresent()
        {
           return  commonMethod.checkElementPresent(driver, icnFile,"Checking File Icon present or not");
        }
        public bool checkSaveButtonPresent()
        {
            return commonMethod.checkElementPresent(driver, btnSave, "Checking save button present or not");

        }
        public bool checkQuestionMarkPresent()
        {
            return commonMethod.checkElementPresent(driver, icnQuestionMark, "Checking Question mark icon present or not ");

        }
        public void clickOnFileIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnFile);
            commonMethod.clickOnElement(driver, icnFile, "Clicing on file icon to download audit trail file");
        }
        public bool checkFileDownloadedInLocalSystem(String fullPath)
        {
            for (int i = 0; i < 200; i++)
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }

            Thread.Sleep(2000);
            bool fileDownloaded = false;
            int waitTimeInSeconds = 20;
            int pollIntervalMs = 500;
            for (int i = 0; i < waitTimeInSeconds*1000/pollIntervalMs; i++)
            {
                if (File.Exists(fullPath))
                {
                    long initialSize = new FileInfo(fullPath).Length;
                    Thread.Sleep(500);
                    long finalSize = new FileInfo(fullPath).Length;
                    if (initialSize == finalSize && finalSize > 0)
                    {
                        fileDownloaded = true;
                        break;
                    }
                }
                Thread.Sleep(pollIntervalMs);
            }
            return fileDownloaded;
        }
        public void clickOnQuestionMarkIcon()
        {
            commonMethod.explicitWaitByVisibility (driver, icnQuestionMark);
            commonMethod.clickOnElement(driver, icnQuestionMark, "clicking on question mark icon");
        }
        public void clickOnSaveButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "Clicking on save button");
        }
        public bool checkValuationSummaryTabOpened()
        {
            return commonMethod.checkElementPresent(driver, tabValuationSummary, "Checking Valuation Summary default selected or not");
        }
        public void clickOnPlusIconApproachWeights()
        {
            commonMethod.explicitWaitByVisibility(driver, icnPlus);
            commonMethod.clickElement(driver, icnPlus, "Clicking on plus icon of approach weights");
        }
        public List<string> getListOfApproachWeightsHeader()
        {

            return commonMethod.getListElementsText(driver, hdrApproachWeights, "Gettling list of approach weights header");
        }
        public List<String> getListOfApproachWeights1stRow()
        {
            List<String> list = new List<string>();
            list.Add(commonMethod.getElementText(driver, row1ApproachWeights1, "Getting text of 1st column of 1st row of approach weights"));
            list.Add(commonMethod.getElementText(driver, row1ApproachWeights2, "Getting text of 2nd column of 1st row of approach weights"));
            list.Add(commonMethod.getElementText(driver, row1ApproachWeights3, "Getting text of 3rd column of 1st row of approach weights"));
            list.Add(commonMethod.getElementText(driver, row1ApproachWeights4, "Getting text of 4th column of 1st row of approach weights"));
            return list;
        }
        public List<String> getListOfApproachWeights2ndRow()
        {
            List<String> list = new List<string>();
            list.Add(commonMethod.getElementText(driver, row2ApproachWeights1, "Getting text of 1st column of 1st row of approach weights"));
            list.Add(commonMethod.getElementText(driver, row2ApproachWeights2, "Getting text of 2nd column of 1st row of approach weights"));
            list.Add(commonMethod.getElementText(driver, row2ApproachWeights3, "Getting text of 3rd column of 1st row of approach weights"));
            list.Add(commonMethod.getElementText(driver, row2ApproachWeights4, "Getting text of 4th column of 1st row of approach weights"));
         
            return list;
        }
    }
}