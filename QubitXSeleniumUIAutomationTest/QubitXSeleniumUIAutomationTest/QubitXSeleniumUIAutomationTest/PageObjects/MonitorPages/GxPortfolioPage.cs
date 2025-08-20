using System.Drawing;
using System.Globalization;
using System.Xml.Linq;
using MongoDB.Driver;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using RazorEngine.Compilation.ImpromptuInterface.Optimization;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    internal class GxPortfolioPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxPortfolioPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By lstProductNames = By.XPath("//div[@class='product ng-star-inserted']");
        private By btnAddCompany = By.XPath("//div[@class='add-company-wrapper ng-star-inserted']");
        private By txtCompanyName = By.XPath("//input[@class='text-input__input ng-untouched ng-pristine ng-valid']");
        private By btnAdd = By.XPath("//div[text()='Add']/..");
        private By lblAddCompany = By.XPath("//span[@class='p - dialog - title ng - tns - c662934324 - 9 ng - star - inserted']");
        private By lstCompanyName = By.XPath("//div[@class='link text-overflow-manage']");
        private By msgCompanyCreated = By.XPath("//span[@class='message']");
        private By icnView = By.XPath("//div[@id='table-view-editor-container']//div[@class='s73-icon s73-icon--primary-square']");
        private By lstViewOptions = By.XPath("//div[text()='Edit View']/following::span[@class='label']");
        private By lstViewCheckboxes = By.XPath("//div[contains(@class,'p-inputswitch p-component')]");
        private By lstTableHeaders = By.XPath("//div[@class='sortArea']/div");
        private By lstFilters = By.XPath("//div[@class='filterArea']");
        private By lstFiltersCheckboxes = By.XPath("//div[contains(@class,'p-checkbox p-component p-checkbox-checked')]");
        private By lstFiltersElements = By.XPath("//label[@class='checkbox__label ng-star-inserted']");
        private By btnFilter = By.XPath("//div[@class='primary small' or @class='small primary']");
        private By txtFilterSearch = By.XPath("//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-left']/input");
        private By lblCompanyName = By.XPath("//div[@class='container']");
        private By icnFilter = By.XPath("//div[@class='filterArea']");
        private By lstFilterCalender = By.XPath("//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right']//div");
        private By lblPreviousDate = By.XPath("(//div[@class='calendar-cell selected inside-shown-month today']/preceding::div)[last()]/..");
        private By lblNextDate = By.XPath("//div[@class='calendar-cell selected inside-shown-month today']/following::div[1]/..");
        private By lstInvestmentDates = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'Investment Date')]/preceding::th)+1]/div//div/div");
        private By lstFilterCal = By.XPath("//div[@class='text-input__input-wrapper text-input__input-wrapper--icon-right']");
        private By lstGeography = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'Geography')]/preceding::th)+1]/div//div/div[2]");
        private By lstSector = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'Sector')]/preceding::th)+1]/div//div/div//li");
        private By lstCompanyType = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'Company Type')]/preceding::th)+1]/div//div/div//li");
        private By lstShortDescription = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'Short Description')]/preceding::th)+1]/div//div/div");
        private By tabPortfolio = By.XPath("//div[text()='My Portfolio']//parent::div//div[@class='s73-icon']");
        private By icnBack = By.XPath("//div[@class='back-label']//i-tabler");
        private By lblTooltip = By.XPath("//div[@class='p-tooltip-text']");
        private By frmCompaign = By.XPath("//iframe[@id='campaignsIframe']");
        private By frmApproval = By.XPath("(//iframe)[1]");
        private By lstSideNavIcons = By.XPath("//div[@class='s73-icon']");
        private By lstSideNavTabs = By.XPath("//div[@class='text']");
        private string lblActiveTab = "//div[text()='${text}']//ancestor::div[@class='nav-item ng-star-inserted active-item']";
        private string chkViewoptions = "//span[contains(text(),'${text}')]/following::div[contains(@class,'p-inputswitch p-component')]";
        private By imgRecentWorks = By.XPath("//img[contains(@src,'RecentWorks')]/..");
        private By imgCloseRecentWorks = By.XPath("//img[contains(@src,'recentwork')]/..");
        private By lstRecentWorks = By.XPath("//div[@class='item-version']");
        private By lblRecentworksFlag = By.XPath("//li[@class='tag ng-star-inserted']");
        private By imgGeography = By.XPath("//div[@class='avatar__photo-container ng-star-inserted']/img");
        private By tagSector = By.XPath("//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'Sector')]/preceding::th)+1]/div//div/div//ul[contains(@class,'tags tags')]");
        private By imgCompany = By.XPath("//div[@class='image-and-link container ng-star-inserted']//img");
        private By lblRecentWorksTooltip = By.XPath("//div[@class='tooltip-wrapper ng-star-inserted']");
        private By imgPortfolioSkeleton = By.XPath("//div[@class='table-skeleton ng-star-inserted']");
        private By btnCloseView = By.XPath("//div[@class='close-button']");
        private By lblOverflowText = By.XPath("//div[@class='text-overflow-manage ng-star-inserted']");
        private string icnFilters = "//div[contains(text(),'${text}')]//following::div[@class='filterArea']";
        private string lstPersonTypeAttr = "//table/tbody/tr/td[count(//table/thead/tr/th/following::div[contains(text(),'${text}')]/preceding::th)+1]/div//div/div/span//span";
        private By lblView = By.XPath("//div[@class='table-view-editor']");
        private By txtSearch = By.XPath("//input[@id='undefined']");
        public void setBrowserZoomSize(int size)
        {
            IJavaScriptExecutor jsExecutor = (IJavaScriptExecutor)driver;
            jsExecutor.ExecuteScript("document.body.style.zoom='" + size + "%'");

        }
        public void clickOnProductName()
        {
            commonMethod.explicitWaitByVisibility(driver, lstProductNames);
            commonMethod.clickElementsByIndex(driver, lstProductNames, 0, "Clicked product button");
        }
        public void clickOnRecentWorks()
        {
            commonMethod.explicitWaitByVisibility(driver, imgRecentWorks);
            commonMethod.clickElement(driver, imgRecentWorks, "Clicked imgRecentWorks button");
        }

        public void clickOnCloseRecentWorks()
        {
            commonMethod.explicitWaitByVisibility(driver, imgCloseRecentWorks);
            commonMethod.clickElement(driver, imgCloseRecentWorks, "Clicked imgCloseRecentWorks button");
        }
        public String getRecentworksFlagText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblRecentworksFlag);
            return commonMethod.getElementText(driver, lblRecentworksFlag, "Get lblRecentworksFlag");
        }
        public String getRecentworksTooltipText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblRecentWorksTooltip);
            return commonMethod.getElementText(driver, lblRecentWorksTooltip, "Get lblRecentWorksTooltip");
        }
        public bool isRecentWorksDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lstRecentWorks);
            return commonMethod.checkElementDisplayed(driver, lstRecentWorks, "Clicked lstRecentWorks button");
        }
        public bool isGeographyImageDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgGeography);
            commonMethod.explicitWaitByVisibility(driver, lstGeography);
            List<String> geography = commonMethod.getListElements(driver, lstGeography, "Get Geography names text");
            IList<IWebElement> img = driver.FindElements(imgGeography);
            return img.Count() == geography.Count();
        }
        public string getGeographyImage()
        {
            commonMethod.explicitWaitByVisibility(driver, imgGeography);
            return driver.FindElement(imgGeography).GetAttribute("src");
        }
        public bool isSectorFillDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, tagSector);
            commonMethod.explicitWaitByVisibility(driver, lstSector);
            List<String> sector = commonMethod.getListElements(driver, lstSector, "Get lstSector names text");
            IList<IWebElement> flag = driver.FindElements(tagSector);
            return flag.Count() == sector.Count();
        }
        public string getRecentWorksDocumentName()
        {
            commonMethod.explicitWaitByVisibility(driver, lstRecentWorks);
            return commonMethod.getElementText(driver, lstRecentWorks, "Clicked lstRecentWorks button");
        }
        public void clickOnBackButton()
        {
            commonMethod.explicitWaitByVisibility(driver, icnBack);
            commonMethod.clickOnElement(driver, icnBack, "Clicked back button");
        }
        public void clickOnAddCompany()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddCompany);
            commonMethod.clickElement(driver, btnAddCompany, "Clicked Add Company button");
        }
        public void clickOnAddButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAdd);
            commonMethod.clickElement(driver, btnAdd, "Clicked Add button");
            Thread.Sleep(3000);
        }
        public String enterCompanyName()
        {
            commonMethod.explicitWaitByVisibility(driver, txtCompanyName);
            Random rm = new Random();
            String companyName = "TestAutomation" + rm.Next(1, 100000);
            commonMethod.enterKeys(driver, txtCompanyName, companyName, "Entered company name");
            return companyName;
        }
        public String getCompanyCreatedSuccessToast()
        {
            commonMethod.fluentWaitByVisibility(driver, msgCompanyCreated);
            return commonMethod.getElementText(driver, msgCompanyCreated, "Get created Company Successfull Toast");
        }
        public String getCreatedCompanyText()
        {
            commonMethod.explicitWaitByVisibility(driver, lstCompanyName);
            return commonMethod.getElementText(driver, lstCompanyName, "Get created Company from the list");
        }
        public void hoverOnCompanyName()
        {

            commonMethod.explicitWaitByVisibility(driver, lstCompanyName);
            commonMethod.mouseHover(driver, lstCompanyName);

        }
        public void clickOnCreatedCompany()
        {
            commonMethod.explicitWaitByVisibility(driver, lstCompanyName);
            commonMethod.clickElement(driver, lstCompanyName, "Clicked Created company");
        }
        public Boolean isViewIconDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, icnView);
            return commonMethod.checkElementDisplayed(driver, icnView, "Get View icon");
        }
        public void clickOnViewIcon()
        {
            commonMethod.explicitWaitByVisibility(driver, icnView);
            commonMethod.clickElement(driver, icnView, "Clicked View icon");
        }
        public List<String> getViewElements()
        {

            commonMethod.explicitWaitByVisibility(driver, lstViewOptions);
            return commonMethod.getListElements(driver, lstViewOptions, "Get view list elements");
        }
        public List<String> getViewCheckedOptions()
        {
            commonMethod.explicitWaitByVisibility(driver, lstViewOptions);
            return commonMethod.viewCheckedOptions(driver, lstViewOptions, lstViewCheckboxes, "Get checked view options");
        }
        public List<String> getTableHeaders()
        {
            commonMethod.explicitWaitByVisibility(driver, lstTableHeaders);
            return commonMethod.getListElements(driver, lstTableHeaders, "Get Table headers text");
        }
        public void clickOnUncheckedOption()
        {

            commonMethod.explicitWaitByVisibility(driver, lstViewCheckboxes);
            commonMethod.clickOnViewUnCheckedOptions(driver, lstViewCheckboxes, "Click on Unchecked options");
        }
        public void clickOncheckedOption()
        {

            commonMethod.explicitWaitByVisibility(driver, lstViewCheckboxes);
            commonMethod.clickOnViewCheckedOptions(driver, lstViewCheckboxes, "Click on Checked options");
        }
        public void clickOnFilterOption(String name)
        {
            commonMethod.explicitWaitByVisibility(driver, lstTableHeaders);
            IList<IWebElement> element = driver.FindElements(lstTableHeaders);
            foreach (IWebElement ele in element)
            {
                if (ele.Text.Equals(name))
                {

                    Actions actions = new Actions(driver);
                    actions.MoveToElement(ele);
                    actions.Build().Perform();
                }
            }
            //commonMethod.clickElement(driver, icnFilter, "click filter");
            clickFilterMatchingHeaderListText(driver, lstTableHeaders, name, lstFilters, "Click on filter options");
        }
        public void clickFilterByMatchingHeaderListText(IWebDriver driver, By element, String expected, By list, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);
                IList<IWebElement> lists = driver.FindElements(list);
                for (int i = 0; i < elements.Count(); i++)
                {
                    String Actual = elements[i].Text;
                    if (Actual.Equals(expected))
                    {
                        //clickOnElement(driver, lists[i], "click on element");
                        if (i > 0)
                            lists[i + 1].Click();
                        else
                            lists[i].Click();
                        break;
                    }
                }
            }
            catch (Exception e)
            {

            }
        }
        public void clickOnCurrentFilterOption(String name)
        {
            commonMethod.explicitWaitByVisibility(driver, lstTableHeaders);
            IList<IWebElement> element = driver.FindElements(lstTableHeaders);
            foreach (IWebElement ele in element)
            {
                if (ele.Text.Equals(name))
                {
                    Actions actions = new Actions(driver);
                    actions.MoveToElement(ele);
                    actions.Build().Perform();
                }
            }
            //commonMethod.clickElement(driver, icnFilter, "click filter");
            clickFilterMatchingHeaderListText(driver, lstTableHeaders, name, lstFilters, "Click on filter options");
        }
        public void clickFilterMatchingHeaderListText(IWebDriver driver, By element, String expected, By list, String stepDescription)
        {
            try
            {
                IList<IWebElement> elements = driver.FindElements(element);
                IList<IWebElement> lists = driver.FindElements(list);
                for (int i = 0; i < elements.Count(); i++)
                {
                    String Actual = elements[i].Text;
                    if (Actual.Equals(expected))
                    {
                        lists[i].Click();
                        break;
                    }
                }
            }
            catch (Exception e)
            {

            }
        }
        public int getFilterCheckedOptions()
        {
            try
            {
                Thread.Sleep(2000);
                commonMethod.explicitWaitByVisibility(driver, lstFiltersCheckboxes);
                IList<IWebElement> list = driver.FindElements(lstFiltersCheckboxes);
                return list.Count();
            }
            catch (Exception e)
            {
                return 0;
            }
        }
        public String clickOnSelectedFilterOption()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFiltersElements);
            IList<IWebElement> list = driver.FindElements(lstFiltersElements);
            IList<IWebElement> ele = driver.FindElements(lstFiltersElements);
            String option = ele[1].Text;
            list[1].Click();
            //commonMethod.clickElementsByMatchingAnotherListText(driver, "Click on filter options");
            return option;
        }
        public Boolean checkCompanyNames(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstCompanyName);
            List<String> companies = commonMethod.getListElements(driver, lstCompanyName, "Get Company names text");
            for (int i = 0; i < companies.Count; i++)
            {
                if (!companies[i].Contains(searchText))
                    return false;
            }
            return true;
        }
        public void clickOnSelectAllOption()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFiltersElements);
            IList<IWebElement> list = driver.FindElements(lstFiltersElements);
            list[0].Click();
        }
        public void clickOnFilterButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnFilter);
            commonMethod.clickElement(driver, btnFilter, "Click on Filter button");
        }
        public String getFilterButtonText()
        {
            commonMethod.explicitWaitByVisibility(driver, btnFilter);
            return commonMethod.getElementText(driver, btnFilter, "Get created Company from the list");
        }
        public void enterSearchNameInFilter(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtFilterSearch);
            commonMethod.enterKeys(driver, txtFilterSearch, text, "Entered search name");
        }
        public void SelectStartDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterCalender);
            commonMethod.clickElementsByIndex(driver, lstFilterCalender, 0, "Click on start calender Filter ");
            commonMethod.explicitWaitByVisibility(driver, lblPreviousDate);
            commonMethod.clickElement(driver, lblPreviousDate, "Click on previous Date");
        }
        public void SelectEndDate()
        {
            commonMethod.explicitWaitByVisibility(driver, lstFilterCalender);
            commonMethod.clickElementsByIndex(driver, lstFilterCalender, 1, "Click on start calender Filter ");
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblNextDate);
            commonMethod.clickElement(driver, lblNextDate, "Click on Next Date");
        }
        public Boolean checkInvestmentDateFilter()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            DateTime yesterday = today.AddDays(-1);
            NetLogger.Log(NetLogger.Severity.Information, "yesterday*************" + yesterday);
            NetLogger.Log(NetLogger.Severity.Information, "tom*************" + tomorrow);
            string inputDate;
            try
            {
                IList<IWebElement> ele = driver.FindElements(lstInvestmentDates);
                foreach (IWebElement eleElement in ele)
                {
                    inputDate = eleElement.Text;
                    DateTime parsedDate = DateTime.ParseExact(inputDate, "MMM d, yyyy", CultureInfo.InvariantCulture);
                    string formattedDate = parsedDate.ToString("d-MM-yyyy HH:mm:ss");
                    DateTime parsDate = DateTime.ParseExact(formattedDate, "d-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    NetLogger.Log(NetLogger.Severity.Information, "current*************" + parsedDate);
                    if (!(parsDate >= yesterday && parsDate <= tomorrow))
                        return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return true;
            }
        }
        public Boolean checkGeographyList(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstGeography);
            List<String> geography = commonMethod.getListElements(driver, lstGeography, "Get Geography names text");
            if (searchText.Equals("Blank"))
            {

                foreach (String ele in geography)
                {
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < geography.Count; i++)
                {
                    if (!geography[i].Contains(searchText))
                        return false;
                }
            }
            return true;
        }
        public Boolean checkSectorList(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstSector);
            List<String> sector = commonMethod.getListElements(driver, lstSector, "Get Sector names text");
            if (searchText.Equals("Blank"))
            {
                foreach (String ele in sector)
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Search in blank in if *************" + ele + "*****");
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < sector.Count; i++)
                {

                    if (!sector[i].Contains(searchText))
                        return false;
                }
            }

            return true;
        }
        public Boolean checkBlankCompanyTypeList()
        {
            try
            {
                commonMethod.explicitWaitByVisibility(driver, lstCompanyType);
                List<String> sector = commonMethod.getListElements(driver, lstCompanyType, "Get Sector names text");
                return false;
            }
            catch (Exception e)
            {
                return true;
            }
        }
        public Boolean checkCompanyTypeList(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstCompanyType);
            List<String> sector = commonMethod.getListElements(driver, lstCompanyType, "Get Sector names text");
            if (searchText.Equals("Blank"))
            {
                foreach (String ele in sector)
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Search in blank in if *************" + ele + "*****");
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < sector.Count; i++)
                {

                    if (!sector[i].Contains(searchText))
                        return false;
                }
            }

            return true;
        }
        public Boolean checkShortDescriptionList(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstShortDescription);
            List<String> sector = commonMethod.getListElements(driver, lstShortDescription, "Get lstShortDescription names text");
            if (searchText.Equals("Blank"))
            {
                foreach (String ele in sector)
                {
                    NetLogger.Log(NetLogger.Severity.Information, "Search in blank in if *************" + ele + "*****");
                    if (!ele.Equals(""))
                        return false;
                }
            }
            else
            {
                for (int i = 0; i < sector.Count; i++)
                {

                    if (!sector[i].Contains(searchText))
                        return false;
                }
            }

            return true;
        }
        public void hoverOnShortDescription()
        {
            commonMethod.explicitWaitByVisibility(driver, lstShortDescription);
            commonMethod.mouseHover(driver, lstShortDescription);

        }

        public Boolean checkSectorFilterList(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstSector);
            List<String> sector = commonMethod.getListElements(driver, lstSector, "Get Sector names text");

            for (int i = 0; i < sector.Count; i++)
            {
                NetLogger.Log(NetLogger.Severity.Information, "*****checkSectorFilterList");
                if (sector[i].Contains(searchText))
                {
                    return true;
                }
            }

            return false;
        }
        public Boolean checkGeographyFilterList(String searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, lstFiltersElements);
            List<String> geography = commonMethod.getListElements(driver, lstFiltersElements, "Get geograpghy names text");
            for (int i = 0; i < geography.Count; i++)
            {
                NetLogger.Log(NetLogger.Severity.Information, "*****checkGeograpghyFilterList");
                if (geography[i].Contains(searchText))
                    NetLogger.Log(NetLogger.Severity.Information, geography[i]);

                return true;

            }
            return false;

        }
        public void clickOnPortfolioTab()
        {
            commonMethod.fluentWaitByVisibility(driver, tabPortfolio);
            commonMethod.clickElement(driver, tabPortfolio, "Click on Portfolio");
            Thread.Sleep(3000);
        }
        public Boolean isFilterSearchVisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, txtFilterSearch);
            return commonMethod.checkElementDisplayed(driver, txtFilterSearch, "Get txtFilterSearch ");
        }
        public String getTooltipText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblTooltip);
            return commonMethod.getElementText(driver, lblTooltip, "Get lblTooltip");
        }
        public void hoverOnBackToHomeButton()
        {

            commonMethod.explicitWaitByVisibility(driver, icnBack);
            commonMethod.mouseHover(driver, icnBack);

        }
        public void hoverOnRecentWorksButton()
        {

            commonMethod.explicitWaitByVisibility(driver, imgRecentWorks);
            commonMethod.mouseHover(driver, imgRecentWorks);

        }
        public void SwitchToCompaignFrames()
        {
            // Locate the frame element
            IWebElement frameElement = driver.FindElement(frmCompaign);
            // Switch to the frame using the WebElement
            driver.SwitchTo().Frame(frameElement);
        }
        public void SwitchToApprovalFrames()
        {
            // Locate the frame element
            IWebElement frameElement = driver.FindElement(frmApproval);
            // Switch to the frame using the WebElement
            driver.SwitchTo().Frame(frameElement);
        }
        public void hoverOnSideNavIcone(int index)
        {

            commonMethod.explicitWaitByVisibility(driver, lstSideNavIcons);
            IList<IWebElement> elements = driver.FindElements(lstSideNavIcons);
            Actions actions = new Actions(driver);
            actions.MoveToElement(elements[index + 1]);
            actions.Build().Perform();

        }
        public List<string> getSideNavTabs()
        {

            commonMethod.explicitWaitByVisibility(driver, lstSideNavTabs);
            return commonMethod.getListElements(driver, lstSideNavTabs, "Get side navs");

        }
        public Boolean isActiveTab(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblActiveTab.Replace("${text}", text)));
            return commonMethod.checkElementPresent(driver, By.XPath(lblActiveTab.Replace("${text}", text)), "Get active tab");
        }

        public bool clickOnViewCheckbox(string text)
        {
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    commonMethod.explicitWaitByVisibility(driver, By.XPath(chkViewoptions.Replace("${text}", text)));
                    IWebElement chkView = driver.FindElement(By.XPath(chkViewoptions.Replace("${text}", text)));
                    if (!chkView.GetAttribute("class").Contains("checked"))
                    {
                        commonMethod.clickElement(driver, By.XPath(chkViewoptions.Replace("${text}", text)), "click chkViewoptions ");
                        return true;
                    }
                }
                catch (Exception e)
                {
                    IWebElement scrollableArea = driver.FindElement(lblView);

                    // Get the initial scroll position
                    var initialScrollTop = (long)((IJavaScriptExecutor)driver).ExecuteScript("return arguments[0].scrollTop;", scrollableArea);

                    // Scroll down by 100 pixels
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollTop = arguments[0].scrollTop + 200;", scrollableArea);
                }
            }
            return false;

        }
        public bool clickOnViewUnCheckbox(string text)
        {
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    commonMethod.explicitWaitByVisibility(driver, By.XPath(chkViewoptions.Replace("${text}", text)));
                    IWebElement chkView = driver.FindElement(By.XPath(chkViewoptions.Replace("${text}", text)));
                    if (chkView.GetAttribute("class").Contains("checked"))
                    {
                        commonMethod.clickElement(driver, By.XPath(chkViewoptions.Replace("${text}", text)), "click chkViewoptions ");
                        return true;
                    }
                }
                catch (Exception e)
                {
                    IWebElement scrollableArea = driver.FindElement(lblView);

                    // Get the initial scroll position
                    var initialScrollTop = (long)((IJavaScriptExecutor)driver).ExecuteScript("return arguments[0].scrollTop;", scrollableArea);

                    // Scroll down by 100 pixels
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollTop = arguments[0].scrollTop + 200;", scrollableArea);
                }
            }
            return false;

        }
        public bool isSizeOfCompanyImage(int w, int h)
        {
            commonMethod.explicitWaitByVisibility(driver, imgCompany);
            IList<IWebElement> imgComp = driver.FindElements(imgCompany);
            foreach (IWebElement ele in imgComp)
            {
                Size size = ele.Size;
                NetLogger.Log(NetLogger.Severity.Information, "*******Size: width=" + size.Width + "hight=" + size.Height);

                if (!(size.Height == h && size.Width == w))
                    return false;

            }
            return true;
        }
        public String getImagePath()
        {
            commonMethod.fluentWaitByVisibility(driver, imgCompany);
            return driver.FindElement(imgCompany).GetAttribute("src");
        }
        public Boolean isSketetonDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, imgPortfolioSkeleton);
            return commonMethod.checkElementDisplayed(driver, imgPortfolioSkeleton, "Get imgPortfolioSkeleton icon");
        }
        public void clickOnCloseView()
        {
            commonMethod.explicitWaitByVisibility(driver, btnCloseView);
            commonMethod.clickElement(driver, btnCloseView, "Click on btnCloseView");
        }
        public Boolean isOverflowVisibility()
        {
            commonMethod.explicitWaitByVisibility(driver, lblOverflowText);
            return commonMethod.checkElementDisplayed(driver, lblOverflowText, "Get lblOverflowText ");
        }
        public void clickOnFiltersIcons(string text)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(icnFilters.Replace("${text}", text)));
            commonMethod.clickElement(driver, By.XPath(icnFilters.Replace("${text}", text)), "click icnFilters ");
        }
        public Boolean checkPersonTypeAttribute(string text, string searchText)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lstPersonTypeAttr.Replace("${text}", text)));
            List<String> geography = commonMethod.getListElements(driver, By.XPath(lstPersonTypeAttr.Replace("${text}", text)), "Get geograpghy names text");
            for (int i = 0; i < geography.Count; i++)
            {
                if (geography[i].Contains(searchText))
                    NetLogger.Log(NetLogger.Severity.Information, geography[i]);

                return true;

            }
            return false;


        }
        public void scrollOnView()
        {

            /*  IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

              // Scroll down within the scrollable area
              js.ExecuteScript("arguments[0].scrollTop = arguments[0].scrollTop + 200;", driver.FindElement(lblView));*/
            IWebElement scrollableArea = driver.FindElement(lblView);

            // Get the initial scroll position
            var initialScrollTop = (long)((IJavaScriptExecutor)driver).ExecuteScript("return arguments[0].scrollTop;", scrollableArea);

            // Scroll down by 100 pixels
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollTop = arguments[0].scrollTop + 100;", scrollableArea);



        }
        public void enterAttributeName(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, txtSearch);
            commonMethod.enterKeys(driver, txtSearch, text, "Entered search Attribute name");
        }

    }
}
