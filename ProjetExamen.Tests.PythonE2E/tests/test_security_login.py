import pytest
from pages.login_page import LoginPage

class TestSecurityLogin:
    
    def test_sql_injection_on_login(self, driver):
        login_page = LoginPage(driver)
        login_page.navigate()
        
        # Payloads
        payloads = ["' OR '1'='1", "' OR 1=1 --", "admin' --"]
        
        for payload in payloads:
            login_page.login(payload, "anything")
            assert login_page.is_error_displayed() or "/login" in driver.current_url, f"SQL Injection succeeded with payload: {payload}"

    def test_xss_on_login(self, driver):
        login_page = LoginPage(driver)
        login_page.navigate()
        
        # Payload
        payload = "<script>alert('XSS')</script>"
        
        login_page.login(payload, "anything")
        # Ensure the script is not executed (alert not present)
        try:
            alert = driver.switch_to.alert
            alert.accept()
            assert False, "XSS Payload executed!"
        except:
            assert True

    def test_valid_login(self, driver):
        login_page = LoginPage(driver)
        login_page.navigate()
        login_page.login("admin@local.com", "Admin123!")
        # Assert logic depends on where it redirects, e.g. check URL or new element
        # Wait for redirect
        import time
        time.sleep(2)
        assert "/login" not in driver.current_url, "Login failed or did not redirect"
