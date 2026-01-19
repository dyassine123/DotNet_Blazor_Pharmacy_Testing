from selenium.webdriver.common.by import By
from pages.base_page import BasePage

class DashboardPage(BasePage):
    # Selectors
    TOTAL_MEDS_CARD = (By.XPATH, "//h6[text()='Total medications']/following-sibling::div")
    MENU_MEDICATIONS = (By.CSS_SELECTOR, "a[href='/medications']")
    MENU_PATIENTS = (By.CSS_SELECTOR, "a[href='/patients']")
    MENU_PRESCRIPTIONS = (By.CSS_SELECTOR, "a[href='/prescriptions']")
    USER_DROPDOWN = (By.CSS_SELECTOR, "button.dropdown-toggle")
    LOGOUT_BUTTON = (By.XPATH, "//button[contains(text(), 'Logout')]")

    def __init__(self, driver):
        super().__init__(driver)
        self.url = "http://localhost:5220/"

    def is_loaded(self):
        return "Pharmacy Dashboard" in self.get_text((By.TAG_NAME, "h3"))

    def get_total_medications(self):
        return int(self.get_text(self.TOTAL_MEDS_CARD))

    def navigate_to_medications(self):
        self.click(self.MENU_MEDICATIONS)

    def logout(self):
        self.click(self.USER_DROPDOWN)
        self.click(self.LOGOUT_BUTTON)
