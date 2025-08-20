
using OpenQA.Selenium;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class RangeAnalysisPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();



        public RangeAnalysisPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        private By lblRangeAnalysis = By.XPath("//span[normalize-space()='Range Analysis']");
        private By lblRangeParameters = By.XPath("//span[text()=' Range Parameters: Discount Rate - Close ']");

        private By lblRangeParametersRevenue = By.XPath("//span[text()=' Range Parameters: Discount Rate - Revenue ']");
        private By lblRollForwardFactor = By.XPath("//div[@class='valuation-top-box-range-analysis']/span[1]");

        private By lblDiscountRate = By.CssSelector("text[class='highcharts-axis-title']");
        private By iconMenu = By.XPath("//i[@class='pi pi-ellipsis-v ng-star-inserted']");
        private By lblPrintChart = By.XPath("//span[text()='Print chart']");
        private By lblDownloadPNGImage = By.XPath("//span[text()='Download PNG image']");
        private By lblDownloadJPEGImage = By.XPath("//span[text()='Download JPEG image']");
        private By lblDownloadSVGVectorImage = By.XPath("//span[text()='Download SVG vector image']");
        private By lblDownloadCSV = By.XPath("//span[text()='Download CSV']");
        private By lblDownloadXLS = By.XPath("//span[text()='Download XLS']");
        private By lblDiscountRateValue = By.XPath("//td[text()='Discount Rate ']/parent::tr/td[contains(@class,'col')]/span");
        private By lblDiscountRateChangeFactor = By.XPath("(//td[text()='Discount Rate ']/following::input[@type='number'])[1]");

        //
        private By lblLineItemChangeFactor = By.XPath("(//td[text()='Discount Rate ']/preceding::input[@type='number'])[1]");
        //

        private By lblLineItemChangeFactor2 = By.XPath("(//td[text()='Discount Rate ']/following::input[@type='number'])[2]");
        private By lblDiscountRateChangeFactor2 = By.XPath("(//td[text()='Discount Rate ']/following::input[@type='number'])[3]");

        //  private By lblTableMidvalue = By.CssSelector("g[class='highcharts-label highcharts-data-label highcharts-data-label-color-0']:nth-child(3)>text");
        private By lblTableMidvalue = By.XPath("//div[@class='highcharts-label highcharts-data-label highcharts-data-label-color-0 highcharts-tracker']/span/span[text()=' 510.8 ']");
        private By lblConcludedLowValue = By.XPath("(//td[@class='col-3']/span)[2]");
        private By lblConcludedHighValue = By.XPath("(//td[@class='col-2']/span)[2]");
        private By chkCustom = By.XPath("(//input[@class='mdc-checkbox__native-control'])[3]");
        private By txtCustom = By.XPath("(//input[@type='number'])[1]");
        private By lblInternalRateOfReturn = By.XPath("//p[text()='Internal Rate of Return (IRR)']");
        private By txtOpen = By.XPath("(//input[@id='formula-inputtt'])[2]");
        private By drpSelectCashflowLineItem = By.XPath("//h5[text()='Select Cashflow Line Item']/parent::div/child::p-dropdown/div/span");

        private By lblParameters = By.XPath("(//th[contains(text(),'Parameters')])[2]");


        private By lblRevenueValue = By.XPath("//span[text()='Revenue']/following::span[1]");
        private By lblRevenueDiscountRateValue = By.XPath("//span[text()='Revenue']/following::span[3]");


        private By lblLTGRValue = By.XPath("//span[text()=' LTGR ']/following::span[1]");
        private By lblLTGRDiscountRateValue = By.XPath("//span[text()=' LTGR ']/following::span[3]");

        //updating
        // private By btnConfigureCashflow = By.XPath("(//span[text()='Configure Cashflow'])[2]");
        private By btnConfigureCashflow = By.XPath("//span[text()='Configure Cashflow']");

        private By rangeParametersLineItems = By.XPath("//span[@class='mdc-list-item__primary-text']");

        private By rangeParametersLineItemDropDown = By.XPath("//span[contains(text(),'Range Parameters: Discount Rate - Revenue')]/following::span[contains(text(),'Revenue')]");

        

        public void clickOnRangeAnalysisButton()
        {
            Thread.Sleep(2000);
            commonMethod.WaitUntilElementClickable(driver, lblRangeAnalysis);
            commonMethod.clickElement(driver, lblRangeAnalysis, "Clicked RangeAnalysis label");
        }

        public String getRangeParametersText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblRangeParameters);
            return commonMethod.getElementText(driver, lblRangeParameters, "Get Range Parameters Text");
        }

        public String getRangeParametersRevenueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblRangeParametersRevenue);
            return commonMethod.getElementText(driver, lblRangeParametersRevenue, "Get Range Parameters Text");
        }

        public String getDiscountRateValueText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDiscountRateValue);
            commonMethod.ScrollIntoView(driver, lblDiscountRateValue);
            return commonMethod.getElementText(driver, lblDiscountRateValue, "Get DiscountRateValue Text");
        }

        public Boolean isChangeFactorLabelDisplayed()
        {
            commonMethod.explicitWaitByVisibility(driver, lblDiscountRateChangeFactor);
            return commonMethod.checkElementEnabled(driver, lblDiscountRateChangeFactor, "ChangeFactor Label Displayed");

        }

        public void clickOnMenuIcon()
        {
            commonMethod.clickElement(driver, iconMenu, "Clicked Menu icon");
        }

        public Boolean isThreeDotMenuPresent()
        {
            return commonMethod.checkElementPresent(driver, iconMenu, "Three Dot Menu Present");

        }

        public String getPrintChartLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblPrintChart);
            return commonMethod.getElementText(driver, lblPrintChart, "Get Print Chart Label Text");
        }

        public String getDownloadPNGImageLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDownloadPNGImage);
            return commonMethod.getElementText(driver, lblDownloadPNGImage, "Get Download PNG Image Label Text");
        }

        public String getDownloadSVGVectorImageLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDownloadSVGVectorImage);
            return commonMethod.getElementText(driver, lblDownloadSVGVectorImage, "Get Download SVG Vector Image Label Text");
        }

        public String getDownloadCSVLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDownloadCSV);
            return commonMethod.getElementText(driver, lblDownloadCSV, "Get Download CSV Label Text");
        }

        public String getDownloadXLSLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDownloadXLS);
            return commonMethod.getElementText(driver, lblDownloadXLS, "Get Download XLS Label Text");
        }

        public String getDownloadJPEGImageLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblDownloadJPEGImage);
            return commonMethod.getElementText(driver, lblDownloadJPEGImage, "Get Download XLS Label Text");
        }

        public Double getTableMidvalueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblTableMidvalue);
            String str = commonMethod.getElementText(driver, lblTableMidvalue, "Get Table Mid value Label Text");
            double doubleValue = double.Parse(str);
            return doubleValue;
        }

        public Double getConcludedLowValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblConcludedLowValue);
            String str = commonMethod.getElementText(driver, lblConcludedLowValue, "Get Concluded Low Value Label Text");
            double doubleValue = double.Parse(str);
            return doubleValue;
        }

        public Double getConcludedHighValueLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblConcludedHighValue);
            String str = commonMethod.getElementText(driver, lblConcludedHighValue, "Get Concluded Low Value Label Text");
            double doubleValue = double.Parse(str);
            return doubleValue;
        }

        public void clickOnCustomCheckbox()
        {
            commonMethod.explicitWaitByVisibility(driver, chkCustom);
            commonMethod.clickElement(driver, chkCustom, "Clicked Custom Checkbox");
        }

        public void enterCustomValue(String value)
        {
            Thread.Sleep(3000);
            //commonMethod.clickElement(driver, txtCustom, "Clicked Custom field");
            //commonMethod.clickElement(driver, txtCustom, "Clicked Custom field");
            commonMethod.enterKeys3(driver, txtCustom, value, "Entered value");
        }

        public String getInternalRateOfReturnLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblInternalRateOfReturn);
            return commonMethod.getElementText(driver, lblInternalRateOfReturn, "Get Internal Rate Of Return Label Text");
        }

        public void setOpenValue(String openValue)
        {
            Thread.Sleep(3000);
            //commonMethod.clickElement(driver, txtOpen, "Clicked OpenValue field");
            //commonMethod.clickElement(driver, txtOpen, "Clicked OpenValue field");
            //commonMethod.clearText(driver, txtOpen, "Cleared OpenValue field");
            commonMethod.explicitWaitByVisibility(driver,txtOpen);
            commonMethod.enterKeys3(driver, txtOpen, openValue, "Entered OpenValue");
            driver.FindElement(txtOpen).SendKeys(Keys.Enter);
        }

        /*        public void SelectCashflowOpenLineItemOption()
                {
                    Thread.Sleep(3000);
                    commonMethod.clickElement(driver, drpSelectCashflowLineItem, "Clicked OpenValue field");
                    commonMethod.clickElement(driver, drpSelectCashflowLineItem, "Clicked OpenValue field");
                    commonMethod.clickElement(driver, lstOPenLineItem, "Cleared OpenValue field");

                }*/

   

        public void clickOnConfigureCashflowButton()
        {
            commonMethod.clickElement(driver, btnConfigureCashflow, "Clicked ConfigureCashflow Button");
        }

        public String getParametersLabelText()
        {
            commonMethod.fluentWaitByVisibility(driver, lblParameters);
            return commonMethod.getElementText(driver, lblParameters, " get Parameters Text");
        }

        public String getDiscountRateChangeFactorText()
        {
            return commonMethod.getElementText(driver, lblDiscountRateChangeFactor, " get Discount Rate Change Factor Text");
        }

        public String getLineItemChangeFactorText()
        {
            return commonMethod.getElementText(driver, lblLineItemChangeFactor, " get Line Item Change Factor Text");
        }

        public String getLineItemChangeFactor2Text()
        {
            return commonMethod.getElementText(driver, lblLineItemChangeFactor2, " get Line Item Change Factor 2 Text");
        }
        public String getDiscountRateChangeFactor2Text()
        {
            return commonMethod.getElementText(driver, lblDiscountRateChangeFactor2, " get Discount Rate Change Factor 2 Text");
        }


        public String getRevenueValueText()
        {
            return commonMethod.getElementText(driver, lblRevenueValue, "Get Revenue Value Text");
        }


        public String getRevenueDiscountRateValueText()
        {
            return commonMethod.getElementText(driver, lblRevenueDiscountRateValue, "Get Revenue Discount Rate Value Text");
        }


        public String getLTGRValueText()
        {
            return commonMethod.getElementText(driver, lblLTGRValue, "Get LTGR ValueText");
        }


        public String getLTGRDiscountRateValueText()
        {
            return commonMethod.getElementText(driver, lblLTGRDiscountRateValue, "Get LTGR Discount Rate Value Text");
        }

        public List<string> getRangeParametersLineItemsList()
        {
            commonMethod.explicitWaitByVisibility(driver, rangeParametersLineItems);
            return commonMethod.getListElements(driver, rangeParametersLineItems, "Get Range Parameters Line Item List");
        }

        public void doubleClickRollForwardFactor()
        {

            commonMethod.doubleClickElement(driver, lblRollForwardFactor, "Double Clicked Roll Forward Factor");

        }

        public void doubleClickLTGRValue()
        {

            commonMethod.doubleClickElement(driver, lblLTGRValue, "Double Clicked LTGR Value");


        }
        public void doubleClickDiscountRateValue()
        {

            commonMethod.doubleClickElement(driver, lblLTGRDiscountRateValue, "Double Clicked Discount Rate Value");

        }

        public void clickOnRangeParametersLineItemDropDown()
        {
            commonMethod.clickElement(driver, rangeParametersLineItemDropDown, "Clicked rangeParametersLineItemDropDown");
        }
        

    }

}
