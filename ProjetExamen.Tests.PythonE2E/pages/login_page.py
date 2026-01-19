from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC

class LoginPage:
    def __init__(self, driver):
        self.driver = driver
        self.url = "http://localhost:5220/login"
        # Selector using the specific class 'glass-input' which is present on both
        # Email is the first one, or the one without type='password'
        self.email_input = (By.CSS_SELECTOR, "input.glass-input:not([type='password'])")
        self.password_input = (By.CSS_SELECTOR, "input[type='password']")
        self.login_button = (By.CSS_SELECTOR, "button[type='submit']")
        self.error_message = (By.CSS_SELECTOR, ".alert.alert-danger")

    def navigate(self):
        self.driver.get(self.url)

    def login(self, email, password):
        import time
        
        # Wait for email input to be present
        WebDriverWait(self.driver, 10).until(EC.presence_of_element_located(self.email_input))
        time.sleep(1) # Visual delay
        
        self.driver.find_element(*self.email_input).clear()
        self.driver.find_element(*self.email_input).send_keys(email)
        time.sleep(1) # Visual delay
        
        self.driver.find_element(*self.password_input).clear()
        self.driver.find_element(*self.password_input).send_keys(password)
        time.sleep(1) # Visual delay
        
        self.driver.find_element(*self.login_button).click()
        time.sleep(2) # Wait for network/navigation

    def is_error_displayed(self):
        try:
            WebDriverWait(self.driver, 5).until(EC.visibility_of_element_located(self.error_message))
            return True
        except:
            return False
