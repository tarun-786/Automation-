
using AventStack.ExtentReports.Utils;
using OpenQA.Selenium;
using static System.Net.Mime.MediaTypeNames;

namespace QubitXSeleniumUIAutomationTest.PageObjects.CDCFPages
{
    internal class ExcelUploadPage
    {
        private IWebDriver driver;
        CommonUtils commonMethod = new CommonUtils();
        Verification validation = new Verification();

        public ExcelUploadPage(IWebDriver driver)
        {
            this.driver = driver;
        }


        //Excel upload
        private By btnUploadExcel = By.XPath("//button[@class='p-element attach-button p-button p-component']");

        private By btnFileTab = By.XPath("//a[@class='adjustment-external-link']");

        private By lblUploadReferenceDocument = By.XPath("//span[@class='modal-header-title']");

        private By lblMaximumUploadFileSize = By.XPath("//span[@class='modal-header-title']/following::p[@class='light-text']");

        private By selectFile = By.XPath("//input[@type='file']");

        private By btnDownloadFile = By.XPath("//i[@class='pi pi-download']");

        private By btnDeleteFile = By.XPath("//i[@class='pi pi-trash']");

        private By btnFileTabDownloadFile = By.XPath("(//i[@class='far fa-file-excel ng-star-inserted'])[1]");

        private By btnFileTabDeleteFile = By.XPath("(//i[@class='far fa-trash-alt download-text'])[1]");


        public bool validateUploadExcelButton()
        {

            return commonMethod.checkElementPresent(driver, btnUploadExcel, "Validating Upload Excel Button");


        }

        public bool validateFileTab()
        {

            return commonMethod.checkElementPresent(driver, btnFileTab, "Validating File Tab");

        }

        public void clickAttachExcelButton()
        {

            commonMethod.clickElement(driver, btnUploadExcel, "Clicked Upload Excel Button");

        }

        public void clickFileTab()
        {

            commonMethod.clickElement(driver, btnFileTab, "Clicked File Tab");

        }

        public string getUploadReferenceDocumentText()
        {
            return commonMethod.getElementText(driver, lblUploadReferenceDocument, "Get Upload Reference Document Text");

        }

        public string getMaximumUploadFileSizeText()
        {
            return commonMethod.getElementText(driver, lblMaximumUploadFileSize, "Get Maximum Upload File Size Text");

        }

        public void uploadFile(String filePath)
        {

            commonMethod.fileUpload(driver, selectFile, filePath, "Uploading Excel file");

        }

        public bool validateDowloadFileButton()
        {

            return commonMethod.checkElementPresent(driver, btnDownloadFile, "Validating Dowload File Button");

        }

        public bool validateDeleteFileButton()
        {

            return commonMethod.checkElementPresent(driver, btnDeleteFile, "Validating Delete File Button");

        }

        public bool validateFileTabDowloadFileButton()
        {

            return commonMethod.checkElementPresent(driver, btnFileTabDownloadFile, "Validating File Tab Dowload File Button");

        }

        public bool validateFileTabDeleteFileButton()
        {

            return commonMethod.checkElementPresent(driver, btnFileTabDeleteFile, "Validating File Tab Delete File Button");

        }

        public void clickDownloadExcelButton()
        {

            commonMethod.clickElement(driver, btnDownloadFile, "Clicked Download Excel Button");

        }

        public void clickDeleteExcelButton()
        {

            commonMethod.clickElement(driver, btnDeleteFile, "Clicked Delete Excel Button");

        }

    }
}