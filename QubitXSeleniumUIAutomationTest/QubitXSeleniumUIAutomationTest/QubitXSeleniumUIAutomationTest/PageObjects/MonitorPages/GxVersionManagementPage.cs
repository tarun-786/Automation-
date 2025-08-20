using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    public class GxVersionManagementPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxVersionManagementPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By txtVersionName = By.XPath("//input[contains(@class,'text-input__input ng')]");
        private By txtDescription= By.XPath("//textarea[contains(@class,'textarea__input ng')]");
        private By rdoForward = By.XPath("//div[contains(@class,'p-radiobutton p-component')]");
        private By lblCreatedVersion = By.XPath("//td[1]//div/div");
        private By icnExpand = By.XPath("//span[@class='open-actionform mr-0']");
        private By drpVersion = By.XPath("(//tr[@class='table-row-body-custom'])[3]//div[@class='flex text-right w-100 dropdown-data-import-container ng-star-inserted']");
        private By lstVersions = By.XPath("(//tr[@class='table-row-body-custom'])[3]//span[@class='label']");
        private By btnAddVersion = By.XPath("//div[@class='large primary']/..");
        private By icnFilter = By.XPath("//div[@class='filterArea']");
        private By lblVersionName = By.XPath("//div[contains(text(),' Version Name ')]");
        private By lstVersionName = By.XPath("//td[1]//div/div");
        public void clickOnForwardRadioButton()
        {
            commonMethod.explicitWaitByVisibility(driver, rdoForward);
            commonMethod.clickElement(driver, rdoForward, "Click on Forward button");
        }
        public String enterVersionName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtVersionName);
            String name = text + DateTime.Now.Millisecond;
            commonMethod.enterKeys(driver, txtVersionName, name, "Entered Version name");
            return name;
        }
        public String enterVersionDescription(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtDescription);
            String name = text + DateTime.Now.Millisecond;
            commonMethod.enterKeys(driver, txtDescription, name, "Entered Version Description");
            return name;
        }
        public String getCreatedVersionName()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCreatedVersion);
            return commonMethod.getElementText(driver, lblCreatedVersion, "Get version Name");
        }
        public void clickOnExpand()
        {
            commonMethod.explicitWaitByVisibility(driver, icnExpand);
            commonMethod.clickElement(driver, icnExpand, "Click on Expand button");
        }
        public void clickOnVersionDropdown()
        {
            commonMethod.explicitWaitByVisibility(driver, drpVersion);
            commonMethod.clickElement(driver, drpVersion, "Click on Expand dropdown button");
        }
        public Boolean checkVersionsInMA(String name)
        {
            commonMethod.explicitWaitByVisibility(driver, lstVersions);
            return commonMethod.checkElementsByMatchingText(driver, lstVersions,name, "check version Name");
        }
        public void clickOnAddVersion()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddVersion);
            commonMethod.clickElement(driver, btnAddVersion, "Click on Add version button");
        }
        public void clickOnVersionNameFilter()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblVersionName);
            commonMethod.mouseHover(driver, lblVersionName);
            commonMethod.clickElement(driver, icnFilter, "Click on icnFilter button");
        }
        public Boolean checkVersionNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstVersionName);
            List<String> companies = commonMethod.getListElements(driver, lstVersionName, "Get Version names text");
            for (int i = 0; i < companies.Count; i++)
            {
                if (!companies[i].Contains(searchText))
                    return false;
            }
            return true;
        }
    }
}
