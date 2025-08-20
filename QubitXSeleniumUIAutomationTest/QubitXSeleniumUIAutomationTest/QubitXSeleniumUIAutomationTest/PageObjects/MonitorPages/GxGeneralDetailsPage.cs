using NUnit.Framework;
using OfficeOpenXml;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.XPath;

namespace QubitXSeleniumUIAutomationTest.PageObjects.MonitorPages
{
    internal class GxGeneralDetailsPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public GxGeneralDetailsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private By lblCompanyName = By.XPath("//div[@class='company-title']");
        //private By lstGeneralDetailsLabels = By.XPath("//div[@class='row descriptionRow' or @class='row ng-star-inserted']/div[1]");      
        private By icnCross = By.XPath("//i[@class='fas fa-times close-icon cursor-pointer gd-close ng-star-inserted']");
        private By txtCompanyCode = By.XPath("//input[@placeholder='Company code']");
        //private By lblCompanyCode = By.XPath("//div[contains(text(),' Company Code ')]//following::div");
        private By txtBusinessUnit = By.XPath("//div[contains(@class,'modal-content')]//input[contains(@class,'mat-input-element mat-form-field-autofill-control ng-tns')]");
        private By tabPortfolio = By.XPath("//li[text()=' Portfolio ']");
        private By lblBusinessUnit = By.XPath("//div[contains(text(),' Business Unit')]/following::li");
        private By btnEdit = By.XPath("//div[@class='secondary small']/..");
        private By lnkProduct = By.XPath("//span[@class='add-link']");
        //private By lstAddProductTexts = By.XPath("//div[@class='modal-dialog modal-dialog-centered modal-lg']//input[contains(@class,'mat-input-element mat-form-field-autofil')]");
        private By lblAddProduct = By.XPath("//div[@class='modal-dialog modal-dialog-centered modal-lg']//div[contains(@class,'modal-header product-header')]");
        //private By txtProductDescription = By.XPath("//div[@class='modal-dialog modal-dialog-centered modal-lg']//textarea");
        private By lblAddedProductDetails = By.XPath("//span[@class='mat-tooltip-trigger']");
        private By lblSavedAddressDetails = By.XPath("//div[text()=' Office Address ']//following::div[1]//td");
        private By lblSavedProductDetails = By.XPath("//div[text()=' Products ']//following::div[1]//td");
        private By lblSavedCompetitorsDetails = By.XPath("//div[text()=' Competitors ']//following::div[1]//td");
        private By lblAddedAcquisitionDetails = By.XPath("//div[@class='row acquisition-row']//span[@class='mat-tooltip-trigger']");
        private By lblAddedCompetitorsDetails = By.XPath("//div[@class='row competitorsRow descriptionRow']//span[@class='mat-tooltip-trigger']");
        private By lblAddBusinessUnit = By.XPath("//div[@class='modal-header mbu-header']");
        //private By lblAddedBusinessUnitDetails = By.XPath("(//tr)[8]//span[@class='mat-tooltip-trigger']");
        // private By lblSavedBusinessUnitDetails = By.XPath("//div[@class='image-and-title container ng-star-inserted']/div");
        private By lblSavedFinalProductDetails = By.XPath("(//tr)[4]//div[@class='ng-star-inserted']");
        private By btnSecurityDropdown = By.XPath("//div[@class='modal-dialog modal-dialog-centered modal-lg']//div[contains(@class,'mat-select-arrow-wrapper ng')]");
        private By lblFinalSavedCompetitorsDetails = By.XPath("(//tr)[8]//div[@class='ng-star-inserted']");
        private By imgUploadedLogo = By.XPath("//img[@class='company-logo mr-2 ng-star-inserted']");
        private By lstGDTexts = By.XPath("//div[@class='row descriptionRow' or @class='row ng-star-inserted']/div[2]//input");
        private By lstGDTextAreas = By.XPath("//div[@class='row descriptionRow' or @class='row ng-star-inserted']/div[2]//textarea");
        private By lstSavedGDTextDetails = By.XPath("//div[@class='description']");
        private By imgLogo = By.XPath("//img[@class='selectedCompanyLogo']");
        private By btnInstrumentSave = By.XPath("//div[text()='Add Instrument ']/following::button[text()='Save']");
        private By txtClientSector = By.XPath("(//input[contains(@class,'p-element')])[5]");
        private By txtGeography = By.XPath("(//input[contains(@class,'p-element')])[6]");
        private String lblCommonSpanText = "//span[text()='${text}']";
        private By lstUploadsItems = By.XPath("(//div[@id='list-items'])[4]//div/div/span[1]");
        private By lstGetAllTemplatesItems = By.XPath("(//div[@id='list-items'])[3]//div/div/span[1]");
        private By lstGeneralDetailsBulkupload = By.XPath("//td//div/div[1]");
        private By lstSupportingDocumentItems = By.XPath("(//div[@id='list-items'])[2]//div/div/span[1]");
        private By lstSearchedAttributeDetails = By.XPath("//tbody//tr[1]/td");


        //new XPaths

        private By btnAddData = By.XPath("//div[text()=' Add Data ']");
        private By btnDisabeAddData = By.XPath("//div[@class='disabled large']");
        private By lstGeneralDetailsLabels = By.XPath("//label[contains(@class,'label ng-star-inserted') or @class='headerStyle'] | //div[contains(@class,'headerStyle')]");
        private By lstCancelSaveLabels = By.XPath("//div[@class='saveCancelBtn ng-star-inserted']//div//div");
        private By lblCompanyCode = By.XPath("(//div[@class='title']/following-sibling::div)[2]");
        private By fileimgLogo = By.XPath("//input[@class='file-uploader-input']");
        private By txtGeneralDetails = By.XPath("//input[contains(@class,'text-input__input')]");
        private By txtGeneralDetailsTextAreas = By.XPath("//div[@class='textarea']//textarea");
        private By btnSave = By.XPath("(//div[@class='large primary'])[1]");
        private By btnAddProduct = By.XPath("//div[text()=' Add Product ']");
        private By lstAddProductTexts = By.XPath("//div[@class='modal__body']//div[@class='text-input__input-wrapper']//input");
        private By txtProductDescription = By.XPath("//div[@class='modal__body']//div[@class='textarea']//textarea");
        private By btnAdd = By.XPath("//div[contains(@class,'modal__action-buttons')]//div[@class='large primary']");
        private By lstAddedProductDetails = By.XPath("//div[@class='product-list productTable ng-star-inserted']//div[@class='container']//div[@class='ng-star-inserted']");
        private By btnAddNewAddress = By.XPath("(//div[@class='large secondary'])[2]");
        private By lstAddOfficeAddressTexts = By.XPath("//input[@placeholder='Enter']");
        private By lstAddedAddressDetails = By.XPath("//div[@class='attributeTable addresTable ng-star-inserted']//div[@class='container']//div[@class='ng-star-inserted']");
        private By lstAddAcquisitionsDetails = By.XPath("//div[@class='modal__body']//input | //div[@class='modal__body']//textarea");
        private By lstAddedAcquisitionsDetails = By.XPath("//div[@class='row acq-row acquisition-row']//div[@class='container']//div[@class='ng-star-inserted']");
        private By lblAddedAcquisitionDateDetails = By.XPath("(//div[@class='row acq-row acquisition-row']//div[@class='container']//div[@class='ng-star-inserted'])[6]");
        private By lstSavedAddAcquisitionDetails = By.XPath("//div[text()=' Acquisitions ']//following::div[1]//td");
        private By lblSavedAddAcquisitionDateDetails = By.XPath("//div[text()=' Acquisitions ']//following::div[1]//td[1]");
        private By btnCalender = By.XPath("//div[@class='archive-body']//div//i-tabler[@class='itabler-icon']");
        private By lstDates = By.XPath("//div[contains(@class,'calendar-cell not-selected inside-shown-month')]//span");
        private By lstAddCompetitorsDetails = By.XPath("//div[@class='modal__body']//input | //div[@class='modal__body']//textarea");
        private By lstAddedCompetitorsDetails = By.XPath("//div[@class='row competitorsRow descriptionRow']//div[@class='container']//div[@class='ng-star-inserted']");
        private By txtBusinessUnitName = By.XPath("//div[@class='modal__body']//input");
        private By lblAddedBusinessUnitDetails = By.XPath("//div[contains(text(),' Business Unit Name ')]/following::div[@class='ng-star-inserted']");
        private By drpSecurityType = By.XPath("//div[@class='securityDrodown']");
        private By lstProfileAttributes = By.XPath("//div[@id='bodyProfile']//label");
        private By btnUpload = By.XPath("//div[text()=' Upload ']");
        private By lstAddedInstrumentDetails = By.XPath("//div[@class='row table-row securitiesList']//div[@class='container']//div[@class='ng-star-inserted']");
        public void clickOnAddDataButton() //div[@class='modal__body']//div[@class='textarea']//textarea
        {
            Thread.Sleep(2000);
            commonMethod.fluentWaitByVisibility(driver, btnAddData);
            try
            {
                if (commonMethod.checkElementPresent(driver, btnDisabeAddData, "Check disable add data button"))
                {
                    NetLogger.Log(NetLogger.Severity.Exception, "Disable Add Data Button Displayed");
                    driver.Navigate().Refresh();
                    commonMethod.clickElement(driver, btnAddData, "click on Add Data Button");
                }
            }

            catch (Exception e)
            {
                commonMethod.fluentWaitByVisibility(driver, btnAddData);
                commonMethod.clickElement(driver, btnAddData, "Click on Add data");
            }
        }

        public void clickOnAddData()
        {
            commonMethod.clickElement(driver, btnAddData, "Click on Add data");
        }
        public List<String> getGeneralDetailsLabels()
        {
            commonMethod.explicitWaitByVisibility(driver, lstGeneralDetailsLabels);
            return commonMethod.getListElements(driver, lstGeneralDetailsLabels, "Get General details list elements");
        }

        public List<String> getCancelSaveLabels()
        {

            commonMethod.explicitWaitByVisibility(driver, lstCancelSaveLabels);
            return commonMethod.getListElements(driver, lstCancelSaveLabels, "Get General details list elements");
        }

        public Boolean checkCompanyCodeLabel()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompanyCode);
            return commonMethod.checkElementDisplayed(driver, lblCompanyCode, "Get Cancel element");
        }

        public String getCompanyCodeLabelText()
        {
            commonMethod.explicitWaitByVisibility(driver, lblCompanyCode);
            return commonMethod.getElementText(driver, lblCompanyCode, "Get CompanyCode");
        }


        public void uploadCompanyLogo(String path)
        {
            commonMethod.explicitWaitByVisibility(driver, fileimgLogo);
            commonMethod.fileUpload(driver, fileimgLogo, path, "Upload logo");
        }

        public void enterGeneralDetails(String legalName, String website)
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, txtGeneralDetails);
            commonMethod.enterKeysByIndex(driver, txtGeneralDetails, 0, legalName, "Entered legalName");
            Thread.Sleep(2000);
            commonMethod.enterKeysByIndex(driver, txtGeneralDetails, 2, website, "Entered website");
        }

        public void enterGDTextAreaDetails(String shortDesc, String desc, String geographExpl)
        {
            commonMethod.explicitWaitByVisibility(driver, txtGeneralDetailsTextAreas);
            commonMethod.enterKeysByIndex(driver, txtGeneralDetailsTextAreas, 0, shortDesc, "Entered shortDesc");
            commonMethod.enterKeysByIndex(driver, txtGeneralDetailsTextAreas, 1, desc, "Entered desc");
            commonMethod.enterKeysByIndex(driver, txtGeneralDetailsTextAreas, 2, geographExpl, "Entered geographExpl");
        }

        public void clickOnSaveButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnSave);
            commonMethod.clickElement(driver, btnSave, "click on Save Button");
        }
        public void scrollToButtom()
        {
            commonMethod.scrollToBottom(driver, "scroll to buttom");
        }
        public List<String> getSavedGDDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSavedGDTextDetails);
            List<String> elementsText = new List<String>();

            IList<IWebElement> elements = driver.FindElements(lstSavedGDTextDetails);
            for (int i = 0; i < elements.Count && i <= 9; i++) // Start from index 0 and limit to index 5
            {
                elementsText.Add(elements[i].Text);
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
            }
            return elementsText;
        }
        public List<String> getSavedDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSavedGDTextDetails);
            List<String> elementsText = new List<String>();

            IList<IWebElement> elements = driver.FindElements(lstSavedGDTextDetails);
            for (int i = 0; i < elements.Count; i++) // Start from index 0 and limit to index 5
            {
                elementsText.Add(elements[i].Text);
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
            }
            return elementsText;
        }
        public void clickOnAddProductButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddProduct);
            commonMethod.clickElement(driver, btnAddProduct, "click on Add Product");
        }

        public void clickOnAddButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAdd);
            commonMethod.clickElement(driver, btnAdd, "click on Add Button");
        }

        public List<String> getAddedProductDetailsLabels()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddedProductDetails);
            List<String> elementsText = new List<String>();
            IList<IWebElement> elements = driver.FindElements(lstAddedProductDetails);
            for (int i = 0; i < elements.Count && i < 9; i++) // Start from index 5 and limit to index 9
            {
                elementsText.Add(elements[i].Text);
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
            }
            return elementsText;
        }
        public void clickOnAddNewAddressButton()
        {
            commonMethod.explicitWaitByVisibility(driver, btnAddNewAddress);
            commonMethod.clickElement(driver, btnAddNewAddress, "click on Add New Address Button");
        }

        public void enterAddOfficeAddressDetails(String address_title, String address)
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddOfficeAddressTexts);
            commonMethod.enterKeysByIndex(driver, lstAddOfficeAddressTexts, 0, address_title, "Enter Address Title");
            commonMethod.enterKeysByIndex(driver, lstAddOfficeAddressTexts, 1, address, "Enter Address");
        }

        public List<String> getAddedAddressDetailsLabels()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddedAddressDetails);
            List<String> elementsText = new List<String>();
            IList<IWebElement> elements = driver.FindElements(lstAddedAddressDetails);
            /* for (int i = 3; i < elements.Count && i < 5; i++) // Start from index 5 and limit to index 9
             {
                 elementsText.Add(elements[i].Text);
                 NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
             }*/
            return commonMethod.getListElementsText(driver, lstAddedAddressDetails,"list ele");

        }

        public void enterAddAquisitionsDetails(String target, String aquirer, String size)
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddAcquisitionsDetails);
            // commonMethod.enterKeysByIndex(driver, lstAddAcquisitionsDetails, 0, formattedDate, "Entered Date");
            commonMethod.enterKeysByIndex(driver, lstAddAcquisitionsDetails, 1, target, "Entered target");
            commonMethod.enterKeysByIndex(driver, lstAddAcquisitionsDetails, 2, aquirer, "Entered aquirer");
            commonMethod.enterKeysByIndex(driver, lstAddAcquisitionsDetails, 3, size, "Entered size");
        }

        public void setDate(String strdate)
        {
            commonMethod.explicitWaitByVisibility(driver, btnCalender);
            commonMethod.clickElement(driver, btnCalender, "click on Add New Address Button");
            commonMethod.explicitWaitByVisibility(driver, lstDates);
            commonMethod.clickElementsByMatchingText(driver, lstDates, strdate, "click on Date");
        }

        public List<String> getAddedAcquisitionsDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddedAcquisitionsDetails);
            List<String> elementsText = new List<String>();
            IList<IWebElement> elements = driver.FindElements(lstAddedAcquisitionsDetails);
            for (int i = 0; i < elements.Count && i < 9; i++) // Start from index 5 and limit to index 9
            {
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
                elementsText.Add(elements[i].Text);

            }
            return elementsText;
        }

        public String getAddedAcquisitionDateDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblAddedAcquisitionDateDetails);
            return commonMethod.getElementText(driver, lblAddedAcquisitionDateDetails, "Get Added Acquisition details list elements");

        }

        public List<String> getSavedAddAcquisitionsDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSavedAddAcquisitionDetails);
            List<String> elementsText = new List<String>();
            IList<IWebElement> elements = driver.FindElements(lstSavedAddAcquisitionDetails);
            for (int i = 1; i < elements.Count && i < 4; i++) // Start from index 1 and limit to index 4
            {
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
                elementsText.Add(elements[i].Text);

            }
            return elementsText;
        }


        public String getSavedAddAcquisitionDateDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lblSavedAddAcquisitionDateDetails);
            return commonMethod.getElementText(driver, lblSavedAddAcquisitionDateDetails, "Get Added Acquisition details list elements");

        }
        public void enterAddCompetitorsDetails(String name, String details, String company, String source)
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddCompetitorsDetails);
            commonMethod.enterKeysByIndex(driver, lstAddCompetitorsDetails, 0, name, "Entered Date");
            commonMethod.enterKeysByIndex(driver, lstAddCompetitorsDetails, 1, details, "Entered target");
            commonMethod.enterKeysByIndex(driver, lstAddCompetitorsDetails, 2, company, "Entered aquirer");
            commonMethod.enterKeysByIndex(driver, lstAddCompetitorsDetails, 3, source, "Entered size");
        }

        public List<String> getAddedCompetitorsDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddedCompetitorsDetails);
            List<String> elementsText = new List<String>();
            IList<IWebElement> elements = driver.FindElements(lstAddedCompetitorsDetails);
            for (int i = 0; i < elements.Count && i < 9; i++) // Start from index 6 and limit to index 9
            {
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
                elementsText.Add(elements[i].Text);

            }
            return elementsText;
        }

        public String enterBusinessUnit()
        {
            commonMethod.explicitWaitByVisibility(driver, txtBusinessUnitName);
            String companyName = "TestAutomationBU" + DateTime.Now.Millisecond;
            commonMethod.enterKeys(driver, txtBusinessUnitName, companyName, "Entered company name");
            return companyName;
        }

        public String getAddedBusinessUnitDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblAddedBusinessUnitDetails);
            return commonMethod.getElementText(driver, lblAddedBusinessUnitDetails, "Get Added BusinessUnit details list elements");
        }

        public String getSavedBusinessUnitDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblBusinessUnit);
            return commonMethod.getElementText(driver, lblBusinessUnit, "Get Saved BusinessUnit details list elements");
        }

        public void enterInstrumentName(String name)
        {
            commonMethod.explicitWaitByVisibility(driver, txtBusinessUnitName);
            commonMethod.enterKeysByIndex(driver, lstAddProductTexts, 0, name, "Entered name");

        }

        public void clickOnSecurityDropdown()
        {
            commonMethod.fluentWaitByVisibility(driver, drpSecurityType);
            commonMethod.clickElement(driver, drpSecurityType, "Click on Security Type Dropdown");
        }


        public List<String> getAddedInstrumentDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddedInstrumentDetails);
            List<String> elementsText = new List<String>();
            IList<IWebElement> elements = driver.FindElements(lstAddedInstrumentDetails);
            for (int i = 5; i < elements.Count && i < 9; i++) // Start from index 5 and limit to index 9
            {
                NetLogger.Log(NetLogger.Severity.Exception, "index" + i + elements[i].Text);
                elementsText.Add(elements[i].Text);

            }
            return elementsText;
        }

        /// <summary>
        /// /////////////////////////
        /// 
        /// </summary>
        /// <returns></returns>

        public String getCompanyName()
        {
            commonMethod.fluentWaitByVisibility(driver, lblCompanyName);
            return commonMethod.getElementText(driver, lblCompanyName, "Get created company");
        }


        public Boolean isCancelIconDisplayed()
        {

            commonMethod.explicitWaitByVisibility(driver, icnCross);
            return commonMethod.checkElementDisplayed(driver, icnCross, "Get Cancel element");
        }
        public Boolean getCompanyCodeText()
        {
            commonMethod.fluentWaitByVisibility(driver, txtCompanyCode);
            return driver.FindElement(txtCompanyCode).GetAttribute("class").Contains("untouched");
        }


        public String getCompanyCode()
        {
            String url = driver.Url;
            string[] str = url.Split('/');
            return str[6];
        }

        public void clickOnPortfolioTab()
        {
            commonMethod.fluentWaitByVisibility(driver, tabPortfolio);
            commonMethod.clickElement(driver, tabPortfolio, "Click on Portfolio");
        }
        public void clickOnBusinessUnitName()
        {
            commonMethod.fluentWaitByVisibility(driver, lblBusinessUnit);
            commonMethod.scrollToElement(driver, lblBusinessUnit, "Scroll on Business unit");
            commonMethod.clickElement(driver, lblBusinessUnit, "Click on Business unit");
        }
        public void clickOnEdit()
        {
            commonMethod.fluentWaitByVisibility(driver, btnEdit);
            commonMethod.clickElement(driver, btnEdit, "Click on Business unit");
        }
        public void isAddProductVisible()
        {
            commonMethod.fluentWaitByVisibility(driver, lnkProduct);
            commonMethod.checkElementDisplayed(driver, lnkProduct, "Click on lnkProduct");
        }
        public void clickOnAddProduct()
        {
            commonMethod.fluentWaitByVisibility(driver, lnkProduct);
            commonMethod.clickElement(driver, lnkProduct, "Click on lnkProduct");
        }
        public void enterProductDetails(String name, String company, String source)
        {
            commonMethod.explicitWaitByVisibility(driver, lstAddProductTexts);
            commonMethod.enterKeysByIndex(driver, lstAddProductTexts, 0, name, "Entered name");
            commonMethod.enterKeysByIndex(driver, lstAddProductTexts, 1, company, "Entered company");
            commonMethod.enterKeysByIndex(driver, lstAddProductTexts, 2, source, "Entered source");

        }
        public void enterProductDescription(String description)
        {
            commonMethod.explicitWaitByVisibility(driver, txtProductDescription);
            commonMethod.enterKeys(driver, txtProductDescription, description, "Entered description");

        }
        public String getAddProductText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblAddProduct);
            return commonMethod.getElementText(driver, lblAddProduct, "Get Add product header");
        }
        public List<String> getAddedProductDetails()
        {

            commonMethod.explicitWaitByVisibility(driver, lblAddedProductDetails);
            return commonMethod.getListElements(driver, lblAddedProductDetails, "Get Added product details list elements");
        }
        public List<String> getSavedProductDetails()
        {

            commonMethod.explicitWaitByVisibility(driver, lblSavedProductDetails);
            return commonMethod.getListElements(driver, lblSavedProductDetails, "Get Saved product details list elements");
        }
        public List<String> getSavedProductDetailsInBulkupload()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedFinalProductDetails);
            List<String> ac = commonMethod.getListElements(driver, lblSavedFinalProductDetails, "Get Saved Acquisition details list elements");
            return ac;
        }
        public List<String> getSavedSpecificAcquisitionData()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedProductDetails);
            List<String> ac = commonMethod.getListElements(driver, lblSavedProductDetails, "Get Saved Acquisition details list elements");
            ac.RemoveAt(0);
            return ac;
        }
        public String getSavedSpecificAcquisitionDate()
        {

            commonMethod.explicitWaitByVisibility(driver, lblSavedProductDetails);
            List<String> ac = commonMethod.getListElements(driver, lblSavedProductDetails, "Get Saved Acquisition details list elements");

            return ac[0];
        }
        public List<String> getAddedAcquisitionDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblAddedAcquisitionDetails);
            return commonMethod.getListElements(driver, lblAddedAcquisitionDetails, "Get Added Acquisition details list elements");
        }
        public List<String> getAddedSpecificAcquisitionDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblAddedAcquisitionDetails);
            List<String> ac = commonMethod.getListElements(driver, lblAddedAcquisitionDetails, "Get Added Acquisition details list elements");
            ac.RemoveAt(0);
            return ac;
        }

        public List<String> getSavedSpecificAcquisitionDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedFinalProductDetails);
            List<String> ac = commonMethod.getListElements(driver, lblSavedFinalProductDetails, "Get Saved Acquisition details list elements");
            ac.RemoveAt(0);
            return ac;
        }
        public String getSavedAcquisitionDateDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedFinalProductDetails);
            List<String> ac = commonMethod.getListElements(driver, lblSavedFinalProductDetails, "Get Saved Acquisition details list elements");
            return ac[0];
        }

        public List<String> getSavedCompetitorsDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedCompetitorsDetails);
            return commonMethod.getListElements(driver, lblSavedCompetitorsDetails, "Get Saved Competitors details list elements");
        }
        public List<String> getSavedAddressDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedAddressDetails);
            return commonMethod.getListElements(driver, lblSavedAddressDetails, "Get Saved Address details list elements");
        }
        public String getAddBusinessunitText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblAddBusinessUnit);
            return commonMethod.getElementText(driver, lblAddBusinessUnit, "Get Add Businessunit header");
        }


        public List<String> getSavedFinalProductDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblSavedFinalProductDetails);
            return commonMethod.getListElements(driver, lblSavedFinalProductDetails, "Get Saved Product details list elements");
        }


        public List<String> getFinalSavedCompetitorsDetails()
        {
            Thread.Sleep(2000);
            commonMethod.explicitWaitByVisibility(driver, lblFinalSavedCompetitorsDetails);
            return commonMethod.getListElements(driver, lblFinalSavedCompetitorsDetails, "Get Saved Competitors details list elements");
        }
        public void enterGDDetails(String legalName, String website, String OfficeAddress)
        {
            commonMethod.explicitWaitByVisibility(driver, lstGDTexts);
            commonMethod.enterKeysByIndex(driver, lstGDTexts, 1, legalName, "Entered legalName");
            commonMethod.enterKeysByIndex(driver, lstGDTexts, 3, website, "Entered website");
            commonMethod.enterKeysByIndex(driver, lstGDTexts, 7, OfficeAddress, "Entered OfficeAddress");
        }
        public void uploadLogo(String path)
        {
            commonMethod.explicitWaitByVisibility(driver, lstGDTexts);
            commonMethod.fileUpload(driver, lstGDTexts, path, "Upload logo");
        }
        public void enterGDTextDetails(String shortDesc, String desc, String geographExpl, String OfficeAddress)
        {
            commonMethod.explicitWaitByVisibility(driver, lstGDTextAreas);
            commonMethod.enterKeysByIndex(driver, lstGDTextAreas, 0, shortDesc, "Entered shortDesc");
            commonMethod.enterKeysByIndex(driver, lstGDTextAreas, 1, desc, "Entered desc");
            commonMethod.enterKeysByIndex(driver, lstGDTextAreas, 2, geographExpl, "Entered geographExpl");
            commonMethod.enterKeysByIndex(driver, lstGDTextAreas, 3, OfficeAddress, "Entered OfficeAddress");
        }

        public Boolean isLogouploaded()
        {
            commonMethod.explicitWaitByVisibility(driver, imgLogo);
            return !(driver.FindElement(imgLogo).GetAttribute("src").Contains("assets/imgs/defultCompany-logo.png"));
        }
        public void clickOnSaveInstrument()
        {
            commonMethod.fluentWaitByVisibility(driver, btnInstrumentSave);
            commonMethod.clickElement(driver, btnInstrumentSave, "Click on btnInstrumentSave unit");
        }
        public void enterClientSector(String strClientsector)
        {
            commonMethod.explicitWaitByVisibility(driver, txtClientSector);
            driver.FindElement(txtClientSector).Clear();
            driver.FindElement(txtClientSector).SendKeys(strClientsector);
            Thread.Sleep(2000);
            driver.FindElement(txtClientSector).SendKeys(Keys.Backspace);

            // commonMethod.enterKeys(driver, txtClientSector, strClientsector, "Entered company name");
        }

        public void enterGeography(String strGeography)
        {
            commonMethod.explicitWaitByVisibility(driver, txtGeography);
            commonMethod.enterKeys(driver, txtGeography, strGeography, "Entered company name");
        }

        public void clickOnSpanText(String strText)
        {
            commonMethod.explicitWaitByVisibility(driver, By.XPath(lblCommonSpanText.Replace("${text}", strText)));
            commonMethod.clickElement(driver, By.XPath(lblCommonSpanText.Replace("${text}", strText)), "click on " + strText + " Text");
        }
        public void enterCompanyCodeInExcel(String path, String companyId)
        {

            commonMethod.addCompanyNameinExcel(path, companyId);
        }
        public void enterCompanyCodeInExtendedExcel(String path, String companyId)
        {

            commonMethod.addCompanyNameinExtendedGDExcel(path, companyId);
        }
        public void enterCompanyCodeInProfileExcel(String path, String companyId)
        {

            addCompanyNameinProfileExcel(path, companyId);
        }
        public List<String> getGetAllTemplateItems()
        {
            commonMethod.explicitWaitByVisibility(driver, lstGetAllTemplatesItems);
            return commonMethod.getListElements(driver, lstGetAllTemplatesItems, "Get lstGetAllTemplatesItems elements");
        }
        public List<String> getUploadsItems()
        {
            commonMethod.explicitWaitByVisibility(driver, lstUploadsItems);
            return commonMethod.getListElements(driver, lstUploadsItems, "Get lstUploadsItems elements");
        }
        public void clickOnUploadsItems(String item)
        {
            commonMethod.explicitWaitByVisibility(driver, lstUploadsItems);
            commonMethod.clickElementsByMatchingText(driver, lstUploadsItems, item, "click on lstUploadsItems elements");
        }
        public void clickOnGetAllTemplateItems(String item)
        {
            commonMethod.explicitWaitByVisibility(driver, lstGetAllTemplatesItems);
            commonMethod.clickElementsByMatchingText(driver, lstGetAllTemplatesItems, item, "click on lstUploadsItems elements");
        }
        public void clickOnSupportingDocumentItems(String item)
        {
            commonMethod.explicitWaitByVisibility(driver, lstSupportingDocumentItems);
            commonMethod.clickElementsByMatchingText(driver, lstSupportingDocumentItems, item, "click on lstSupportingDocumentItems elements");
        }
        public List<String> getUploadedGDDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstGeneralDetailsBulkupload);
            return commonMethod.getListElements(driver, lstGeneralDetailsBulkupload, "Get lstGeneralDetailsBulkupload elements");
        }
        public List<String> enterCustomAttributesInExcel(String path)
        {
            Random rm = new Random();
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                // Modify or add data to specific cells
                String attr = "TestAutomationNumP" + rm.Next(1, 100000);
                worksheet.Cells[2, 1].Value = attr;
                worksheet.Cells[2, 2].Value = attr;
                worksheet.Cells[2, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationNumC" + rm.Next(1, 100000);
                worksheet.Cells[3, 1].Value = attr;
                worksheet.Cells[3, 2].Value = attr;
                worksheet.Cells[3, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationNumA" + rm.Next(1, 100000);
                worksheet.Cells[4, 1].Value = attr;
                worksheet.Cells[4, 2].Value = attr;
                worksheet.Cells[4, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationNumCu" + rm.Next(1, 100000);
                worksheet.Cells[5, 1].Value = attr;
                worksheet.Cells[5, 2].Value = attr;
                worksheet.Cells[5, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationNumM" + rm.Next(1, 100000);
                worksheet.Cells[6, 1].Value = attr;
                worksheet.Cells[6, 2].Value = attr;
                worksheet.Cells[6, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationText" + rm.Next(1, 100000);
                worksheet.Cells[7, 1].Value = attr;
                worksheet.Cells[7, 2].Value = attr;
                worksheet.Cells[7, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationDuration" + rm.Next(1, 100000);
                worksheet.Cells[8, 1].Value = attr;
                worksheet.Cells[8, 2].Value = attr;
                worksheet.Cells[8, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationPhone" + rm.Next(1, 100000);
                worksheet.Cells[9, 1].Value = attr;
                worksheet.Cells[9, 2].Value = attr;
                worksheet.Cells[9, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationMultiselect" + rm.Next(1, 100000);
                worksheet.Cells[10, 1].Value = attr;
                worksheet.Cells[10, 2].Value = attr;
                worksheet.Cells[10, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationEmail" + rm.Next(1, 100000);
                worksheet.Cells[11, 1].Value = attr;
                worksheet.Cells[11, 2].Value = attr;
                worksheet.Cells[11, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationUrl" + rm.Next(1, 100000);
                worksheet.Cells[12, 1].Value = attr;
                worksheet.Cells[12, 2].Value = attr;
                worksheet.Cells[12, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationDate" + rm.Next(1, 100000);
                worksheet.Cells[13, 1].Value = attr;
                worksheet.Cells[13, 2].Value = attr;
                worksheet.Cells[13, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationSingleselect" + rm.Next(1, 100000);
                worksheet.Cells[14, 1].Value = attr;
                worksheet.Cells[14, 2].Value = attr;
                worksheet.Cells[14, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationPerson" + rm.Next(1, 100000);
                worksheet.Cells[15, 1].Value = attr;
                worksheet.Cells[15, 2].Value = attr;
                worksheet.Cells[15, 6].Value = attr;
                attributes.Add(attr);
                attr = "TestAutomationPersonM" + rm.Next(1, 100000);
                worksheet.Cells[16, 1].Value = attr;
                worksheet.Cells[16, 2].Value = attr;
                worksheet.Cells[16, 6].Value = attr;
                attributes.Add(attr);

                // Save the changes
                package.Save();
            }
            return attributes;
        }
        public List<String> getAttributeDetailsInGD()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSearchedAttributeDetails);
            return getListElements(driver, lstSearchedAttributeDetails, "Get lstSearchedAttributeDetails elements");
        }
        public Boolean getAttributeDetails(String text)
        {
            commonMethod.explicitWaitByVisibility(driver, lstSearchedAttributeDetails);
            string getText = commonMethod.getElementText(driver, lstSearchedAttributeDetails, "Get lstSearchedAttributeDetails elements");
            if (getText.Contains(text))
            {
                return true;
            }
            return false;
        }
        public String getAttributeDetails()
        {
            commonMethod.explicitWaitByVisibility(driver, lstSearchedAttributeDetails);
            return commonMethod.getElementText(driver, lstSearchedAttributeDetails, "Get lstSearchedAttributeDetails elements");
        }
        public List<String> getListElements(IWebDriver driver, By lst, String stepDescription)
        {
            try
            {
                IList<IWebElement> list = driver.FindElements(lst);
                List<String> categoriesList = new List<string>();
                foreach (IWebElement e in list)
                {
                    if (e.Text.ToUpper().Equals("MULTI SELECT") || e.Text.ToUpper().Equals("ABSOLUTE NUMBER") || e.Text.ToUpper().Equals("SINGLE SELECT"))
                    {
                        string l = e.Text;
                        l = l.Replace(' ', '_');
                        categoriesList.Add(l);
                    }
                    else
                        categoriesList.Add(e.Text);
                }
                return categoriesList;
            }
            catch (Exception e)
            {

                throw new InvalidOperationException("Error in click Element object." + Environment.NewLine + e.ToString());
            }
        }
        public List<String> getProfileAttributesLabels()
        {

            commonMethod.explicitWaitByVisibility(driver, lstProfileAttributes);
            return commonMethod.getListElements(driver, lstProfileAttributes, "Get Profile details list elements");
        }
        List<String> attributes = new List<string>();
        public List<String> enterCustomAttributesInExcelForTemplate(String path)
        {

            Random rm = new Random();
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                String attr;
                for (int i = 2; i <= 26; i++)
                {
                    attr = "TestAutomationAttr" + rm.Next(1, 100000);
                    worksheet.Cells[i, 1].Value = attr;
                    worksheet.Cells[i, 2].Value = attr;
                    worksheet.Cells[i, 6].Value = attr;
                    attributes.Add(attr);
                }
                // Save the changes
                package.Save();
            }
            return attributes;
        }

        public List<String> enterCustomAttributesInExcelForData(String path)
        {

            Random rm = new Random();
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                String attr;
                for (int i = 2; i <= 10; i++)
                {
                    attr = "TestAutomationAttr" + rm.Next(1, 100000);
                    worksheet.Cells[i, 1].Value = attr;
                    worksheet.Cells[i, 2].Value = attr;
                    worksheet.Cells[i, 6].Value = attr;
                    attributes.Add(attr);
                }
                // Save the changes
                package.Save();
            }
            return attributes;
        }
        public String enterInvalidCustomAttributesInExcelForHandlingText(String path)
        {

            Random rm = new Random();
            String attr;
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells


                attr = "TestAutomationAttr" + rm.Next(1, 100000);
                worksheet.Cells[2, 1].Value = "";
                worksheet.Cells[2, 2].Value = attr;
                worksheet.Cells[2, 6].Value = attr;

                // Save the changes
                package.Save();
            }
            return attr;
        }
        public String enterCustomAttributesInExcelForHandlingText(String path)
        {

            Random rm = new Random();
            String attr;
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells


                attr = "TestAutomationAttr" + rm.Next(1, 100000);
                worksheet.Cells[2, 1].Value = attr;
                worksheet.Cells[2, 2].Value = attr;
                worksheet.Cells[2, 6].Value = attr;

                // Save the changes
                package.Save();
            }
            return attr;
        }
        public void addCompanyNameinProfileExcel(String path, String companyName)
        {
            // Specify the path where the Excel file will be saved

            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                for (int i = 2; i <= 16; i++)
                {
                    worksheet.Cells[i, 1].Value = companyName;
                    worksheet.Cells[i, 2].Value = attributes[i - 2];
                }


                // Save the changes
                package.Save();
            }

        }
        public List<string> addCompanyidAttributesInDataExcel(String path, String companyName, List<String> attri)
        {
            // Specify the path where the Excel file will be saved
            List<string> data = new List<string>();
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                for (int i = 2; i <= 10; i++)
                {
                    worksheet.Cells[i, 10].Value = companyName;
                    worksheet.Cells[i, 1].Value = attributes[i - 2];
                    string cellValue = worksheet.Cells[i, 5].Text;
                    data.Add(cellValue);
                }


                // Save the changes
                package.Save();
            }
            return data;
        }
        public string addCompanyidInQualitativeAnalysis(String path, String companyName)
        {
            Random rm = new Random();
            String tag = "TAG_" + rm.Next(1, 100000);
            // Specify the path where the Excel file will be saved
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells

                worksheet.Cells[2, 5].Value = companyName;
                worksheet.Cells[2, 1].Value = tag;


                // Save the changes
                package.Save();
            }
            return tag;
        }
        public string addCompanyidAttributesInHandlingtext(String path, String companyName, String attri)
        {
            string cellValue;
            // Specify the path where the Excel file will be saved
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells

                worksheet.Cells[2, 10].Value = companyName;
                worksheet.Cells[2, 1].Value = attri;
                cellValue = worksheet.Cells[2, 5].Text;


                // Save the changes
                package.Save();
            }
            return cellValue;
        }
        public List<string> addAttributesInTemplateExcel(String path, List<String> attri)
        {
            // Specify the path where the Excel file will be saved
            List<string> temps = new List<string>();
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                string temp;
                Random rm = new Random();
                for (int i = 2; i <= 6; i++)
                {
                    temp = "TestAutomationTemplate" + rm.Next(1, 10000);
                    worksheet.Cells[i, 1].Value = temp;
                    worksheet.Cells[i, 2].Value = attri[i - 2];
                    temps.Add(temp);
                }


                // Save the changes
                package.Save();
            }
            return temps;
        }
        public void addContactsinProfileExcel(String path, String email_one, string email_two, String email_three)
        {
            // Specify the path where the Excel file will be saved

            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                // Get the first worksheet in the workbook
                var worksheet = package.Workbook.Worksheets[0];

                // Modify or add data to specific cells
                worksheet.Cells[15, 3].Value = email_one + " |" + email_two;
                worksheet.Cells[16, 3].Value = email_two + " |" + email_three;



                // Save the changes
                package.Save();
            }

        }
    }
}